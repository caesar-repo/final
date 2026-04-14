using final.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace final.Services
{
    public  interface ICartService // Interface to perfrom CRUD on my CART items
    {
        void AddCartItem(CartItem item);// Individual cart item

        List<CartItem> GetCartItems(); // Get Full list of items in Cart

        CartItem GetCartItemByID(int id); // Get individual cart item

        void UpdateCart(CartItem item);// update individual cart item

        void ClearCartItem(CartItem item); // Clear individual cart items...
    }
}
