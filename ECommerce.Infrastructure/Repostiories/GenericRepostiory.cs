using ECommerce.Domain.Common;
using ECommerce.Domain.Contracts;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.Specification;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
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
        //Entry point
        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> Spec, CancellationToken ct = default)
        {
            var query = SpecificationEvalutor.CreatQuery(dbContext.Set<TEntity>(), Spec);

            return await query.ToListAsync(ct);  //dbcontext.products.include(p=>p.productBrand);
        }

        public async Task<TEntity> GetByIdAsync(ISpecification<TEntity, TKey> Spec, CancellationToken ct = default)
        {
            var query = SpecificationEvalutor.CreatQuery(dbContext.Set<TEntity>(), Spec);
            return await query.FirstOrDefaultAsync(); ////
        }

        public async Task<int> CountAsync(ISpecification<TEntity, TKey> Spec, CancellationToken ct = default)
        {
            return await SpecificationEvalutor.CreatQuery(dbContext.Set<TEntity>(), Spec).CountAsync(ct);
        }
    }
}
