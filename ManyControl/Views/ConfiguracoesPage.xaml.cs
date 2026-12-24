using ManyControl.ViewModels;

namespace ManyControl.Views;

public partial class ConfiguracoesPage : ContentPage
{
    private readonly ConfiguracoesViewModel _viewModel;

    public ConfiguracoesPage(ConfiguracoesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.SincronizarTema();
        Dispatcher.Dispatch(async () =>
        {
            await Task.Yield();
            await _viewModel.AtualizarStatusCommand.ExecuteAsync(null);
        });
    }
}
