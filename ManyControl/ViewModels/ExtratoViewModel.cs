using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ManyControl.Models;
using ManyControl.Services;

namespace ManyControl.ViewModels;

public partial class ExtratoViewModel : ObservableObject
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");
    private const string PrefResumoCategoriasMinimizado = "extrato_resumo_categorias_minimizado";

    private readonly FinanceService _financeService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    public partial DateTime MesReferencia { get; set; } = DateTime.Today;

    [ObservableProperty]
    public partial string MesAnoTexto { get; set; } = string.Empty;

    [ObservableProperty]
    public partial decimal TotalReceitasMes { get; set; }

    [ObservableProperty]
    public partial decimal TotalDespesasMes { get; set; }

    [ObservableProperty]
    public partial bool IsMesAtual { get; set; } = true;

    [ObservableProperty]
    public partial bool IsMesDiferenteDoAtual { get; set; }

    [ObservableProperty]
    public partial decimal SaldoMes { get; set; }

    [ObservableProperty]
    public partial decimal TotalDespesasPagasMes { get; set; }

    [ObservableProperty]
    public partial decimal TotalDespesasPendentesMes { get; set; }

    [ObservableProperty]
    public partial int TotalTransacoesMes { get; set; }

    [ObservableProperty]
    public partial string FiltroTipo { get; set; } = "Todos";

    [ObservableProperty]
    public partial bool IsFiltroTodos { get; set; } = true;

    [ObservableProperty]
    public partial bool IsFiltroReceitas { get; set; }

    [ObservableProperty]
    public partial bool IsFiltroDespesas { get; set; }

    [ObservableProperty]
    public partial bool IsFiltroPendentes { get; set; }

    [ObservableProperty]
    public partial bool IsFiltroAtrasadas { get; set; }

    [ObservableProperty]
    public partial bool IsFiltroPagas { get; set; }

    [ObservableProperty]
    public partial string OrdenacaoValor { get; set; } = "Padrao";

    [ObservableProperty]
    public partial bool IsOrdenacaoMenorValor { get; set; }

    [ObservableProperty]
    public partial bool IsOrdenacaoMaiorValor { get; set; }

    [ObservableProperty]
    public partial string TextoPesquisa { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool TemTextoPesquisa { get; set; }

    [ObservableProperty]
    public partial bool IsListaVazia { get; set; }

    [ObservableProperty]
    public partial string MensagemListaVazia { get; set; } = "Nenhum lançamento encontrado neste mês.";

    [ObservableProperty]
    public partial double ProporcaoDespesas { get; set; }

    [ObservableProperty]
    public partial string ProporcaoTexto { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsCarregando { get; set; }

    [ObservableProperty] public partial BatchObservableCollection<TransacaoItemViewModel> Transacoes { get; set; } = new();

    // Resumo e Filtro por Categoria
    [ObservableProperty] public partial ObservableCollection<ResumoCategoriaItemViewModel> ResumoCategoriasAtual { get; set; } = new();

    [ObservableProperty]
    public partial string TipoResumoCategorias { get; set; } = "Despesa";

    [ObservableProperty]
    public partial bool IsResumoDespesas { get; set; } = true;

    [ObservableProperty]
    public partial bool IsResumoReceitas { get; set; }

    [ObservableProperty]
    public partial bool HasResumoCategorias { get; set; }

    [ObservableProperty]
    public partial string MensagemResumoVazio { get; set; } = "Nenhuma despesa registrada neste mês.";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsResumoCategoriasExpandido))]
    public partial bool IsResumoCategoriasMinimizado { get; set; }

    public bool IsResumoCategoriasExpandido => !IsResumoCategoriasMinimizado;

    [ObservableProperty] public partial ObservableCollection<CategoriaFiltroOption> CategoriasFiltro { get; set; } = new([CategoriaFiltroOption.Todas, CategoriaFiltroOption.SemCategoria]);

    [ObservableProperty]
    public partial CategoriaFiltroOption? CategoriaFiltroSelecionada { get; set; } = CategoriaFiltroOption.Todas;

    [ObservableProperty]
    public partial bool TemFiltroCategoriaAtivo { get; set; }

    [ObservableProperty]
    public partial bool IsCategoriasModalVisible { get; set; }

    // Modal de Edição
    [ObservableProperty]
    public partial bool IsEditModalVisible { get; set; }

    [ObservableProperty] public partial ObservableCollection<CategoriaOption> EditCategoriasDisponiveis { get; set; } = new([CategoriaOption.SemCategoria]);

    [ObservableProperty]
    public partial CategoriaOption? EditCategoriaSelecionada { get; set; } = CategoriaOption.SemCategoria;

    [ObservableProperty]
    public partial string EditModalTitle { get; set; } = "Editar";

    [ObservableProperty]
    public partial string EditDescricao { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string EditValor { get; set; } = string.Empty;

    [ObservableProperty]
    public partial DateTime EditData { get; set; } = DateTime.Today;

    [ObservableProperty]
    public partial DateTime EditVencimento { get; set; } = DateTime.Today;

    [ObservableProperty]
    public partial bool EditRecorrente { get; set; }

    [ObservableProperty]
    public partial bool EditPaga { get; set; }

    [ObservableProperty]
    public partial bool IsEditRecorrenteVisible { get; set; }

    [ObservableProperty]
    public partial bool IsEditVencimentoVisible { get; set; }

    [ObservableProperty]
    public partial bool IsEditPagaVisible { get; set; }

    [ObservableProperty]
    public partial bool EditReceitaRecebida { get; set; } = true;

    [ObservableProperty]
    public partial bool IsEditReceitaRecebidaVisible { get; set; }

    [ObservableProperty]
    public partial decimal TotalReceitasPendentesMes { get; set; }

    private sealed record ExtratoMesCache(
        decimal TotalReceitasMes,
        decimal TotalReceitasPendentesMes,
        decimal TotalDespesasMes,
        decimal TotalDespesasPagasMes,
        decimal TotalDespesasPendentesMes,
        decimal SaldoMes,
        double ProporcaoDespesas,
        string ProporcaoTexto,
        List<ResumoCategoriaItemViewModel> ResumoCategoriasDespesas,
        List<ResumoCategoriaItemViewModel> ResumoCategoriasReceitas,
        List<TransacaoItemViewModel> TodosItens);

    private Guid? _editingId;
    private string _editingTipo = string.Empty;
    private List<TransacaoItemViewModel> _todasTransacoesMes = new();
    private List<ResumoCategoriaItemViewModel> _resumoCategoriasDespesas = new();
    private List<ResumoCategoriaItemViewModel> _resumoCategoriasReceitas = new();
    private readonly Dictionary<(int Ano, int Mes), ExtratoMesCache> _cacheMeses = new();
    private Dictionary<Guid, string> _categoriasPorId = new();
    private List<CategoriaOption> _categoriasReceita = [CategoriaOption.SemCategoria];
    private List<CategoriaOption> _categoriasDespesa = [CategoriaOption.SemCategoria];
    private long _versaoCacheMeses = -1;
    private long _versaoCategoriasCarregadas = -1;
    private bool _atualizandoFiltroCategoria;
    private CategoriasModalViewModel? _categoriasModalViewModel;
    private DateTime _ultimaDataReferenciaHoje = DateTime.Today;
    private CancellationTokenSource? _carregarMesCts;
    private CancellationTokenSource? _pesquisaDebounceCts;
    private string _ultimoTermoNormalizado = string.Empty;
    private long _ultimaVersaoCarregada = -1;
    private int _ultimoAnoCarregado;
    private int _ultimoMesCarregado;

    [ObservableProperty]
    public partial bool IsDarkTheme { get; set; } = true;

    public ExtratoViewModel(FinanceService financeService, IDialogService dialogService)
    {
        _financeService = financeService;
        _dialogService = dialogService;
        IsDarkTheme = Preferences.Get("app_theme", "Dark") != "Light";
        IsResumoCategoriasMinimizado = Preferences.Get(PrefResumoCategoriasMinimizado, false);
        AtualizarTextoMes();
    }

    public string ThemeToggleIcon => IsDarkTheme ? "☀️" : "🌙";
    public string ThemeToggleImage => IsDarkTheme ? "ic_sun_yellow.png" : "ic_moon_blue.png";

    [RelayCommand]
    public void ToggleTheme()
    {
        var isCurrentlyDark = Application.Current?.UserAppTheme != AppTheme.Light;
        var newTheme = isCurrentlyDark ? AppTheme.Light : AppTheme.Dark;
        if (Application.Current != null) Application.Current.UserAppTheme = newTheme;
        Preferences.Set("app_theme", newTheme == AppTheme.Light ? "Light" : "Dark");
        IsDarkTheme = newTheme == AppTheme.Dark;
        OnPropertyChanged(nameof(ThemeToggleIcon));
        OnPropertyChanged(nameof(ThemeToggleImage));
    }

    public void SincronizarTema()
    {
        var isDark = Application.Current != null
            ? Application.Current.UserAppTheme != AppTheme.Light
            : Preferences.Get("app_theme", "Dark") != "Light";

        if (IsDarkTheme != isDark)
        {
            IsDarkTheme = isDark;
            OnPropertyChanged(nameof(ThemeToggleIcon));
            OnPropertyChanged(nameof(ThemeToggleImage));
        }
    }

    [RelayCommand]
    public async Task CarregarMesAsync()
    {
        SincronizarTema();
        AtualizarTextoMes();

        var ano = MesReferencia.Year;
        var mes = MesReferencia.Month;
        var versaoAtual = _financeService.DataVersion;
        var hoje = DateTime.Today;

        if (_ultimaDataReferenciaHoje != hoje)
        {
            _ultimaDataReferenciaHoje = hoje;
            _cacheMeses.Clear();
            _ultimaVersaoCarregada = -1;
        }

        if (_ultimaVersaoCarregada == versaoAtual &&
            _ultimoAnoCarregado == ano &&
            _ultimoMesCarregado == mes)
        {
            return;
        }

        CancelarDebouncePesquisa();
        _carregarMesCts?.Cancel();
        _carregarMesCts?.Dispose();
        var cts = new CancellationTokenSource();
        _carregarMesCts = cts;
        var token = cts.Token;

        if (_versaoCacheMeses != versaoAtual)
        {
            _cacheMeses.Clear();
            _versaoCacheMeses = versaoAtual;
        }

        if (_cacheMeses.TryGetValue((ano, mes), out var cached))
        {
            AplicarCacheMes(cached, versaoAtual, ano, mes);
            return;
        }

        IsCarregando = true;
        try
        {
            var receitasTask = _financeService.GetReceitasPorMesAsync(ano, mes);
            var despesasTask = _financeService.GetDespesasPorMesAsync(ano, mes);
            Task<List<Categoria>>? categoriasTask = _versaoCategoriasCarregadas != versaoAtual
                ? _financeService.GetCategoriasAsync()
                : null;

            if (categoriasTask is not null)
            {
                await Task.WhenAll(receitasTask, despesasTask, categoriasTask);
            }
            else
            {
                await Task.WhenAll(receitasTask, despesasTask);
            }

            if (token.IsCancellationRequested)
            {
                return;
            }

            if (categoriasTask is not null)
            {
                AtualizarCacheCategorias(await categoriasTask, versaoAtual);
            }

            var receitas = await receitasTask;
            var despesas = await despesasTask;

            decimal totalReceitasRecebidas = 0m;
            decimal totalReceitasPendentes = 0m;
            decimal totalReceitasAtivas = 0m;
            decimal totalDespesas = 0m;
            decimal totalDespesasPagas = 0m;
            decimal totalDespesasPendentes = 0m;

            var todosItens = new List<TransacaoItemViewModel>(receitas.Count + despesas.Count);
            var despesasPorCategoria = new Dictionary<Guid, decimal>();
            var receitasPorCategoria = new Dictionary<Guid, decimal>();

            foreach (var r in receitas)
            {
                totalReceitasAtivas += r.Valor;
                if (r.Recebida)
                {
                    totalReceitasRecebidas += r.Valor;
                }
                else
                {
                    totalReceitasPendentes += r.Valor;
                }

                Guid? categoriaIdEfetiva = null;
                string categoriaNome = "Sem categoria";
                if (r.CategoriaId.HasValue && _categoriasPorId.TryGetValue(r.CategoriaId.Value, out var nomeCat))
                {
                    categoriaIdEfetiva = r.CategoriaId.Value;
                    categoriaNome = nomeCat;
                }

                var chaveResumo = categoriaIdEfetiva ?? Guid.Empty;
                receitasPorCategoria[chaveResumo] = receitasPorCategoria.TryGetValue(chaveResumo, out var acumulado)
                    ? acumulado + r.Valor
                    : r.Valor;

                todosItens.Add(new TransacaoItemViewModel
                {
                    Id = r.Id,
                    Tipo = "Receita",
                    Descricao = r.Descricao,
                    Valor = r.Valor,
                    Data = r.Data,
                    Vencimento = null,
                    CategoriaId = categoriaIdEfetiva,
                    CategoriaNome = categoriaNome,
                    Recorrente = false,
                    Paga = false,
                    Recebida = r.Recebida,
                    ValorTexto = $"+ {r.Valor.ToString("C", PtBr)}",
                    ValorCor = r.Recebida ? "#10B981" : "#FBBF24",
                    TipoBadge = r.Recebida ? "✓ Recebida" : "⏳ A receber",
                    TipoBadgeCor = r.Recebida ? "#064E3B" : "#78350F",
                    ReceitaOriginal = r
                });
            }

            foreach (var d in despesas)
            {
                totalDespesas += d.Valor;
                if (d.Paga)
                {
                    totalDespesasPagas += d.Valor;
                }
                else
                {
                    totalDespesasPendentes += d.Valor;
                }

                Guid? categoriaIdEfetiva = null;
                string categoriaNome = "Sem categoria";
                if (d.CategoriaId.HasValue && _categoriasPorId.TryGetValue(d.CategoriaId.Value, out var nomeCat))
                {
                    categoriaIdEfetiva = d.CategoriaId.Value;
                    categoriaNome = nomeCat;
                }

                var chaveResumo = categoriaIdEfetiva ?? Guid.Empty;
                despesasPorCategoria[chaveResumo] = despesasPorCategoria.TryGetValue(chaveResumo, out var acumulado)
                    ? acumulado + d.Valor
                    : d.Valor;

                todosItens.Add(new TransacaoItemViewModel
                {
                    Id = d.Id,
                    Tipo = "Despesa",
                    Descricao = d.Descricao,
                    Valor = d.Valor,
                    Data = d.Data,
                    Vencimento = d.Vencimento,
                    CategoriaId = categoriaIdEfetiva,
                    CategoriaNome = categoriaNome,
                    Recorrente = d.Recorrente,
                    Paga = d.Paga,
                    ValorTexto = $"- {d.Valor.ToString("C", PtBr)}",
                    ValorCor = "#EF4444",
                    TipoBadge = d.Recorrente ? "Recorrente" : "Despesa",
                    TipoBadgeCor = d.Recorrente ? "#4C1D95" : "#7F1D1D",
                    DespesaOriginal = d
                });
            }

            var saldoMes = totalReceitasRecebidas - totalDespesas;

            double proporcaoDespesas;
            string proporcaoTexto;
            if (totalReceitasRecebidas > 0)
            {
                var perc = (double)(totalDespesas / totalReceitasRecebidas);
                proporcaoDespesas = Math.Clamp(perc, 0.0, 1.0);
                proporcaoTexto = $"{perc:P0} das receitas comprometidas com despesas";
            }
            else if (totalDespesas > 0)
            {
                proporcaoDespesas = 1.0;
                proporcaoTexto = "Despesas realizadas sem receitas registradas";
            }
            else
            {
                proporcaoDespesas = 0.0;
                proporcaoTexto = "Nenhuma movimentação registrada no mês";
            }

            var resumoCategoriasDespesas = ConstruirResumoCategorias(despesasPorCategoria, totalDespesas, isReceita: false);
            var resumoCategoriasReceitas = ConstruirResumoCategorias(receitasPorCategoria, totalReceitasAtivas, isReceita: true);

            var ordenados = todosItens
                .OrderByDescending(x => x.Data)
                .ThenByDescending(x => x.Descricao)
                .ToList();

            var mesCache = new ExtratoMesCache(
                totalReceitasRecebidas,
                totalReceitasPendentes,
                totalDespesas,
                totalDespesasPagas,
                totalDespesasPendentes,
                saldoMes,
                proporcaoDespesas,
                proporcaoTexto,
                resumoCategoriasDespesas,
                resumoCategoriasReceitas,
                ordenados);

            _cacheMeses[(ano, mes)] = mesCache;
            AplicarCacheMes(mesCache, versaoAtual, ano, mes);
        }
        finally
        {
            if (!token.IsCancellationRequested)
            {
                IsCarregando = false;
            }
        }
    }

    private List<ResumoCategoriaItemViewModel> ConstruirResumoCategorias(
        Dictionary<Guid, decimal> totaisPorCategoria,
        decimal totalGeral,
        bool isReceita)
    {
        var resultado = new List<ResumoCategoriaItemViewModel>(totaisPorCategoria.Count);
        foreach (var kvp in totaisPorCategoria.OrderByDescending(x => x.Value))
        {
            var isSemCategoria = kvp.Key == Guid.Empty;
            var nomeCategoria = isSemCategoria
                ? "Sem categoria"
                : (_categoriasPorId.TryGetValue(kvp.Key, out var n) ? n : "Sem categoria");
            var percentual = totalGeral > 0 ? Math.Clamp((double)(kvp.Value / totalGeral), 0.0, 1.0) : 0.0;

            resultado.Add(new ResumoCategoriaItemViewModel
            {
                CategoriaId = isSemCategoria ? null : kvp.Key,
                IsSemCategoria = isSemCategoria,
                IsReceita = isReceita,
                Nome = nomeCategoria,
                Total = kvp.Value,
                ValorTexto = kvp.Value.ToString("C", PtBr),
                Percentual = percentual,
                PercentualTexto = $"{percentual:P0}"
            });
        }

        return resultado;
    }

    private void AplicarCacheMes(ExtratoMesCache cache, long versaoAtual, int ano, int mes)
    {
        TotalReceitasMes = cache.TotalReceitasMes;
        TotalReceitasPendentesMes = cache.TotalReceitasPendentesMes;
        TotalDespesasMes = cache.TotalDespesasMes;
        TotalDespesasPagasMes = cache.TotalDespesasPagasMes;
        TotalDespesasPendentesMes = cache.TotalDespesasPendentesMes;
        SaldoMes = cache.SaldoMes;
        ProporcaoDespesas = cache.ProporcaoDespesas;
        ProporcaoTexto = cache.ProporcaoTexto;
        _resumoCategoriasDespesas = cache.ResumoCategoriasDespesas;
        _resumoCategoriasReceitas = cache.ResumoCategoriasReceitas;
        AtualizarResumoCategoriasExibido();

        _todasTransacoesMes = cache.TodosItens;
        _ultimaVersaoCarregada = versaoAtual;
        _ultimoAnoCarregado = ano;
        _ultimoMesCarregado = mes;

        AplicarFiltros();
    }

    private void AtualizarResumoCategoriasExibido()
    {
        var lista = IsResumoReceitas ? _resumoCategoriasReceitas : _resumoCategoriasDespesas;
        ResumoCategoriasAtual = new ObservableCollection<ResumoCategoriaItemViewModel>(lista);
        HasResumoCategorias = lista.Count > 0;
        MensagemResumoVazio = IsResumoReceitas
            ? "Nenhuma receita registrada neste mês."
            : "Nenhuma despesa registrada neste mês.";
        AtualizarSelecaoResumoCategorias();
    }

    [RelayCommand]
    public void SelecionarTipoResumoCategorias(string? tipo)
    {
        var novoTipo = string.Equals(tipo, "Receita", StringComparison.OrdinalIgnoreCase)
            ? "Receita"
            : "Despesa";

        if (TipoResumoCategorias == novoTipo)
        {
            return;
        }

        TipoResumoCategorias = novoTipo;
        IsResumoReceitas = novoTipo == "Receita";
        IsResumoDespesas = !IsResumoReceitas;
        AtualizarResumoCategoriasExibido();
    }

    [RelayCommand]
    public void AlternarMinimizarResumoCategorias()
    {
        IsResumoCategoriasMinimizado = !IsResumoCategoriasMinimizado;
        Preferences.Set(PrefResumoCategoriasMinimizado, IsResumoCategoriasMinimizado);
    }

    private void AtualizarCacheCategorias(List<Categoria> categoriasAtivas, long versaoAtual)
    {
        var dicionario = new Dictionary<Guid, string>(categoriasAtivas.Count);
        var opcoesReceita = new List<CategoriaOption> { CategoriaOption.SemCategoria };
        var opcoesDespesa = new List<CategoriaOption> { CategoriaOption.SemCategoria };
        var opcoesFiltro = new List<CategoriaFiltroOption>
        {
            CategoriaFiltroOption.Todas,
            CategoriaFiltroOption.SemCategoria
        };

        foreach (var cat in categoriasAtivas)
        {
            dicionario[cat.Id] = cat.Nome;

            if (string.Equals(cat.Tipo, "Receita", StringComparison.OrdinalIgnoreCase))
            {
                opcoesReceita.Add(new CategoriaOption(cat.Id, cat.Nome));
            }
            else if (string.Equals(cat.Tipo, "Despesa", StringComparison.OrdinalIgnoreCase))
            {
                opcoesDespesa.Add(new CategoriaOption(cat.Id, cat.Nome));
            }

            opcoesFiltro.Add(new CategoriaFiltroOption(cat.Id, false, cat.Nome));
        }

        _categoriasPorId = dicionario;
        _categoriasReceita = opcoesReceita;
        _categoriasDespesa = opcoesDespesa;

        var filtroAnterior = CategoriaFiltroSelecionada;
        _atualizandoFiltroCategoria = true;
        try
        {
            CategoriasFiltro = new ObservableCollection<CategoriaFiltroOption>(opcoesFiltro);

            if (filtroAnterior is null || filtroAnterior.IsTodas)
            {
                CategoriaFiltroSelecionada = opcoesFiltro[0];
            }
            else if (filtroAnterior.ApenasSemCategoria)
            {
                CategoriaFiltroSelecionada = opcoesFiltro[1];
            }
            else
            {
                CategoriaFiltroSelecionada = opcoesFiltro.FirstOrDefault(c => c.CategoriaId == filtroAnterior.CategoriaId)
                    ?? opcoesFiltro[0];
            }

            TemFiltroCategoriaAtivo = CategoriaFiltroSelecionada is not null && !CategoriaFiltroSelecionada.IsTodas;
        }
        finally
        {
            _atualizandoFiltroCategoria = false;
        }

        _versaoCategoriasCarregadas = versaoAtual;
    }

    partial void OnCategoriaFiltroSelecionadaChanged(CategoriaFiltroOption? value)
    {
        TemFiltroCategoriaAtivo = value is not null && !value.IsTodas;
        AtualizarSelecaoResumoCategorias();

        if (!_atualizandoFiltroCategoria)
        {
            CancelarDebouncePesquisa();
            AplicarFiltros();
        }
    }

    private void AtualizarSelecaoResumoCategorias()
    {
        var filtro = CategoriaFiltroSelecionada;
        foreach (var item in ResumoCategoriasAtual)
        {
            if (filtro is null || filtro.IsTodas)
            {
                item.IsSelecionada = false;
            }
            else if (filtro.ApenasSemCategoria)
            {
                item.IsSelecionada = item.IsSemCategoria;
            }
            else
            {
                item.IsSelecionada = !item.IsSemCategoria && item.CategoriaId == filtro.CategoriaId;
            }
        }
    }

    [RelayCommand]
    public void SelecionarCategoriaResumo(ResumoCategoriaItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        if (item.IsSelecionada)
        {
            LimparFiltroCategoria();
            return;
        }

        CategoriaFiltroOption? destino = item.IsSemCategoria
            ? CategoriasFiltro.FirstOrDefault(c => c.ApenasSemCategoria)
            : CategoriasFiltro.FirstOrDefault(c => c.CategoriaId == item.CategoriaId);

        if (destino is not null)
        {
            CategoriaFiltroSelecionada = destino;
        }
    }

    [RelayCommand]
    public void LimparFiltroCategoria()
    {
        var todas = CategoriasFiltro.FirstOrDefault(c => c.IsTodas) ?? CategoriaFiltroOption.Todas;
        CategoriaFiltroSelecionada = todas;
    }

    public CategoriasModalViewModel GetOrCreateCategoriasModalViewModel()
    {
        if (_categoriasModalViewModel is null)
        {
            _categoriasModalViewModel = new CategoriasModalViewModel(_financeService, _dialogService);
            _categoriasModalViewModel.CategoriasAlteradas += async () => await CarregarMesAsync();
            _categoriasModalViewModel.FecharSolicitado += () => IsCategoriasModalVisible = false;
        }

        return _categoriasModalViewModel;
    }

    [RelayCommand]
    public async Task AbrirGerenciarCategoriasAsync(string? tipo)
    {
        var modalVm = GetOrCreateCategoriasModalViewModel();
        await modalVm.CarregarAsync(string.IsNullOrWhiteSpace(tipo) ? "Despesa" : tipo);
        IsCategoriasModalVisible = true;
    }

    private void RecalcularResumoDoCache()
    {
        decimal totalReceitasRecebidas = 0m;
        decimal totalReceitasPendentes = 0m;
        decimal totalDespesas = 0m;
        decimal totalDespesasPagas = 0m;
        decimal totalDespesasPendentes = 0m;

        foreach (var item in _todasTransacoesMes)
        {
            if (item.IsReceita)
            {
                if (item.Recebida)
                {
                    totalReceitasRecebidas += item.Valor;
                }
                else
                {
                    totalReceitasPendentes += item.Valor;
                }
            }
            else if (item.IsDespesa)
            {
                totalDespesas += item.Valor;
                if (item.Paga)
                {
                    totalDespesasPagas += item.Valor;
                }
                else
                {
                    totalDespesasPendentes += item.Valor;
                }
            }
        }

        TotalReceitasPendentesMes = totalReceitasPendentes;
        TotalReceitasMes = totalReceitasRecebidas;
        TotalDespesasMes = totalDespesas;
        TotalDespesasPagasMes = totalDespesasPagas;
        TotalDespesasPendentesMes = totalDespesasPendentes;
        SaldoMes = TotalReceitasMes - TotalDespesasMes;

        if (TotalReceitasMes > 0)
        {
            var perc = (double)(TotalDespesasMes / TotalReceitasMes);
            ProporcaoDespesas = Math.Clamp(perc, 0.0, 1.0);
            ProporcaoTexto = $"{perc:P0} das receitas comprometidas com despesas";
        }
        else if (TotalDespesasMes > 0)
        {
            ProporcaoDespesas = 1.0;
            ProporcaoTexto = "Despesas realizadas sem receitas registradas";
        }
        else
        {
            ProporcaoDespesas = 0.0;
            ProporcaoTexto = "Nenhuma movimentação registrada no mês";
        }
    }

    partial void OnTextoPesquisaChanged(string value)
    {
        TemTextoPesquisa = !string.IsNullOrEmpty(value);
        var termoNormalizado = value?.Trim() ?? string.Empty;

        CancelarDebouncePesquisa();

        if (string.Equals(_ultimoTermoNormalizado, termoNormalizado, StringComparison.Ordinal))
        {
            return;
        }

        var cts = new CancellationTokenSource();
        _pesquisaDebounceCts = cts;
        _ = AplicarFiltrosComDebounceAsync(cts.Token);
    }

    private async Task AplicarFiltrosComDebounceAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(50, cancellationToken);
            if (!cancellationToken.IsCancellationRequested)
            {
                AplicarFiltros();
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void CancelarDebouncePesquisa()
    {
        _pesquisaDebounceCts?.Cancel();
        _pesquisaDebounceCts?.Dispose();
        _pesquisaDebounceCts = null;
    }

    [RelayCommand]
    public void LimparPesquisa()
    {
        CancelarDebouncePesquisa();
        TextoPesquisa = string.Empty;

        if (!string.Equals(_ultimoTermoNormalizado, string.Empty, StringComparison.Ordinal))
        {
            CancelarDebouncePesquisa();
            AplicarFiltros();
        }
    }

    private static bool EstaVisivelNoFiltro(TransacaoItemViewModel item, string filtroTipo, string termo, CategoriaFiltroOption? filtroCategoria)
    {
        var passaTipo = filtroTipo switch
        {
            "Receitas" => item.IsReceita,
            "Despesas" => item.IsDespesa,
            "Pendentes" => item.IsDespesa && !item.Paga,
            "Atrasadas" => item.IsDespesa && item.IsAtrasada,
            "Pagas" => item.IsDespesa && item.Paga,
            _ => true
        };

        if (!passaTipo)
        {
            return false;
        }

        if (filtroCategoria is not null && !filtroCategoria.IsTodas)
        {
            var passaCategoria = filtroCategoria.ApenasSemCategoria
                ? !item.CategoriaId.HasValue
                : item.CategoriaId == filtroCategoria.CategoriaId;

            if (!passaCategoria)
            {
                return false;
            }
        }

        return CorrespondePesquisa(item.Descricao, termo);
    }

    private static bool CorrespondePesquisa(string? descricao, string termo)
    {
        if (string.IsNullOrEmpty(termo))
        {
            return true;
        }

        if (string.IsNullOrEmpty(descricao))
        {
            return false;
        }

        return PtBr.CompareInfo.IndexOf(
            descricao,
            termo,
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
    }

    private void AplicarFiltros()
    {
        var termo = TextoPesquisa?.Trim() ?? string.Empty;
        _ultimoTermoNormalizado = termo;

        var filtrados = new List<TransacaoItemViewModel>(_todasTransacoesMes.Count);
        var filtroCategoria = CategoriaFiltroSelecionada;
        foreach (var item in _todasTransacoesMes)
        {
            if (EstaVisivelNoFiltro(item, FiltroTipo, termo, filtroCategoria))
            {
                filtrados.Add(item);
            }
        }

        if (OrdenacaoValor == "MenorValor")
        {
            filtrados.Sort(CompararPorMenorValor);
        }
        else if (OrdenacaoValor == "MaiorValor")
        {
            filtrados.Sort(CompararPorMaiorValor);
        }

        SincronizarTransacoesInPlace(filtrados);
        TotalTransacoesMes = filtrados.Count;
        MensagemListaVazia = string.IsNullOrEmpty(termo) && !TemFiltroCategoriaAtivo
            ? "Nenhum lançamento encontrado neste mês."
            : "Nenhum lançamento encontrado para os filtros aplicados neste mês.";
        IsListaVazia = filtrados.Count == 0;
    }

    private static int CompararPorMenorValor(TransacaoItemViewModel a, TransacaoItemViewModel b)
    {
        var cmp = a.Valor.CompareTo(b.Valor);
        if (cmp != 0)
        {
            return cmp;
        }

        cmp = b.Data.CompareTo(a.Data);
        if (cmp != 0)
        {
            return cmp;
        }

        return string.Compare(b.Descricao, a.Descricao, StringComparison.Ordinal);
    }

    private static int CompararPorMaiorValor(TransacaoItemViewModel a, TransacaoItemViewModel b)
    {
        var cmp = b.Valor.CompareTo(a.Valor);
        if (cmp != 0)
        {
            return cmp;
        }

        cmp = b.Data.CompareTo(a.Data);
        if (cmp != 0)
        {
            return cmp;
        }

        return string.Compare(b.Descricao, a.Descricao, StringComparison.Ordinal);
    }

    private void SincronizarTransacoesInPlace(List<TransacaoItemViewModel> desejados)
    {
        if (Transacoes.Count == desejados.Count)
        {
            var identica = true;
            for (int i = 0; i < desejados.Count; i++)
            {
                if (!ReferenceEquals(Transacoes[i], desejados[i]))
                {
                    identica = false;
                    break;
                }
            }

            if (identica)
            {
                return;
            }
        }

        Transacoes.ReplaceAll(desejados);
    }

    [RelayCommand]
    public async Task MesAnteriorAsync()
    {
        MesReferencia = MesReferencia.AddMonths(-1);
        await CarregarMesAsync();
    }

    [RelayCommand]
    public async Task ProximoMesAsync()
    {
        MesReferencia = MesReferencia.AddMonths(1);
        await CarregarMesAsync();
    }

    [RelayCommand]
    public async Task MesAtualAsync()
    {
        MesReferencia = DateTime.Today;
        await CarregarMesAsync();
    }

    [RelayCommand]
    public void MudarFiltro(string tipo)
    {
        if (FiltroTipo == tipo)
        {
            return;
        }

        CancelarDebouncePesquisa();
        FiltroTipo = tipo;
        IsFiltroTodos = tipo == "Todos";
        IsFiltroReceitas = tipo == "Receitas";
        IsFiltroDespesas = tipo == "Despesas";
        IsFiltroPendentes = tipo == "Pendentes";
        IsFiltroAtrasadas = tipo == "Atrasadas";
        IsFiltroPagas = tipo == "Pagas";
        AplicarFiltros();
    }

    [RelayCommand]
    public void AlternarOrdenacaoValor(string? direcao)
    {
        var destino = string.Equals(OrdenacaoValor, direcao, StringComparison.Ordinal) ||
                      direcao is not ("MenorValor" or "MaiorValor")
            ? "Padrao"
            : direcao;

        if (string.Equals(OrdenacaoValor, destino, StringComparison.Ordinal))
        {
            return;
        }

        CancelarDebouncePesquisa();
        OrdenacaoValor = destino;
        IsOrdenacaoMenorValor = destino == "MenorValor";
        IsOrdenacaoMaiorValor = destino == "MaiorValor";
        AplicarFiltros();
    }

    [RelayCommand]
    public async Task AlternarStatusPagamentoAsync(TransacaoItemViewModel? item)
    {
        if (item is null || item.Tipo != "Despesa")
        {
            return;
        }

        if (!item.Paga)
        {
            var confirmar = await _dialogService.ShowConfirmationAsync(
                "Confirmar Pagamento",
                $"Marcar a despesa '{item.Descricao}' ({item.Valor.ToString("C", PtBr)}) como PAGA?",
                "Sim, marcar como Paga",
                "Cancelar");

            if (confirmar)
            {
                await _financeService.SetDespesaPagaAsync(item.Id, true);
                item.Paga = true;
                if (item.DespesaOriginal is not null)
                {
                    item.DespesaOriginal.Paga = true;
                }

                RecalcularResumoDoCache();
                AtualizarCacheMesAtual();
                if (FiltroTipo is "Pendentes" or "Atrasadas" or "Pagas")
                {
                    AplicarFiltros();
                }
            }
        }
        else
        {
            var confirmar = await _dialogService.ShowConfirmationAsync(
                "Reabrir Despesa",
                $"Deseja reabrir a despesa '{item.Descricao}' ({item.Valor.ToString("C", PtBr)}) como PENDENTE?",
                "Sim, reabrir",
                "Cancelar");

            if (confirmar)
            {
                await _financeService.SetDespesaPagaAsync(item.Id, false);
                item.Paga = false;
                if (item.DespesaOriginal is not null)
                {
                    item.DespesaOriginal.Paga = false;
                }

                RecalcularResumoDoCache();
                AtualizarCacheMesAtual();
                if (FiltroTipo is "Pendentes" or "Atrasadas" or "Pagas")
                {
                    AplicarFiltros();
                }
            }
        }
    }

    [RelayCommand]
    public async Task AlternarRecebimentoAsync(TransacaoItemViewModel? item)
    {
        if (item is null || item.ReceitaOriginal is null)
        {
            return;
        }

        var novoStatus = !item.ReceitaOriginal.Recebida;
        await _financeService.MarcarReceitaComoRecebidaAsync(item.ReceitaOriginal.Id, novoStatus);
        item.ReceitaOriginal.Recebida = novoStatus;
        item.Recebida = novoStatus;
        item.ValorCor = novoStatus ? "#10B981" : "#FBBF24";
        item.TipoBadge = novoStatus ? "✓ Recebida" : "⏳ A receber";
        item.TipoBadgeCor = novoStatus ? "#064E3B" : "#78350F";

        RecalcularResumoDoCache();
        AtualizarCacheMesAtual();
    }

    private void AtualizarCacheMesAtual()
    {
        var novaVersao = _financeService.DataVersion;
        _ultimaVersaoCarregada = novaVersao;
        _versaoCacheMeses = novaVersao;
        _versaoCategoriasCarregadas = novaVersao;
        _cacheMeses.Clear();
        _cacheMeses[(MesReferencia.Year, MesReferencia.Month)] = new ExtratoMesCache(
            TotalReceitasMes,
            TotalReceitasPendentesMes,
            TotalDespesasMes,
            TotalDespesasPagasMes,
            TotalDespesasPendentesMes,
            SaldoMes,
            ProporcaoDespesas,
            ProporcaoTexto,
            _resumoCategoriasDespesas,
            _resumoCategoriasReceitas,
            _todasTransacoesMes);
    }

    [RelayCommand]
    public void EditarTransacao(TransacaoItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        _editingId = item.Id;
        _editingTipo = item.Tipo;
        IsEditModalVisible = true;

        EditDescricao = item.Descricao;
        EditValor = item.Valor.ToString("N2", PtBr);
        EditData = item.Data;

        if (item.Tipo == "Receita")
        {
            EditModalTitle = "Editar receita";
            IsEditRecorrenteVisible = false;
            IsEditVencimentoVisible = false;
            IsEditPagaVisible = false;
            EditPaga = false;
            IsEditReceitaRecebidaVisible = true;
            EditReceitaRecebida = item.Recebida;
            EditCategoriasDisponiveis = new ObservableCollection<CategoriaOption>(_categoriasReceita);
        }
        else
        {
            EditModalTitle = "Editar despesa";
            IsEditRecorrenteVisible = true;
            IsEditVencimentoVisible = true;
            IsEditPagaVisible = true;
            IsEditReceitaRecebidaVisible = false;
            EditReceitaRecebida = true;
            EditRecorrente = item.Recorrente;
            EditPaga = item.Paga;
            EditVencimento = item.Vencimento ?? item.Data;
            EditCategoriasDisponiveis = new ObservableCollection<CategoriaOption>(_categoriasDespesa);
        }

        EditCategoriaSelecionada = EditCategoriasDisponiveis.FirstOrDefault(c => c.Id == item.CategoriaId)
            ?? EditCategoriasDisponiveis.FirstOrDefault()
            ?? CategoriaOption.SemCategoria;
    }

    [RelayCommand]
    public async Task ExcluirTransacaoAsync(TransacaoItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        var confirm = await _dialogService.ShowConfirmationAsync(
            $"Excluir {item.Tipo.ToLowerInvariant()}",
            $"Tem certeza que deseja excluir '{item.Descricao}'?",
            "Excluir",
            "Cancelar");

        if (!confirm)
        {
            return;
        }

        if (item.Tipo == "Receita")
        {
            bool excluirFuturas = false;
            var receita = item.ReceitaOriginal ?? await _financeService.GetReceitaAsync(item.Id);
            if (receita != null && receita.GrupoId.HasValue)
            {
                excluirFuturas = await _dialogService.ShowConfirmationAsync(
                    "Excluir parcelas futuras?",
                    "Esta receita faz parte de um grupo. Deseja excluir APENAS esta receita ou também TODAS as parcelas futuras?",
                    "Todas as futuras",
                    "Apenas esta");
            }

            await _financeService.DeleteReceitaAsync(item.Id, excluirFuturas);
        }
        else
        {
            bool excluirFuturas = false;
            var despesa = await _financeService.GetDespesaAsync(item.Id);
            if (despesa != null && despesa.GrupoId.HasValue)
            {
                excluirFuturas = await _dialogService.ShowConfirmationAsync(
                    "Excluir parcelas futuras?",
                    "Esta despesa faz parte de um grupo. Deseja excluir APENAS esta despesa ou também TODAS as parcelas futuras?",
                    "Todas as futuras",
                    "Apenas esta");
            }

            await _financeService.DeleteDespesaAsync(item.Id, excluirFuturas);
        }

        if (_editingId == item.Id)
        {
            FecharEdicaoModal();
        }

        await CarregarMesAsync();
    }

    [RelayCommand]
    public async Task SalvarEdicaoModalAsync()
    {
        if (!TryParseMoney(EditValor, out var valor) || valor <= 0)
        {
            await _dialogService.ShowAlertAsync("Atenção", "Informe um valor válido e maior que zero.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(EditDescricao))
        {
            await _dialogService.ShowAlertAsync("Atenção", "Informe a descrição.", "OK");
            return;
        }

        if (!_editingId.HasValue)
        {
            return;
        }

        if (_editingTipo == "Receita")
        {
            bool atualizarFuturas = false;
            var receita = await _financeService.GetReceitaAsync(_editingId.Value);
            if (receita != null && receita.GrupoId.HasValue)
            {
                atualizarFuturas = await _dialogService.ShowConfirmationAsync(
                    "Atualizar parcelas futuras?",
                    "Deseja aplicar essa alteração apenas a esta receita ou também a todas as parcelas futuras deste grupo?",
                    "Também às futuras",
                    "Apenas a esta");
            }

            await _financeService.UpdateReceitaAsync(
                _editingId.Value,
                EditDescricao.Trim(),
                valor,
                EditData,
                EditCategoriaSelecionada?.Id,
                EditReceitaRecebida,
                atualizarFuturas);
        }
        else
        {
            bool atualizarFuturas = false;
            var despesa = await _financeService.GetDespesaAsync(_editingId.Value);
            if (despesa != null && despesa.GrupoId.HasValue)
            {
                atualizarFuturas = await _dialogService.ShowConfirmationAsync(
                    "Atualizar parcelas futuras?",
                    "Deseja aplicar essa alteração apenas a esta despesa ou também a todas as parcelas futuras deste grupo?",
                    "Também às futuras",
                    "Apenas a esta");
            }

            await _financeService.UpdateDespesaAsync(
                _editingId.Value,
                EditDescricao.Trim(),
                valor,
                EditData,
                EditCategoriaSelecionada?.Id,
                EditVencimento,
                atualizarFuturas,
                EditPaga);
        }

        FecharEdicaoModal();
        await CarregarMesAsync();
    }

    [RelayCommand]
    public void FecharEdicaoModal()
    {
        _editingId = null;
        _editingTipo = string.Empty;
        IsEditModalVisible = false;
        EditModalTitle = "Editar";
        EditDescricao = string.Empty;
        EditValor = string.Empty;
        EditData = DateTime.Today;
        EditRecorrente = false;
        EditPaga = false;
        EditVencimento = DateTime.Today;
        EditReceitaRecebida = true;
        EditCategoriaSelecionada = CategoriaOption.SemCategoria;
        IsEditRecorrenteVisible = false;
        IsEditVencimentoVisible = false;
        IsEditPagaVisible = false;
        IsEditReceitaRecebidaVisible = false;
    }

    [RelayCommand]
    public async Task ExplicarMetricaAsync(string? metrica)
    {
        switch (metrica?.ToLowerInvariant())
        {
            case "balanco":
                await _dialogService.ShowAlertAsync(
                    "Balanço do Mês",
                    "É a diferença entre o que você recebeu e o que gastou exclusivamente neste mês selecionado.\n\n" +
                    "• Fórmula: Receitas do Mês − Despesas do Mês\n\n" +
                    "Mostra se as suas contas fecharam no positivo ou negativo no período.",
                    "Entendi");
                break;

            case "receitas":
                await _dialogService.ShowAlertAsync(
                    "Entradas do Mês",
                    "Soma bruta de todas as receitas e rendimentos registrados neste mês selecionado.",
                    "Entendi");
                break;

            case "despesas":
                await _dialogService.ShowAlertAsync(
                    "Saídas do Mês",
                    "Soma de todas as contas e despesas registradas para este mês selecionado.",
                    "Entendi");
                break;

            case "pendentes":
                await _dialogService.ShowAlertAsync(
                    "A Pagar (Pendente)",
                    "Total de despesas deste mês que ainda NÃO foram quitadas.\n\n" +
                    "Toque no badge '⏳ PENDENTE' de uma despesa para marcá-la como paga.",
                    "Entendi");
                break;

            case "pagas":
                await _dialogService.ShowAlertAsync(
                    "Já Pago",
                    "Total de contas deste mês que você já quitou e marcou como '✓ PAGA'.",
                    "Entendi");
                break;
        }
    }

    private void AtualizarTextoMes()
    {
        var hoje = DateTime.Today;
        IsMesAtual = MesReferencia.Year == hoje.Year && MesReferencia.Month == hoje.Month;
        IsMesDiferenteDoAtual = !IsMesAtual;

        var nomeMes = MesReferencia.ToString("MMMM", PtBr);
        // Primeira letra maiúscula
        if (nomeMes.Length > 0)
        {
            nomeMes = char.ToUpper(nomeMes[0]) + nomeMes[1..];
        }

        MesAnoTexto = $"{nomeMes} de {MesReferencia.Year}";
    }

    private static bool TryParseMoney(string? value, out decimal amount)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            amount = 0m;
            return false;
        }

        var sanitized = value.Trim()
            .Replace("R$", string.Empty, StringComparison.OrdinalIgnoreCase)
            .Replace(" ", string.Empty);

        if (decimal.TryParse(sanitized, NumberStyles.Number, PtBr, out amount))
        {
            return true;
        }

        var normalized = sanitized.Replace(".", string.Empty).Replace(",", ".");
        return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
    }
}

public partial class TransacaoItemViewModel : ObservableObject
{
    [ObservableProperty]
    public partial bool IsVisivel { get; set; } = true;

    public Guid Id { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
    public DateTime? Vencimento { get; set; }
    public bool HasVencimento => Vencimento.HasValue;
    public Guid? CategoriaId { get; set; }
    public string CategoriaNome { get; set; } = "Sem categoria";
    public bool HasCategoria => CategoriaId.HasValue && !string.IsNullOrWhiteSpace(CategoriaNome);
    public bool Recorrente { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusPagamentoTexto))]
    [NotifyPropertyChangedFor(nameof(StatusPagamentoCor))]
    [NotifyPropertyChangedFor(nameof(StatusPagamentoFundo))]
    [NotifyPropertyChangedFor(nameof(StatusPagamentoIcone))]
    [NotifyPropertyChangedFor(nameof(IsAtrasada))]
    [NotifyPropertyChangedFor(nameof(IsVencendoEmBreve))]
    [NotifyPropertyChangedFor(nameof(HasAlertaVencimento))]
    [NotifyPropertyChangedFor(nameof(AlertaVencimentoTexto))]
    [NotifyPropertyChangedFor(nameof(AlertaVencimentoCor))]
    [NotifyPropertyChangedFor(nameof(AlertaVencimentoFundo))]
    public partial bool Paga { get; set; }

    public bool IsDespesa => Tipo == "Despesa";
    public string StatusPagamentoTexto => Paga ? "PAGA" : "PENDENTE";
    public string StatusPagamentoCor => Paga ? "#34D399" : "#FBBF24";
    public string StatusPagamentoFundo => Paga ? "#064E3B" : "#451A03";
    public string StatusPagamentoIcone => Paga ? "✓" : "⏳";

    public bool IsAtrasada => IsDespesa && !Paga && Vencimento.HasValue && Vencimento.Value.Date < DateTime.Today;

    public bool IsVencendoEmBreve
    {
        get
        {
            if (!IsDespesa || Paga || !Vencimento.HasValue)
            {
                return false;
            }

            var hoje = DateTime.Today;
            var venc = Vencimento.Value.Date;
            return venc >= hoje && venc <= hoje.AddDays(3);
        }
    }

    public bool HasAlertaVencimento => IsAtrasada || IsVencendoEmBreve;

    public string AlertaVencimentoTexto
    {
        get
        {
            if (IsAtrasada)
            {
                return "⚠ ATRASADA";
            }

            if (IsVencendoEmBreve && Vencimento.HasValue)
            {
                var dias = (Vencimento.Value.Date - DateTime.Today).Days;
                return dias switch
                {
                    0 => "⏰ VENCE HOJE",
                    1 => "⏰ VENCE AMANHÃ",
                    _ => $"⏰ VENCE EM {dias}D"
                };
            }

            return string.Empty;
        }
    }

    public string AlertaVencimentoCor => "#FFFFFF";
    public string AlertaVencimentoFundo => IsAtrasada ? "#DC2626" : "#D97706";

    [ObservableProperty]
    public partial bool Recebida { get; set; } = true;

    public bool IsReceita => Tipo == "Receita";
    public string ValorTexto { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ValorCor { get; set; } = "#FFFFFF";

    [ObservableProperty]
    public partial string TipoBadge { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string TipoBadgeCor { get; set; } = "#374151";
    public Receita? ReceitaOriginal { get; set; }
    public Despesa? DespesaOriginal { get; set; }
}

public partial class ResumoCategoriaItemViewModel : ObservableObject
{
    public Guid? CategoriaId { get; set; }
    public bool IsSemCategoria { get; set; }
    public bool IsReceita { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public string ValorTexto { get; set; } = string.Empty;
    public double Percentual { get; set; }
    public string PercentualTexto { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsSelecionada { get; set; }
}

public sealed class BatchObservableCollection<T> : ObservableCollection<T>
{
    public void ReplaceAll(IReadOnlyList<T> items)
    {
        CheckReentrancy();
        Items.Clear();
        for (int i = 0; i < items.Count; i++)
        {
            Items.Add(items[i]);
        }

        OnPropertyChanged(new PropertyChangedEventArgs(nameof(Count)));
        OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
        OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
    }
}
