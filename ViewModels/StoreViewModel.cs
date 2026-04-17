using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using final.Models;
using final.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace final.ViewModels
{
    public partial class StoreViewModel : ObservableObject
    {
        internal IClothingService _clothingService; // make public?? // or back to internal??

        internal ICartService _cartService;
        
        [ObservableProperty]
        string text;

        public int CartCount => _cartService.GetCartItems().Count;


        public ObservableCollection<ClothingItem> Items { get; } = new ObservableCollection<ClothingItem>(); // collection of zaaa


        public StoreViewModel(IClothingService clothingService, ICartService cartService) // registered both so badge updates properly.. mapping relationships
        {
            _clothingService = clothingService;
            _cartService = cartService;
            LoadItems();
        }


        public async void LoadItems() // Loads on page load!!
        {
            var items = await _clothingService.GetClothingItems();
            foreach (var item in items)
            {
                if (item.ImageURL.StartsWith("/")) // the image loading for the API controller
                {
                    item.ImageURL = $"http://localhost:5049{item.ImageURL}";
                }

                Items.Add(item);
            }
        }
        
        
        [RelayCommand]
        async Task AddToCart(ClothingItem item)
        {
            var cartitem = new CartItem
            {
                ClothingItemId = item.ID,
                Quantity = 1
            };

            _cartService.AddCartItem(cartitem);
            OnPropertyChanged(nameof(CartCount));


            // perhaps just establish a two way relationship between the clothign items and cart...?? if we are adding to databse then 
            //upon navigation we have to have an updated state of the databse....???
        }

        [RelayCommand]
        async Task GoToCart() // Make it so the app IsBusy before navigating to go cart becasue twe have to track our cart items properly???
        {
            if (CartCount == 0)
            {
                await Shell.Current.DisplayAlertAsync("Cannot complete checkout!", "Please select one item", "OK");
            }
            else
            {
                await Shell.Current.GoToAsync(nameof(CartPage));
            }
        }

        public void Refresh()
        {
            OnPropertyChanged(nameof(CartCount));
        }

        [RelayCommand]
        public async Task Search() // Search bar mapping
        {

            var items = await _clothingService.GetClothingItems();

            if (!string.IsNullOrWhiteSpace(Text)) // LINQ to perform search
            {
                items = items.Where(i => i.Name.Contains(Text, StringComparison.OrdinalIgnoreCase)
                                    || i.Description.Contains(Text, StringComparison.OrdinalIgnoreCase)).ToList();// try no lambda???

            }



            Items.Clear();

            foreach (var item in items)
            {
                if (item.ImageURL.StartsWith("/")) //image loading for the API controller
                {
                    item.ImageURL = $"http://localhost:5049{item.ImageURL}";
                }

                Items.Add(item);
            }



        }
    }
}
