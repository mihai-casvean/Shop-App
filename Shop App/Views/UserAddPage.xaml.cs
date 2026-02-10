using Shop_App.ViewModels;

namespace Shop_App.Views;

public partial class UserAddPage : ContentPage
{
    public UserAddPage(UserAddViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm; 
    }
}