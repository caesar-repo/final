using final.Data;
using final.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace final.Services
{
    public class ClothingService : IClothingService // inherits interface
    {
        private StoreContext _storeContext; // storecontext as a reference for clothingservice
        public ClothingService(StoreContext storeContext) // constructor chaining...
        {
            _storeContext = storeContext; // initialization of store context
        }


        public List<ClothingItem> GetClothingItems()
        {
            return _storeContext.ClothingItems.ToList(); // return a full list of clothign items
        }


        public ClothingItem GetClothingByID(int id)
        {
            return _storeContext.ClothingItems.Find(id); // pull a clothing item by individual ID
        }

    }
}

