using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shop_App.Models;
using Shop_App.Services;

namespace Shop_App.ViewModels
{
    public partial class UserAddViewModel : ObservableObject
    {
        private readonly DBService _dbService;


        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _fullName = string.Empty;

        [ObservableProperty]
        private string _selectedRole = "User"; 

        public List<string> Roles { get; } = new() { "User", "Admin" };

        public UserAddViewModel(DBService dbService)
        {
            _dbService = dbService;
        }

        [RelayCommand]
        private async Task Save()
        {
            if (string.IsNullOrWhiteSpace(_username) || string.IsNullOrWhiteSpace(_password))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter a Username and Password.", "OK");
                return;
            }

            userRole roleToSave = userRole.User;
            if (_selectedRole == "Admin")
            {
                roleToSave = userRole.Admin;
            }

            var newUser = new User
            {
                UserName = _username,
                FullName = _fullName,
                Role = roleToSave
            };

            await _dbService.SaveUserAsync(newUser, _password);

            await Shell.Current.DisplayAlert("Success", "User added successfully!", "OK");
            await Shell.Current.GoToAsync("..");
        }
    }
}