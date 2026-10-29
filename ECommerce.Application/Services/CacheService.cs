using ECommerce.Application.Contract;
using ECommerce.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class CacheService : IcacheService
    {
        private readonly ICacheRepository _cacheRepository;
        public CacheService(ICacheRepository cacheRepository)
        {
           this._cacheRepository = cacheRepository; // Dependency injection of the cache repository
        }
        public async Task<string?> GetDataAsync(string cachekey, CancellationToken ct = default)
        {
            return await _cacheRepository.GetAsync(cachekey, ct);
        }

        public async Task SetDataAsync(string cachekey, object cachevalue, TimeSpan? timetolive = null, CancellationToken ct = default)
        {
            var jsonValue = JsonSerializer.Serialize(cachevalue, new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            });
            await _cacheRepository.SetAsync(cachekey, jsonValue, timetolive, ct);
        }
    }
}
