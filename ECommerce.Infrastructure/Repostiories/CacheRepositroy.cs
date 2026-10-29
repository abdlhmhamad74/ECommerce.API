using ECommerce.Domain.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repostiories
{
    public class CacheRepositroy : ICacheRepository
    {
        private readonly IDatabase database;
        public CacheRepositroy(IConnectionMultiplexer connectionMultiplexer) 
        {
                        database = connectionMultiplexer.GetDatabase(); //127.0.0.1:6379
        }
        public async Task<string?> GetAsync(string cachekey, CancellationToken ct = default)
        {
            var value = await database.StringGetAsync(cachekey);
            return value.IsNullOrEmpty ? null : value.ToString();
        }

        public async Task SetAsync(string cachekey, string cachevalue, TimeSpan? timetolive = default, CancellationToken ct = default)
        {
            await database.StringSetAsync(cachekey, cachevalue, timetolive?? TimeSpan.FromDays(3));

        }
    }
}
