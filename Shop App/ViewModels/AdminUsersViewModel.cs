using Shop_App.Views;
using Shop_App.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shop_App.Services;
using System.Diagnostics;
namespace Shop_App.ViewModels
{
    public partial class AdminUsersViewModel : ObservableObject
    {
        private readonly DBService _dbService;

        public ObservableCollection<User> Users { get; } = new();
        private List<User> _allUsers = new();
        public AdminUsersViewModel(DBService database)
        {
            _dbService = database;
        }
        [RelayCommand]
        public async Task LoadUsers()
        {
            Users.Clear();
            _allUsers.Clear();
            var users = await _dbService.GetUsersAsync();
            foreach (var user in users)
            {
                Users.Add(user);
                _allUsers.Add(user);
            }
        }
        [RelayCommand]
        public void SearchUsers(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                Users.Clear();
                foreach (var u in _allUsers) Users.Add(u);
            }
            else
            {
                var filteredUsers = _allUsers
                    .Where(u => u.UserName.ToLower().Contains(searchText.ToLower())
                             || (u.FullName != null  && u.FullName.ToLower().Contains(searchText.ToLower()))).ToList();
                Users.Clear();
                foreach (var u in filteredUsers) Users.Add(u);

                Trace.WriteLine($"Admin search for users: {searchText}");
            }
        }

        [RelayCommand]
        public async Task DeleteUser(User user)
        {
            if (user == null) return;
            bool answer = await Shell.Current.DisplayAlert("Confirm Delete"
                    , $"Are you sure you want to delete user '{user.UserName}'?", "Yes", "No");

            if (answer)
            {
                await _dbService.DeleteUserAsync(user);
                Users.Remove(user);

                var userInList= _allUsers.FirstOrDefault(u => u.Id == user.Id);
                if (userInList != null)
                {
                    _allUsers.Remove(userInList);
                }
            }
        }

        [RelayCommand]
        public async Task GoToAddUser()
        {
            await Shell.Current.GoToAsync(nameof(UserAddPage));
        }
    }
}
