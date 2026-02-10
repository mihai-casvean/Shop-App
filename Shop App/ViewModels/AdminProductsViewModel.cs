using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shop_App.Models;
using Shop_App.Services;
using Shop_App.Views;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Shop_App.ViewModels
{
    public partial class AdminProductsViewModel : ObservableObject
    {
        private readonly DBService _dbService;

        public ObservableCollection<Product> Products { get; } = new();

        public List<Product> _allProducts = new();
        public AdminProductsViewModel(DBService dbService)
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
            if (string.IsNullOrWhiteSpace(searchText))
            {
                Products.Clear();
                foreach (var p in _allProducts) Products.Add(p);
            }
            else
            {
                var filteredProducts = _allProducts.Where(p => p.Name.ToLower().Contains(searchText.ToLower())).ToList();
                Products.Clear();
                foreach (var p in filteredProducts) Products.Add(p);

                Trace.WriteLine($"Search for '{searchText}' found {filteredProducts.Count} products.");
            }
        }

        [RelayCommand]
        public async Task DeleteProduct(Product product)
        {
            if (product == null) return;

            bool answer = await Shell.Current.DisplayAlert("Confirm Delete",
                $"Delete '{product.Name}'?", "Yes", "No");

            if (answer)
            {
                await _dbService.DeleteProductAsync(product);
                Products.Remove(product);
            }
        }

        [RelayCommand]
        public async Task GoToAddProduct()
        {
            await Shell.Current.GoToAsync(nameof(ProductAddPage));
        }
    }
}