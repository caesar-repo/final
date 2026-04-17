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

        public StoreContext(DbContextOptions<StoreContext> options): base(options)
        {
            //Database.EnsureDeleted();
            Database.EnsureCreated();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CartItem>();
       
        }

        
        


    }
}
