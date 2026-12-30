using System.ComponentModel;
using ManyControl.ViewModels;
using ManyControl.Views;

namespace ManyControl;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainViewModel ViewModel => _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.IsCategoriasModalVisible) &&
            _viewModel.IsCategoriasModalVisible &&
            CategoriasModalHost.Content is null)
        {
            CategoriasModalHost.Content = new CategoriasModalView(_viewModel.GetOrCreateCategoriasModalViewModel());
        }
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
