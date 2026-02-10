using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Shop_App.Services;
using Shop_App.Models;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Shop_App.ViewModels
{
    public partial class UserDashboardViewModel : ObservableObject
    {
        private readonly DBService _dbService;
   
        public ObservableCollection<Product> Products { get; } = new();
        private List<Product> _allProducts = new();
        public UserDashboardViewModel(DBService dbService)
        {
            _dbService = dbService;
        }

        [RelayCommand]
        public async Task LoadProducts()
        {
            Products.Clear();
            _allProducts.Clear();
            var products = await _dbService.GetProductsAsync();
            foreach (var p in products)
            {
                Products.Add(p);
                _allProducts.Add(p);
            }
        }

        [RelayCommand]
        public void SearchProducts(string searchText)
        {
            if(string.IsNullOrWhiteSpace(searchText))
            {
                Products.Clear();
                foreach(var p in _allProducts)Products.Add(p);  
            }
            else
            {
                var filteredProducts = _allProducts
                    .Where(p => p.Name.ToLower().Contains(searchText.ToLower())).ToList();
                Products.Clear();
                foreach (var p in filteredProducts) Products.Add(p);

                Trace.WriteLine($"Search for '{searchText}' found {filteredProducts.Count} products.");
            }
        }

        [RelayCommand]
        public async Task BuyProduct(Product product)
        {
            if (product == null) return;

            System.Diagnostics.Debug.WriteLine($"Produs: {product.Name}, Stoc curent: {product.Stock}");

            if (product.Stock > 0)
            {
                product.Stock--;

                await _dbService.SaveProductAsync(product);

                await LoadProducts();

                await Shell.Current.DisplayAlert("Success", $"You bought '{product.Name}'! Remaining stock: {product.Stock}", "OK");
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", $"Out of stock! (Current stock: {product.Stock})", "OK");
            }
        }
    }
}
