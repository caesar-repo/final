using final.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace final.Services
{
    public interface IOrderService // to map orders on to the database ...which lives on the api
    {
        Task<bool> CreateOrder(Order order);
    }
}
