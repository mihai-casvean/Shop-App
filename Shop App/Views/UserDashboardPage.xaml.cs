using Shop_App.ViewModels;
using Shop_App.Models;

namespace Shop_App.Views;

public partial class UserDashboardPage : ContentPage
{
    private readonly UserDashboardViewModel _viewModel;

    public UserDashboardPage(UserDashboardViewModel vm)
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
    
    private async void Button_Buy_Clicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var product = button.BindingContext as Product;

        if (product != null)
        {
            await _viewModel.BuyProduct(product);
        }
    }
    private void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
    {
        _viewModel.SearchProducts(e.NewTextValue);
    }


}