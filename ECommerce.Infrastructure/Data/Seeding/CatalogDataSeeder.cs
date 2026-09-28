using ECommerce.Domain.Common;
using ECommerce.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Data.Seeding
{
    public class CatalogDataSeeder : IDataSeeder
    {
        public Task SeedDataAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
        private Task SeedIfEmptyAsync<T,TKey>(String rootpath , string filename , CancellationToken) where T : BaseEntity<TKey>
        {


        }
    }
}
