using System.ComponentModel;
using ManyControl.ViewModels;

namespace ManyControl.Views;

public partial class ExtratoPage : ContentPage
{
    private readonly ExtratoViewModel _viewModel;

    public ExtratoViewModel ViewModel => _viewModel;

    public ExtratoPage(ExtratoViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        ConfigurarEntradaPesquisaSemBorda();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ExtratoViewModel.IsCategoriasModalVisible) &&
            _viewModel.IsCategoriasModalVisible &&
            CategoriasModalHost.Content is null)
        {
            CategoriasModalHost.Content = new CategoriasModalView(_viewModel.GetOrCreateCategoriasModalViewModel());
        }
    }

    private void ConfigurarEntradaPesquisaSemBorda()
    {
        SearchEntry.HandlerChanged += (_, _) =>
        {
#if WINDOWS
            if (SearchEntry.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.TextBox textBox)
            {
                var zero = new Microsoft.UI.Xaml.Thickness(0);
                var transparent = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
                textBox.BorderThickness = zero;
                textBox.Background = transparent;
                textBox.Resources["TextControlBorderThemeThickness"] = zero;
                textBox.Resources["TextControlBorderThemeThicknessPointerOver"] = zero;
                textBox.Resources["TextControlBorderThemeThicknessFocused"] = zero;
                textBox.Resources["TextControlBackground"] = transparent;
                textBox.Resources["TextControlBackgroundPointerOver"] = transparent;
                textBox.Resources["TextControlBackgroundFocused"] = transparent;
            }
#elif ANDROID
            if (SearchEntry.Handler?.PlatformView is Android.Widget.EditText editText)
            {
                editText.Background = null;
                editText.SetPadding(0, 0, 0, 0);
            }
#endif
        };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.SincronizarTema();
        Dispatcher.Dispatch(async () =>
        {
            await Task.Yield();
            await _viewModel.CarregarMesCommand.ExecuteAsync(null);
        });
    }
}
