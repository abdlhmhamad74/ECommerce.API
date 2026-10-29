using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Contracts
{
    public interface ICacheRepository
    {
        Task<string?> GetAsync(string cachekey, CancellationToken ct = default);
        Task SetAsync(string cachekey, string cachevalue, TimeSpan? timetolive = default, CancellationToken ct = default);
    }
}
