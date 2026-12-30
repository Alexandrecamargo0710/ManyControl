using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ManyControl.Models;
using ManyControl.Services;

namespace ManyControl.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    private readonly FinanceService _financeService;
    private readonly SyncService _syncService;
    private readonly UpdateService _updateService;
    private readonly IDialogService _dialogService;
    private static bool _hasCheckedUpdateOnStartup = false;
    private static bool _hasAutoSyncedOnStartup = false;

    // Filtro e Métricas do Mês Selecionado
    [ObservableProperty]
    public partial DateTime DataReferencia { get; set; } = DateTime.Today;

    [ObservableProperty]
    public partial bool IsDarkTheme { get; set; } = true;

    [ObservableProperty]
    public partial string MesAnoTexto { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsMesAtual { get; set; } = true;

    [ObservableProperty]
    public partial bool IsMesDiferenteDoAtual { get; set; }

    [ObservableProperty]
    public partial decimal ReceitasMes { get; set; }

    [ObservableProperty]
    public partial decimal DespesasMes { get; set; }

    [ObservableProperty]
    public partial decimal BalancoMes { get; set; }

    [ObservableProperty]
    public partial decimal DespesasPagasMes { get; set; }

    [ObservableProperty]
    public partial decimal DespesasPendentesMes { get; set; }

    [ObservableProperty]
    public partial bool HasAlertaVencimentos { get; set; }

    [ObservableProperty]
    public partial bool HasDespesasAtrasadas { get; set; }

    [ObservableProperty]
    public partial string AlertaVencimentosTitulo { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string AlertaVencimentosDetalhe { get; set; } = string.Empty;

    // Sincronização
    [ObservableProperty]
    public partial string LastSyncText { get; set; } = "Nunca sincronizado";

    [ObservableProperty]
    public partial string LastSyncModeText { get; set; } = "Última ação: nenhuma";

    [ObservableProperty]
    public partial string SyncStatusText { get; set; } = "Tudo sincronizado";

    [ObservableProperty]
    public partial bool IsSyncing { get; set; }

    [ObservableProperty]
    public partial bool IsDownloadingUpdate { get; set; }

    [ObservableProperty]
    public partial double UpdateProgress { get; set; }

    [ObservableProperty]
    public partial string UpdateProgressText { get; set; } = string.Empty;

    // Listas Recentes do Mês
    [ObservableProperty] public partial ObservableCollection<Receita> ReceitasRecentes { get; set; } = new();
    [ObservableProperty] public partial ObservableCollection<Despesa> DespesasRecentes { get; set; } = new();

    // Categorias (carregadas em memória por DataVersion)
    [ObservableProperty] public partial ObservableCollection<CategoriaOption> CategoriasReceita { get; set; } = new([CategoriaOption.SemCategoria]);
    [ObservableProperty] public partial ObservableCollection<CategoriaOption> CategoriasDespesa { get; set; } = new([CategoriaOption.SemCategoria]);

    [ObservableProperty]
    public partial CategoriaOption? ReceitaCategoriaSelecionada { get; set; } = CategoriaOption.SemCategoria;

    [ObservableProperty]
    public partial CategoriaOption? DespesaCategoriaSelecionada { get; set; } = CategoriaOption.SemCategoria;

    [ObservableProperty] public partial ObservableCollection<CategoriaOption> EditCategoriasDisponiveis { get; set; } = new([CategoriaOption.SemCategoria]);

    [ObservableProperty]
    public partial CategoriaOption? EditCategoriaSelecionada { get; set; } = CategoriaOption.SemCategoria;

    [ObservableProperty]
    public partial bool IsCategoriasModalVisible { get; set; }

    // Formulário Nova Receita
    [ObservableProperty]
    public partial string ReceitaDescricao { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ReceitaValor { get; set; } = string.Empty;

    [ObservableProperty]
    public partial DateTime ReceitaData { get; set; } = DateTime.Today;

    [ObservableProperty]
    public partial bool ReceitaRecebida { get; set; } = true;

    [ObservableProperty]
    public partial bool ReceitaRecorrente { get; set; }

    [ObservableProperty]
    public partial int ReceitaRepetirMeses { get; set; } = 2;

    [ObservableProperty]
    public partial decimal TotalReceitasPendentes { get; set; }

    // Formulário Nova Despesa
    [ObservableProperty]
    public partial string DespesaDescricao { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string DespesaValor { get; set; } = string.Empty;

    [ObservableProperty]
    public partial DateTime DespesaData { get; set; } = DateTime.Today;

    [ObservableProperty]
    public partial DateTime DespesaVencimento { get; set; } = DateTime.Today;

    [ObservableProperty]
    public partial bool DespesaRecorrente { get; set; }

    [ObservableProperty]
    public partial int RepetirMeses { get; set; } = 2;

    [ObservableProperty]
    public partial bool DespesaPaga { get; set; }

    // Modal de Edição (Overlay)
    [ObservableProperty]
    public partial bool IsEditModalVisible { get; set; }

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

    private sealed record MainMesCache(
        decimal TotalReceitasPendentes,
        decimal ReceitasMes,
        decimal DespesasMes,
        decimal BalancoMes,
        decimal DespesasPagasMes,
        decimal DespesasPendentesMes,
        bool HasAlertaVencimentos,
        bool HasDespesasAtrasadas,
        string AlertaVencimentosTitulo,
        string AlertaVencimentosDetalhe,
        List<Receita> ReceitasRecentes,
        List<Despesa> DespesasRecentes);

    private Guid? _editingReceitaId;
    private Guid? _editingDespesaId;
    private EditMode _currentEditMode = EditMode.None;
    private readonly Dictionary<(int Ano, int Mes), MainMesCache> _cacheMeses = new();
    private long _versaoCacheMeses = -1;
    private long _versaoCategoriasCarregadas = -1;
    private CategoriasModalViewModel? _categoriasModalViewModel;
    private DateTime _ultimaDataReferenciaHoje = DateTime.Today;
    private CancellationTokenSource? _carregarDadosCts;
    private long _ultimaVersaoCarregada = -1;
    private int _ultimoAnoCarregado;
    private int _ultimoMesCarregado;

    public MainViewModel(FinanceService financeService, SyncService syncService, UpdateService updateService, IDialogService dialogService)
    {
        _financeService = financeService;
        _syncService = syncService;
        _updateService = updateService;
        _dialogService = dialogService;
        IsDarkTheme = Preferences.Get("app_theme", "Dark") != "Light";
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
    public async Task CarregarDadosAsync()
    {
        SincronizarTema();
        AtualizarTextoMes();

        LastSyncText = _syncService.GetLastSyncText();
        LastSyncModeText = _syncService.GetLastSyncModeText();

        var ano = DataReferencia.Year;
        var mes = DataReferencia.Month;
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

        _carregarDadosCts?.Cancel();
        _carregarDadosCts?.Dispose();
        var cts = new CancellationTokenSource();
        _carregarDadosCts = cts;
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
            AtualizarOpcoesCategorias(await categoriasTask, versaoAtual);
        }

        var receitasDoMes = await receitasTask;
        var despesasDoMes = await despesasTask;

        decimal totalReceitasRecebidas = 0m;
        decimal totalReceitasPendentes = 0m;
        foreach (var r in receitasDoMes)
        {
            if (r.Recebida)
            {
                totalReceitasRecebidas += r.Valor;
            }
            else
            {
                totalReceitasPendentes += r.Valor;
            }
        }

        decimal despesasMes = 0m;
        decimal despesasPagasMes = 0m;
        decimal despesasPendentesMes = 0m;
        int qtdAtrasadas = 0;
        decimal valorAtrasadas = 0m;
        int qtdVencendo = 0;
        decimal valorVencendo = 0m;
        var limiteVencendo = hoje.AddDays(3);

        foreach (var d in despesasDoMes)
        {
            despesasMes += d.Valor;
            if (d.Paga)
            {
                despesasPagasMes += d.Valor;
            }
            else
            {
                despesasPendentesMes += d.Valor;
                if (d.Vencimento.HasValue)
                {
                    var venc = d.Vencimento.Value.Date;
                    if (venc < hoje)
                    {
                        qtdAtrasadas++;
                        valorAtrasadas += d.Valor;
                    }
                    else if (venc <= limiteVencendo)
                    {
                        qtdVencendo++;
                        valorVencendo += d.Valor;
                    }
                }
            }
        }

        var balancoMes = totalReceitasRecebidas - despesasMes;
        var hasAlertaVencimentos = qtdAtrasadas > 0 || qtdVencendo > 0;
        var hasDespesasAtrasadas = qtdAtrasadas > 0;
        string alertaTitulo = string.Empty;
        string alertaDetalhe = string.Empty;

        if (qtdAtrasadas > 0 && qtdVencendo > 0)
        {
            alertaTitulo = "Atenção aos vencimentos deste mês";
            alertaDetalhe = $"{qtdAtrasadas} atrasada(s) ({valorAtrasadas.ToString("C", PtBr)}) • {qtdVencendo} vencendo em breve ({valorVencendo.ToString("C", PtBr)})";
        }
        else if (qtdAtrasadas > 0)
        {
            alertaTitulo = qtdAtrasadas == 1 ? "1 despesa atrasada neste mês" : $"{qtdAtrasadas} despesas atrasadas neste mês";
            alertaDetalhe = $"Total em atraso: {valorAtrasadas.ToString("C", PtBr)}";
        }
        else if (qtdVencendo > 0)
        {
            alertaTitulo = qtdVencendo == 1 ? "1 despesa vencendo em breve" : $"{qtdVencendo} despesas vencendo em breve";
            alertaDetalhe = $"Total nos próximos 3 dias: {valorVencendo.ToString("C", PtBr)}";
        }

        var mesCache = new MainMesCache(
            totalReceitasPendentes,
            totalReceitasRecebidas,
            despesasMes,
            balancoMes,
            despesasPagasMes,
            despesasPendentesMes,
            hasAlertaVencimentos,
            hasDespesasAtrasadas,
            alertaTitulo,
            alertaDetalhe,
            receitasDoMes.Take(6).ToList(),
            despesasDoMes.Take(6).ToList());

        _cacheMeses[(ano, mes)] = mesCache;
        AplicarCacheMes(mesCache, versaoAtual, ano, mes);

        if (!_hasAutoSyncedOnStartup)
        {
            _hasAutoSyncedOnStartup = true;
            _ = Task.Run(SincronizarInicialAutomaticoAsync);
        }

        if (!_hasCheckedUpdateOnStartup)
        {
            _hasCheckedUpdateOnStartup = true;
            _ = Task.Run(VerificarAtualizacaoInicialAsync);
        }
    }

    private void AplicarCacheMes(MainMesCache cache, long versaoAtual, int ano, int mes)
    {
        TotalReceitasPendentes = cache.TotalReceitasPendentes;
        ReceitasMes = cache.ReceitasMes;
        DespesasMes = cache.DespesasMes;
        BalancoMes = cache.BalancoMes;
        DespesasPagasMes = cache.DespesasPagasMes;
        DespesasPendentesMes = cache.DespesasPendentesMes;
        HasAlertaVencimentos = cache.HasAlertaVencimentos;
        HasDespesasAtrasadas = cache.HasDespesasAtrasadas;
        AlertaVencimentosTitulo = cache.AlertaVencimentosTitulo;
        AlertaVencimentosDetalhe = cache.AlertaVencimentosDetalhe;
        ReceitasRecentes = new ObservableCollection<Receita>(cache.ReceitasRecentes);
        DespesasRecentes = new ObservableCollection<Despesa>(cache.DespesasRecentes);

        _ultimaVersaoCarregada = versaoAtual;
        _ultimoAnoCarregado = ano;
        _ultimoMesCarregado = mes;
        SyncStatusText = "Tudo sincronizado";
    }

    [RelayCommand]
    public async Task MesAnteriorAsync()
    {
        DataReferencia = DataReferencia.AddMonths(-1);
        await CarregarDadosAsync();
    }

    [RelayCommand]
    public async Task ProximoMesAsync()
    {
        DataReferencia = DataReferencia.AddMonths(1);
        await CarregarDadosAsync();
    }

    [RelayCommand]
    public async Task MesAtualAsync()
    {
        DataReferencia = DateTime.Today;
        await CarregarDadosAsync();
    }

    [RelayCommand]
    public async Task ExplicarMetricaAsync(string? metrica)
    {
        switch (metrica?.ToLowerInvariant())
        {
            case "balanco":
                await _dialogService.ShowAlertAsync(
                    "Balanço do Mês",
                    "É o que sobrou (ou faltou) exclusivamente neste mês selecionado.\n\n" +
                    "• Fórmula: Receitas do Mês − Despesas do Mês\n\n" +
                    "Mostra se as suas contas fecharam no positivo ou negativo no período.",
                    "Entendi");
                break;

            case "receitas":
                await _dialogService.ShowAlertAsync(
                    "Receitas do Mês",
                    "Soma bruta de todas as entradas financeiras (salários, vendas, etc.) registradas no mês selecionado.",
                    "Entendi");
                break;

            case "despesas":
                await _dialogService.ShowAlertAsync(
                    "Despesas do Mês",
                    "Soma de todas as contas e gastos registrados para o mês selecionado.",
                    "Entendi");
                break;

            case "pendentes":
                await _dialogService.ShowAlertAsync(
                    "A Pagar (Pendente)",
                    "Total de despesas deste mês que ainda NÃO foram pagas.\n\n" +
                    "Toque no badge '⏳ PENDENTE' de uma despesa para marcá-la como paga assim que quitar a conta.",
                    "Entendi");
                break;

            case "pagas":
                await _dialogService.ShowAlertAsync(
                    "Já Pago",
                    "Total de despesas deste mês que já foram quitadas e marcadas como '✓ PAGA'.",
                    "Entendi");
                break;
        }
    }

    private void AtualizarTextoMes()
    {
        var hoje = DateTime.Today;
        IsMesAtual = DataReferencia.Year == hoje.Year && DataReferencia.Month == hoje.Month;
        IsMesDiferenteDoAtual = !IsMesAtual;

        var nomeMes = DataReferencia.ToString("MMMM", PtBr);
        if (!string.IsNullOrEmpty(nomeMes))
        {
            nomeMes = char.ToUpper(nomeMes[0]) + nomeMes[1..];
        }

        MesAnoTexto = $"{nomeMes} de {DataReferencia.Year}";
    }

    [RelayCommand]
    public async Task SalvarReceitaAsync()
    {
        if (!TryParseMoney(ReceitaValor, out var valor) || valor <= 0)
        {
            await _dialogService.ShowAlertAsync("Atenção", "Informe um valor válido e maior que zero para a receita.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(ReceitaDescricao))
        {
            await _dialogService.ShowAlertAsync("Atenção", "Informe a descrição da receita.", "OK");
            return;
        }

        int repetir = ReceitaRecorrente ? ReceitaRepetirMeses : 1;

        await _financeService.AddReceitaAsync(
            ReceitaDescricao.Trim(),
            valor,
            ReceitaData,
            ReceitaCategoriaSelecionada?.Id,
            ReceitaRecebida,
            repetir);

        LimparFormularioReceita();
        await CarregarDadosAsync();
    }

    [RelayCommand]
    public void CancelarReceita()
    {
        LimparFormularioReceita();
    }

    [RelayCommand]
    public async Task SalvarDespesaAsync()
    {
        if (!TryParseMoney(DespesaValor, out var valor) || valor <= 0)
        {
            await _dialogService.ShowAlertAsync("Atenção", "Informe um valor válido e maior que zero para a despesa.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(DespesaDescricao))
        {
            await _dialogService.ShowAlertAsync("Atenção", "Informe a descrição da despesa.", "OK");
            return;
        }

        int repetir = DespesaRecorrente ? RepetirMeses : 1;

        await _financeService.AddDespesaAsync(
            DespesaDescricao.Trim(),
            valor,
            DespesaData,
            DespesaCategoriaSelecionada?.Id,
            DespesaVencimento,
            repetir,
            DespesaPaga);

        LimparFormularioDespesa();
        await CarregarDadosAsync();
    }

    [RelayCommand]
    public void CancelarDespesa()
    {
        LimparFormularioDespesa();
    }

    [RelayCommand]
    public async Task AlternarStatusPagamentoAsync(Despesa? despesa)
    {
        if (despesa is null)
        {
            return;
        }

        if (!despesa.Paga)
        {
            var confirmar = await _dialogService.ShowConfirmationAsync(
                "Confirmar Pagamento",
                $"Marcar a despesa '{despesa.Descricao}' ({despesa.Valor.ToString("C", PtBr)}) como PAGA?",
                "Sim, marcar como Paga",
                "Cancelar");

            if (confirmar)
            {
                await _financeService.SetDespesaPagaAsync(despesa.Id, true);
                await CarregarDadosAsync();
            }
        }
        else
        {
            var confirmar = await _dialogService.ShowConfirmationAsync(
                "Reabrir Despesa",
                $"Deseja reabrir a despesa '{despesa.Descricao}' ({despesa.Valor.ToString("C", PtBr)}) como PENDENTE?",
                "Sim, reabrir",
                "Cancelar");

            if (confirmar)
            {
                await _financeService.SetDespesaPagaAsync(despesa.Id, false);
                await CarregarDadosAsync();
            }
        }
    }

    [RelayCommand]
    public async Task SyncAsync()
    {
        IsSyncing = true;
        SyncStatusText = "Sincronizando...";
        try
        {
            var result = await _syncService.SyncAsync();
            SyncStatusText = result.Success ? "Tudo sincronizado" : result.Message;
            LastSyncModeText = _syncService.GetLastSyncModeText();
            await CarregarDadosAsync();

            if (!result.Success)
            {
                await _dialogService.ShowAlertAsync("Sincronização", result.Message, "OK");
            }
        }
        finally
        {
            IsSyncing = false;
        }
    }

    [RelayCommand]
    public async Task ImportSyncAsync()
    {
        try
        {
            var file = await _dialogService.PickFileAsync("Selecione o pacote de sincronização");
            if (file is null)
            {
                return;
            }

            await using var stream = await file.OpenReadAsync();
            var result = await _syncService.ImportAsync(stream);
            SyncStatusText = result.Success ? "Tudo sincronizado" : result.Message;
            LastSyncModeText = _syncService.GetLastSyncModeText();
            await CarregarDadosAsync();

            if (!result.Success)
            {
                await _dialogService.ShowAlertAsync("Sincronização", result.Message, "OK");
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowAlertAsync("Sincronização", ex.Message, "OK");
        }
    }

    [RelayCommand]
    public async Task AlternarRecebimentoReceitaAsync(Receita? receita)
    {
        if (receita is null)
        {
            return;
        }

        await _financeService.MarcarReceitaComoRecebidaAsync(receita.Id, !receita.Recebida);
        await CarregarDadosAsync();
    }

    [RelayCommand]
    public void EditarReceita(Receita? receita)
    {
        if (receita is null)
        {
            return;
        }

        _editingReceitaId = receita.Id;
        OpenEditModal(EditMode.Receita, receita.Descricao, receita.Valor, receita.Data, false, false, null, receita.Recebida, receita.CategoriaId);
    }

    [RelayCommand]
    public async Task ExcluirReceitaAsync(Receita? receita)
    {
        if (receita is null)
        {
            return;
        }

        var confirm = await _dialogService.ShowConfirmationAsync("Excluir receita", $"Excluir '{receita.Descricao}'?", "Excluir", "Cancelar");
        if (!confirm)
        {
            return;
        }

        bool excluirFuturas = false;
        if (receita.GrupoId.HasValue)
        {
            excluirFuturas = await _dialogService.ShowConfirmationAsync(
                "Excluir parcelas futuras?",
                "Esta receita faz parte de um grupo. Deseja excluir APENAS esta receita ou também TODAS as parcelas futuras?",
                "Todas as futuras",
                "Apenas esta");
        }

        await _financeService.DeleteReceitaAsync(receita.Id, excluirFuturas);
        if (_editingReceitaId == receita.Id)
        {
            FecharEdicaoModal();
        }

        await CarregarDadosAsync();
    }

    [RelayCommand]
    public void EditarDespesa(Despesa? despesa)
    {
        if (despesa is null)
        {
            return;
        }

        _editingDespesaId = despesa.Id;
        OpenEditModal(EditMode.Despesa, despesa.Descricao, despesa.Valor, despesa.Data, despesa.Recorrente, despesa.Paga, despesa.Vencimento, true, despesa.CategoriaId);
    }

    [RelayCommand]
    public async Task ExcluirDespesaAsync(Despesa? despesa)
    {
        if (despesa is null)
        {
            return;
        }

        var confirm = await _dialogService.ShowConfirmationAsync("Excluir despesa", $"Excluir '{despesa.Descricao}'?", "Excluir", "Cancelar");
        if (!confirm)
        {
            return;
        }

        bool excluirFuturas = false;
        if (despesa.GrupoId.HasValue)
        {
            excluirFuturas = await _dialogService.ShowConfirmationAsync(
                "Excluir parcelas futuras?",
                "Esta despesa faz parte de um grupo. Deseja excluir APENAS esta despesa ou também TODAS as parcelas futuras?",
                "Todas as futuras",
                "Apenas esta");
        }

        await _financeService.DeleteDespesaAsync(despesa.Id, excluirFuturas);
        if (_editingDespesaId == despesa.Id)
        {
            FecharEdicaoModal();
        }

        await CarregarDadosAsync();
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

        if (_currentEditMode == EditMode.Receita && _editingReceitaId.HasValue)
        {
            bool atualizarFuturas = false;
            var receita = await _financeService.GetReceitaAsync(_editingReceitaId.Value);
            if (receita != null && receita.GrupoId.HasValue)
            {
                atualizarFuturas = await _dialogService.ShowConfirmationAsync(
                    "Atualizar parcelas futuras?",
                    "Deseja aplicar essa alteração apenas a esta receita ou também a todas as parcelas futuras deste grupo?",
                    "Também às futuras",
                    "Apenas a esta");
            }

            await _financeService.UpdateReceitaAsync(
                _editingReceitaId.Value,
                EditDescricao.Trim(),
                valor,
                EditData,
                EditCategoriaSelecionada?.Id,
                EditReceitaRecebida,
                atualizarFuturas);
        }
        else if (_currentEditMode == EditMode.Despesa && _editingDespesaId.HasValue)
        {
            bool atualizarFuturas = false;
            var despesa = await _financeService.GetDespesaAsync(_editingDespesaId.Value);
            if (despesa != null && despesa.GrupoId.HasValue)
            {
                atualizarFuturas = await _dialogService.ShowConfirmationAsync(
                    "Atualizar parcelas futuras?",
                    "Deseja aplicar essa alteração apenas a esta despesa ou também a todas as parcelas futuras deste grupo?",
                    "Também às futuras",
                    "Apenas a esta");
            }

            await _financeService.UpdateDespesaAsync(
                _editingDespesaId.Value,
                EditDescricao.Trim(),
                valor,
                EditData,
                EditCategoriaSelecionada?.Id,
                EditVencimento,
                atualizarFuturas,
                EditPaga);
        }
        else
        {
            await _dialogService.ShowAlertAsync("Edição", "Não foi possível identificar o item que está sendo editado.", "OK");
            return;
        }

        FecharEdicaoModal();
        await CarregarDadosAsync();
    }

    [RelayCommand]
    public void FecharEdicaoModal()
    {
        _currentEditMode = EditMode.None;
        _editingReceitaId = null;
        _editingDespesaId = null;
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
        IsEditPagaVisible = false;
        IsEditReceitaRecebidaVisible = false;
    }

    public CategoriasModalViewModel GetOrCreateCategoriasModalViewModel()
    {
        if (_categoriasModalViewModel is null)
        {
            _categoriasModalViewModel = new CategoriasModalViewModel(_financeService, _dialogService);
            _categoriasModalViewModel.CategoriasAlteradas += async () => await CarregarDadosAsync();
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

    private void AtualizarOpcoesCategorias(List<Categoria> categoriasAtivas, long versaoAtual)
    {
        var receitaSelecionadaId = ReceitaCategoriaSelecionada?.Id;
        var despesaSelecionadaId = DespesaCategoriaSelecionada?.Id;

        var opcoesReceita = new List<CategoriaOption> { CategoriaOption.SemCategoria };
        var opcoesDespesa = new List<CategoriaOption> { CategoriaOption.SemCategoria };

        foreach (var cat in categoriasAtivas)
        {
            if (string.Equals(cat.Tipo, "Receita", StringComparison.OrdinalIgnoreCase))
            {
                opcoesReceita.Add(new CategoriaOption(cat.Id, cat.Nome));
            }
            else if (string.Equals(cat.Tipo, "Despesa", StringComparison.OrdinalIgnoreCase))
            {
                opcoesDespesa.Add(new CategoriaOption(cat.Id, cat.Nome));
            }
        }

        CategoriasReceita = new ObservableCollection<CategoriaOption>(opcoesReceita);
        CategoriasDespesa = new ObservableCollection<CategoriaOption>(opcoesDespesa);

        ReceitaCategoriaSelecionada = opcoesReceita.FirstOrDefault(c => c.Id == receitaSelecionadaId)
            ?? opcoesReceita[0];
        DespesaCategoriaSelecionada = opcoesDespesa.FirstOrDefault(c => c.Id == despesaSelecionadaId)
            ?? opcoesDespesa[0];

        _versaoCategoriasCarregadas = versaoAtual;
    }

    private void OpenEditModal(EditMode mode, string descricao, decimal valor, DateTime data, bool recorrente, bool paga, DateTime? vencimento, bool recebida = true, Guid? categoriaId = null)
    {
        _currentEditMode = mode;
        IsEditModalVisible = true;

        if (mode == EditMode.Receita)
        {
            EditModalTitle = "Editar receita";
            IsEditRecorrenteVisible = false;
            IsEditVencimentoVisible = false;
            IsEditPagaVisible = false;
            IsEditReceitaRecebidaVisible = true;
            EditReceitaRecebida = recebida;
            EditCategoriasDisponiveis = new ObservableCollection<CategoriaOption>(CategoriasReceita);
        }
        else
        {
            EditModalTitle = "Editar despesa";
            IsEditRecorrenteVisible = true;
            IsEditVencimentoVisible = true;
            IsEditPagaVisible = true;
            IsEditReceitaRecebidaVisible = false;
            EditReceitaRecebida = true;
            EditCategoriasDisponiveis = new ObservableCollection<CategoriaOption>(CategoriasDespesa);
        }

        EditCategoriaSelecionada = EditCategoriasDisponiveis.FirstOrDefault(c => c.Id == categoriaId)
            ?? EditCategoriasDisponiveis.FirstOrDefault()
            ?? CategoriaOption.SemCategoria;

        EditDescricao = descricao;
        EditValor = valor.ToString("N2", PtBr);
        EditData = data;
        EditRecorrente = recorrente;
        EditPaga = paga;
        EditVencimento = vencimento ?? data;
    }

    private void LimparFormularioReceita()
    {
        ReceitaDescricao = string.Empty;
        ReceitaValor = string.Empty;
        ReceitaData = DateTime.Today;
        ReceitaCategoriaSelecionada = CategoriasReceita.FirstOrDefault() ?? CategoriaOption.SemCategoria;
        ReceitaRecebida = true;
        ReceitaRecorrente = false;
        ReceitaRepetirMeses = 2;
    }

    private void LimparFormularioDespesa()
    {
        DespesaDescricao = string.Empty;
        DespesaValor = string.Empty;
        DespesaData = DateTime.Today;
        DespesaVencimento = DateTime.Today;
        DespesaCategoriaSelecionada = CategoriasDespesa.FirstOrDefault() ?? CategoriaOption.SemCategoria;
        DespesaRecorrente = false;
        DespesaPaga = false;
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

    private async Task SincronizarInicialAutomaticoAsync()
    {
        try
        {
            await Task.Delay(1000);
            if (_syncService.IsGoogleDriveConnected)
            {
                var result = await _syncService.SyncAsync();
                if (result.Success)
                {
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        LastSyncText = _syncService.GetLastSyncText();
                        LastSyncModeText = _syncService.GetLastSyncModeText();
                        SyncStatusText = "Tudo sincronizado";
                        await CarregarDadosAsync();
                    });
                }
            }
        }
        catch
        {
            // Silencioso na inicialização caso esteja offline
        }
    }

    private static string FormatarNotasAtualizacao(string? rawNotes)
    {
        if (string.IsNullOrWhiteSpace(rawNotes))
        {
            return "• Melhorias de desempenho e correções gerais.";
        }

        var lines = rawNotes
            .Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => !string.IsNullOrWhiteSpace(l)
                     && !l.StartsWith("## What's Changed", StringComparison.OrdinalIgnoreCase)
                     && !l.StartsWith("**Full Changelog**", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (lines.Count == 0)
        {
            return "• Melhorias de desempenho e correções gerais.";
        }

        for (int i = 0; i < lines.Count; i++)
        {
            var line = lines[i];
            if (line.StartsWith("* ") || line.StartsWith("- "))
            {
                line = "• " + line[2..];
            }
            else if (!line.StartsWith("• "))
            {
                line = "• " + line;
            }

            var inUrlIdx = line.IndexOf(" in https://", StringComparison.OrdinalIgnoreCase);
            if (inUrlIdx > 0)
            {
                line = line[..inUrlIdx];
            }

            lines[i] = line;
        }

        return string.Join("\n", lines);
    }

    private async Task VerificarAtualizacaoInicialAsync()
    {
        try
        {
            await Task.Delay(2500);
            var update = await _updateService.CheckForUpdatesAsync();

            if (update != null && update.IsNewer && !string.IsNullOrWhiteSpace(update.DownloadUrl))
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    var confirm = await _dialogService.ShowConfirmationAsync(
                        $"Nova Versão ({update.TagName})",
                        $"Uma nova versão do ManyControl ({update.TagName}) está disponível para download!\n\nDeseja atualizar agora?",
                        "Atualizar Agora",
                        "Depois");

                    if (confirm)
                    {
                        await BaixarEInstalarAtualizacaoAsync(update);
                    }
                });
            }
        }
        catch
        {
            // Silencioso na inicialização para evitar interrupções offline
        }
    }

    private async Task BaixarEInstalarAtualizacaoAsync(UpdateInfo update)
    {
        IsDownloadingUpdate = true;
        UpdateProgress = 0;
        UpdateProgressText = "Iniciando download da atualização...";

        var progress = new Progress<double>(p =>
        {
            UpdateProgress = p;
            UpdateProgressText = $"Baixando atualização... {p * 100:F0}%";
        });

        try
        {
            var downloadedFile = await _updateService.DownloadUpdateAsync(update, progress);
            if (!string.IsNullOrWhiteSpace(downloadedFile) && File.Exists(downloadedFile))
            {
                UpdateProgressText = "Download concluído! Abrindo instalador...";
                await Task.Delay(500);
                _updateService.InstallUpdate(downloadedFile);
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowAlertAsync("Falha na Atualização", $"Não foi possível atualizar automaticamente: {ex.Message}", "OK");
        }
        finally
        {
            IsDownloadingUpdate = false;
            UpdateProgressText = string.Empty;
        }
    }

    private enum EditMode
    {
        None,
        Receita,
        Despesa
    }
}
