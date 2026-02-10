using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shop_App.Models;
using Shop_App.Services;

namespace Shop_App.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly DBService _dbService;

        [ObservableProperty]
        string username = string.Empty;

        [ObservableProperty]
        string password = string.Empty;

        [ObservableProperty]
        string fullName = string.Empty;

        public RegisterViewModel(DBService dbService)
        {
            _dbService = dbService;
        }

        [RelayCommand]
        async Task Register()
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                await Shell.Current.DisplayAlert("Error", "Please fill all fields.", "OK");
                return;
            }

            var newUser = new User
            {
                UserName = username,
                FullName = fullName,
                Role = userRole.User 
            };

            await _dbService.SaveUserAsync(newUser, password);

            await Shell.Current.DisplayAlert("Success", "Account created.", "OK");

            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}