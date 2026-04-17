using System;
using System.Collections.Generic;
using System.Text;

namespace final.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string orderName { get; set; }
        public string orderEmail { get; set; }
        public string orderAddress { get; set; }

        public decimal Total { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<OrderItem> Items { get; set; }
    }
}
