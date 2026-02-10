using Shop_App.ViewModels;

namespace Shop_App.Views;

public partial class ProductAddPage : ContentPage
{
    public ProductAddPage(ProductAddViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}