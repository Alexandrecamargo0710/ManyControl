using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ManyControl.Models;
using ManyControl.Services;

namespace ManyControl.ViewModels;

public partial class CategoriasModalViewModel : ObservableObject
{
    private readonly FinanceService _financeService;
    private readonly IDialogService _dialogService;
    private List<Categoria> _todasCategorias = new();

    public event Func<Task>? CategoriasAlteradas;
    public event Action? FecharSolicitado;

    [ObservableProperty]
    public partial string TipoSelecionado { get; set; } = "Despesa";

    [ObservableProperty]
    public partial bool IsTipoDespesa { get; set; } = true;

    [ObservableProperty]
    public partial bool IsTipoReceita { get; set; }

    [ObservableProperty]
    public partial string NovoNome { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsListaVazia { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<Categoria> CategoriasVisiveis { get; set; } = new();

    public CategoriasModalViewModel(FinanceService financeService, IDialogService dialogService)
    {
        _financeService = financeService;
        _dialogService = dialogService;
    }

    public async Task CarregarAsync(string tipoInicial = "Despesa")
    {
        var tipo = string.Equals(tipoInicial, "Receita", StringComparison.OrdinalIgnoreCase)
            ? "Receita"
            : "Despesa";

        TipoSelecionado = tipo;
        IsTipoDespesa = tipo == "Despesa";
        IsTipoReceita = tipo == "Receita";
        NovoNome = string.Empty;

        _todasCategorias = await _financeService.GetCategoriasAsync();
        AtualizarListaVisivel();
    }

    [RelayCommand]
    public void SelecionarTipo(string tipo)
    {
        var normalizado = string.Equals(tipo, "Receita", StringComparison.OrdinalIgnoreCase)
            ? "Receita"
            : "Despesa";

        if (TipoSelecionado == normalizado)
        {
            return;
        }

        TipoSelecionado = normalizado;
        IsTipoDespesa = normalizado == "Despesa";
        IsTipoReceita = normalizado == "Receita";
        AtualizarListaVisivel();
    }

    [RelayCommand]
    public async Task AdicionarCategoriaAsync()
    {
        var resultado = await _financeService.AddCategoriaAsync(NovoNome, TipoSelecionado);
        if (!resultado.Success)
        {
            await _dialogService.ShowAlertAsync("Categorias", resultado.ErrorMessage ?? "Não foi possível criar a categoria.", "OK");
            return;
        }

        NovoNome = string.Empty;
        if (resultado.Categoria is not null)
        {
            _todasCategorias.Add(resultado.Categoria);
            _todasCategorias = _todasCategorias.OrderBy(c => c.Nome, StringComparer.CurrentCultureIgnoreCase).ToList();
            AtualizarListaVisivel();
        }

        if (CategoriasAlteradas is not null)
        {
            await CategoriasAlteradas.Invoke();
        }
    }

    [RelayCommand]
    public async Task RenomearCategoriaAsync(Categoria? categoria)
    {
        if (categoria is null)
        {
            return;
        }

        var novoNome = await _dialogService.ShowPromptAsync(
            "Renomear categoria",
            $"Informe o novo nome para '{categoria.Nome}':",
            "Salvar",
            "Cancelar",
            categoria.Nome);

        if (string.IsNullOrWhiteSpace(novoNome))
        {
            return;
        }

        var resultado = await _financeService.RenameCategoriaAsync(categoria.Id, novoNome);
        if (!resultado.Success)
        {
            await _dialogService.ShowAlertAsync("Categorias", resultado.ErrorMessage ?? "Não foi possível renomear a categoria.", "OK");
            return;
        }

        _todasCategorias = await _financeService.GetCategoriasAsync();
        AtualizarListaVisivel();

        if (CategoriasAlteradas is not null)
        {
            await CategoriasAlteradas.Invoke();
        }
    }

    [RelayCommand]
    public async Task ExcluirCategoriaAsync(Categoria? categoria)
    {
        if (categoria is null)
        {
            return;
        }

        var confirmar = await _dialogService.ShowConfirmationAsync(
            "Excluir categoria",
            $"Deseja excluir a categoria '{categoria.Nome}'?\n\nOs lançamentos já vinculados a ela passarão a aparecer como 'Sem categoria'.",
            "Excluir",
            "Cancelar");

        if (!confirmar)
        {
            return;
        }

        var resultado = await _financeService.DeleteCategoriaAsync(categoria.Id);
        if (!resultado.Success)
        {
            await _dialogService.ShowAlertAsync("Categorias", resultado.ErrorMessage ?? "Não foi possível excluir a categoria.", "OK");
            return;
        }

        _todasCategorias.RemoveAll(c => c.Id == categoria.Id);
        AtualizarListaVisivel();

        if (CategoriasAlteradas is not null)
        {
            await CategoriasAlteradas.Invoke();
        }
    }

    [RelayCommand]
    public void Fechar()
    {
        FecharSolicitado?.Invoke();
    }

    private void AtualizarListaVisivel()
    {
        var filtradas = _todasCategorias
            .Where(c => string.Equals(c.Tipo, TipoSelecionado, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.Nome, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        CategoriasVisiveis = new ObservableCollection<Categoria>(filtradas);
        IsListaVazia = filtradas.Count == 0;
    }
}
