using ManyControl.ViewModels;

namespace ManyControl;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainViewModel ViewModel => _viewModel;

    public MainPage(MainViewModel viewModel)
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
            await _viewModel.CarregarDadosCommand.ExecuteAsync(null);
        });
    }
}
