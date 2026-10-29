using ECommerce.Domain.Common;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.products;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Data.Seeding
{ 

    public class CatalogDataSeeder(StoreDbContext dbcontext) : IDataSeeder
    {

        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            { 
                var PendingMigrations = await dbcontext.Database.GetPendingMigrationsAsync(ct);
                if (PendingMigrations.Any())
                {
                    await dbcontext.Database.MigrateAsync(ct);
                }
                var seedRoot = Path.Combine(AppContext.BaseDirectory, "Data Seed");

                await SeedIfEmptyAsync<ProductBrand, int>(seedRoot, "brands.json", ct);
                await SeedIfEmptyAsync<ProductType, int>(seedRoot, "types.json", ct);
                await SeedIfEmptyAsync<Domain.Entities.products.Product, int>(seedRoot, "products.json", ct);

                int result = await dbcontext.SaveChangesAsync(ct);

                if (result > 0)
                {
                    Console.WriteLine($"Seeding completed successfully. {result} records added.");
                }
                else
                {
                    Console.WriteLine("Seeding completed. No new records were added.");
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine( ex.Message );
            }
        }
        private async Task SeedIfEmptyAsync<T, TKey>(String rootpath, string filename, CancellationToken ct) where T : BaseEntity<TKey>
        {
            if (await dbcontext.Set<T>().AnyAsync())
            {
                Console.WriteLine($"Seeding failed .. Data Exists in the table  ");
                return;

            }


            var filePath = Path.Combine(rootpath, filename);

            if (!File.Exists(filePath))
            {
                return;
            }
            using var filestream = File.OpenRead(filePath);

            var items = await System.Text.Json.JsonSerializer.DeserializeAsync<List<T>>(filestream);

            if (items?.Any() ?? false)
            {
                dbcontext.Set<T>().AddRange(items);
            }

        }      
       
    }
}
