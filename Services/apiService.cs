using final.Models;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace final.Services
{
    public class apiService : IClothingService // reference for the first page of maui client
    {
        HttpClient _httpClient;

        List<ClothingItem> storeitems = new List<ClothingItem>();
        public apiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            httpClient.BaseAddress = new Uri("http://localhost:5049/api/ClothingItems");
        }

        public async Task<List<ClothingItem>>GetClothingItems()
        {
            var address = _httpClient.BaseAddress;

            storeitems = await _httpClient.GetFromJsonAsync<List<ClothingItem>>(address);
            return storeitems;
        }

    }
}
