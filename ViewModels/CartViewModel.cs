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
        internal IOrderService _orderService;


        public ObservableCollection<CartItem> Items { get; } = new ObservableCollection<CartItem>();

        public decimal Total => Items.Sum(i => i.Item.Price * i.Quantity);

        public int CartCount => _cartService.GetCartItems().Count;


        [ObservableProperty] string name; // obserbvable properties mapped to my xaml
        [ObservableProperty] string email;
        [ObservableProperty] string address;

        public CartViewModel(ICartService cartService, IClothingService clothingService, IOrderService orderService) // services registered 
        {
            _cartService = cartService;
            _clothingService = clothingService;
            _orderService = orderService;
            LoadCart();
        }

        public async void LoadCart()//shows items
        {
            var cartItems = _cartService.GetCartItems();

            var clothingitems = await _clothingService.GetClothingItems();

            Items.Clear();


            foreach (var item in cartItems)
            {
                var clothingItem = clothingitems
                    .FirstOrDefault(x => x.ID == item.ClothingItemId);

                if (clothingItem != null)
                {
                    // image loading for the cart(itmes not hardcoded);
                    if (!string.IsNullOrEmpty(clothingItem.ImageURL) &&
                        clothingItem.ImageURL.StartsWith("/"))
                    {
                        clothingItem.ImageURL = $"http://localhost:5049{clothingItem.ImageURL}";
                    }

                    item.Item = clothingItem;
                }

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


            var cartItems = _cartService.GetCartItems();
            
            // 1) Validation check for empty entry fields...
            
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Address))
            {
                await Shell.Current.DisplayAlertAsync("Missing info", "Please fill in all fields", "OK");
                return;
            }


            // 2) If validation passes; instantiation of order via mapping Cart items-> ORder item

            var order = new Order
            {
                orderName = Name,
                orderEmail = Email,
                orderAddress = Address,
                Total = Total,
                Items = Items.Select(x => new OrderItem { ClothingItemId = x.ClothingItemId, Quantity = x.Quantity}).ToList()
            };

            //Gets pushed to my API
            var success = await _orderService.CreateOrder(order);
            
            
            if (success)
            {
                await Shell.Current.DisplayAlertAsync("Order placed!", $"Thanks {Name}, your order is on the way.", "OK");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Error", "Something went wrong", "OK");
                return;
            }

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
