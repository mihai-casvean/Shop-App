using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shop_App.Models;
using Shop_App.Services;
using System.Xml.Linq;
using Shop_App.Models;
namespace Shop_App.ViewModels
{
    public partial class ProductAddViewModel : ObservableObject
    {
        private readonly DBService _dbService;

        [ObservableProperty]
        string name;

        [ObservableProperty]
        string price; 

        [ObservableProperty]
        string stock;

        public ProductAddViewModel(DBService dbService)
        {
            _dbService = dbService;
        }
        
        [RelayCommand]
        async Task Save()
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(price))
            {
                await Shell.Current.DisplayAlert("Error", "Please fill in all fields", "OK");
                return;
            }

            if (!decimal.TryParse(price, out decimal decimalPrice) || !int.TryParse(stock, out int intStock))
            {
                await Shell.Current.DisplayAlert("Error", "Price and Stock must be numbers", "OK");
                return;
            }

            var newProduct = new Product
            {
                Name = name,
                Price = (int)decimalPrice,
                Stock = intStock,
            };

            await _dbService.SaveProductAsync(newProduct);
            await Shell.Current.GoToAsync(".."); 
        }
    }
}