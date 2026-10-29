using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Contract
{
    public interface IcacheService
    {
        Task<string?> GetDataAsync(string cachekey, CancellationToken ct = default);
        Task SetDataAsync(string cachekey, object cachevalue, TimeSpan? timetolive = default, CancellationToken ct = default);
    }
}
