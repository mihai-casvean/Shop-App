using Shop_App.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_App.Views
{
    public partial class AdminUsersPage : ContentPage
    {
        private readonly AdminUsersViewModel _viewModel;
        public AdminUsersPage(AdminUsersViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadUsersCommand.ExecuteAsync(null);
        }

        private void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
        {
            _viewModel.SearchUsers(e.NewTextValue);
        }
    }
}
