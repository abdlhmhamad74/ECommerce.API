using ECommerce.Domain.Common;
using ECommerce.Domain.Contracts;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repostiories
{
    public class GenericRepostiory<TEntity, TKey> (StoreDbContext dbContext): IGenericRepostiory<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
       public void Add(TEntity entity)
            => dbContext.Set<TEntity>().Add(entity);

         public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct=default)
            => await dbContext.Set<TEntity>().ToListAsync(ct);

        public async Task<TEntity> GetByIdAsync(TKey id, CancellationToken ct)
            => await dbContext.Set<TEntity>().FindAsync(new object[] { id }, ct);

         public void Delete(TEntity entity)
            => dbContext.Set<TEntity>().Remove(entity);


        public void Update(TEntity entity)
            => dbContext.Set<TEntity>().Update(entity);



    }
}
