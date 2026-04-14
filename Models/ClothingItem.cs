using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace final.Models
{
    public enum Size
    {
        Small,  // 0
        Medium, // 1
        Large,  // 2
        ExtraLarge, // 3,
        OneSize //4
    }
    public enum Category
    {
        Tops,  // 0
        Bottoms, // 1
        Footwear, //2
        Accessories // 3
    }
    
    public class ClothingItem
    {
        [Key]
        public int ID { get; set; }

        public string Name { get; set; }

        public Size Size { get; set; }

        public Category Category { get; set; }

        public string Description { get; set; }
        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public string ImageURL { get; set; }

      


    }
}
