using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace final.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }
        public int ClothingItemId { get; set; }
        public int Quantity { get; set; }

        [NotMapped]
        public ClothingItem? Item { get; set; }

    }
}
