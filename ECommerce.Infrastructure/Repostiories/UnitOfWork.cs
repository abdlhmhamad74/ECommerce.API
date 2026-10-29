using ECommerce.Domain.Common;
using ECommerce.Domain.Contracts;
using ECommerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repostiories
{
    public class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> repostiories = []; 
        public IGenericRepostiory<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var typeName = typeof(TEntity).Name;
            if (repostiories.TryGetValue(typeName, out object? Value))
                return (IGenericRepostiory<TEntity, TKey>)Value;
            else 
            {
                var NewPepo= new GenericRepostiory<TEntity, TKey>(dbContext);
                repostiories[typeName] = NewPepo;
                return NewPepo;
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct)
        => await dbContext.SaveChangesAsync(ct);
    }
}
