using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace final.Models
{
    public class ClothingItem
    {
        [Key]
        public int ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }
        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public string ImageURL { get; set; }

      


    }
}
