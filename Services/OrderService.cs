using final.Models;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace final.Services
{
    public class OrderService: IOrderService
    {
        HttpClient _httpClient;
        
        public OrderService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            httpClient.BaseAddress = new Uri("http://localhost:5049/api/Orders");
        }

        public async Task<bool> CreateOrder(Order order)
        {
            var response = await _httpClient.PostAsJsonAsync(_httpClient.BaseAddress,order);

            return response.IsSuccessStatusCode;
 
        }






    }
}
