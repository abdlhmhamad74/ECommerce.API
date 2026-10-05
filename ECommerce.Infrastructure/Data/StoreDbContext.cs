using Microsoft.EntityFrameworkCore;
using ECommerce.Domain.Entities.products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Data
{
    public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
    {
        public DbSet<product> Products { get; set; } 
        public DbSet<ProductBrands> ProductBrands { get; set; } 
        public DbSet<ProductType> ProductTypes { get; set; } 
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreDbContext).Assembly);
        }

    }
    
}
