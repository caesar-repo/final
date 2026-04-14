using final.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace final.Services
{
    public interface IClothingService
    {
        List<ClothingItem> GetClothingItems(); //full list of clothing items (for display)
        ClothingItem GetClothingByID(int id); // Each individual garment...Searching F(x)

    }
}
