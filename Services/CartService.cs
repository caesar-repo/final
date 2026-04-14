using final.Data;
using final.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace final.Services
{
    public class CartService : ICartService // interface 
    {
        private StoreContext _storeContext; // storecontext as  a reference for casrt service

        public CartService(StoreContext storeContext) 
        {
            _storeContext = storeContext; // initialization
        }

        public void AddCartItem(CartItem cartItem)
        {
            _storeContext.CartItems.Add(cartItem); // add cart item to listt
            _storeContext.SaveChanges(); // updates DB
        }

        public List<CartItem>GetCartItems()
        {
           
            return _storeContext.CartItems.Include(x=> x.Item).ToList(); // return list
        }

        public CartItem GetCartItemByID(int id)
        {
            return _storeContext.CartItems.Find(id); // return item
        }

        public void UpdateCart(CartItem cartItem)

        {
            _storeContext.CartItems.Update(cartItem); // update cart
            _storeContext.SaveChanges(); // save changes
        }

        public void ClearCartItem(CartItem cartItem)
        {
            _storeContext.CartItems.Remove(cartItem); // clear cart
            _storeContext.SaveChanges(); //save changes
        }

    }
}
