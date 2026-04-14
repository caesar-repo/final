using final.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;


namespace final.Data
{
    public class StoreContext: DbContext
    {
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<ClothingItem> ClothingItems { get; set; }

        public StoreContext(DbContextOptions<StoreContext> options): base(options)
        {
            //Database.EnsureDeleted();
            Database.EnsureCreated();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CartItem>();
            modelBuilder.Entity<ClothingItem>().HasData(GetClothingItems());
        }

        
        private ClothingItem[] GetClothingItems() => new ClothingItem[]
            {
                new ClothingItem
                {
                    ID=1,
                    Category= Category.Accessories,
                    Description= "Beanie",
                    Name = "Carhartt beanie",
                    Price = 15.99m,
                    Size= Models.Size.OneSize,
                    ImageURL = "beanie.jpg", 
                   
                }, 
                new ClothingItem
                {
                    ID=2,
                    Category= Category.Bottoms,
                    Description= "jeans",
                    Name = "Blue jeans",
                    Price = 100.99m,
                    Size= Models.Size.OneSize,
                    ImageURL = "jeans.jpg",
                },
                new ClothingItem
                {
                    ID=3,
                    Category= Category.Tops,
                    Description= "Top",
                    Name = "Carhartt Top",
                    Price = 79.99m,
                    Size= Models.Size.OneSize,
                    ImageURL = "flintshirt.jpg",
                }
                

            };


    }
}
