using final.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace final.Services
{
    public interface IClothingService
    {
        Task<List<ClothingItem>> GetClothingItems(); //full list of clothing items (for display)


    }
}
