using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shop_App.Models;
using Shop_App.Services;
using Shop_App.Views;

namespace Shop_App.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly DBService _databaseService;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    public LoginViewModel(DBService databaseService)
    {
        _databaseService = databaseService;
    }

    [RelayCommand]
    async Task Login()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlert("Error", "Insert Data.", "OK");
            return;
        }

        var user = await _databaseService.LoginAsync(Username, Password);

        if (user != null)
        {
            Username = string.Empty;
            Password = string.Empty;

            if (user.Role == userRole.Admin)
                await Shell.Current.GoToAsync("//AdminDashboard");
            else
                await Shell.Current.GoToAsync("//UserDashboard");
        }
        else
        {
            await Shell.Current.DisplayAlert("Error", "Invalid Data.", "Try again");
        }
    }
    [RelayCommand]
    async Task GoToRegister()
    {
        await Shell.Current.GoToAsync(nameof(Views.RegisterPage));
    }
}