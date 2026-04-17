using System;
using System.Collections.Generic;
using System.Text;

namespace final.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int ClothingItemId { get; set; }

        public int Quantity { get; set; }
    }

}
