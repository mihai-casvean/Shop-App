using Shop_App.ViewModels;

namespace Shop_App.Views;

public partial class AdminProductsPage : ContentPage
{
    private readonly AdminProductsViewModel _viewModel;

    public AdminProductsPage(AdminProductsViewModel vm)
    {
        InitializeComponent();
        _viewModel = vm;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadProductsCommand.ExecuteAsync(null);
    }
    private void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
    {
        _viewModel.SearchProducts(e.NewTextValue);
    }
}