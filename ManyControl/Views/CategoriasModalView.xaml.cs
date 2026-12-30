using ManyControl.ViewModels;

namespace ManyControl.Views;

public partial class CategoriasModalView : ContentView
{
    public CategoriasModalViewModel ViewModel { get; }

    public CategoriasModalView(CategoriasModalViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = ViewModel = viewModel;
    }
}
