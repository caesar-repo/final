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
    public partial class CartViewModel : ObservableObject
    {
        internal ICartService _cartService;
        internal IClothingService _clothingService;

        public ObservableCollection<CartItem> Items { get; } = new ObservableCollection<CartItem>();

        public decimal Total => Items.Sum(i => i.Item.Price * i.Quantity);

        public int CartCount => _cartService.GetCartItems().Count;


        [ObservableProperty] string name;
        [ObservableProperty] string email;
        [ObservableProperty] string address;

        public CartViewModel(ICartService cartService)
        {
            _cartService = cartService;
            LoadCart();
        }

        public async void LoadCart()
        {
            var cart = _cartService.GetCartItems();
            Items.Clear();
            foreach (var item in cart)
            {
                Items.Add(item);
                
            }
            OnPropertyChanged(nameof(Total));
        }


        [RelayCommand]
        public async void AddCartItem(CartItem cartItem)
        {
            _cartService.AddCartItem(cartItem); 
            Items.Add(cartItem);
            OnPropertyChanged(nameof(Total));    
        }
        

        [RelayCommand]
        public async void UpdateCart(CartItem cartItem)
        {
            _cartService.UpdateCart(cartItem); // service is called to update cart
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(CartCount));

        }

        [RelayCommand]
        public async void ClearCartItem(CartItem cartItem)
        {
            _cartService.ClearCartItem(cartItem);
            Items.Remove(cartItem);
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(CartCount));

        }


       

        [RelayCommand]
        async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        async Task Checkout()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Address))
            {
                await Shell.Current.DisplayAlertAsync("Missing info", "Please fill in all fields", "OK");
                return;
            }

            await Shell.Current.DisplayAlertAsync("Order placed!", $"Thanks {Name}, your order is on the way.", "OK");


            //After order has been placed.

            var allItems = Items.ToList();

            foreach (var item in allItems)
            {
                _cartService.ClearCartItem(item);
            }
            
            Items.Clear();
            Name = string.Empty;
            Email = string.Empty;
            Address = string.Empty;
            OnPropertyChanged(nameof(Total));


        }
        

    }
}
