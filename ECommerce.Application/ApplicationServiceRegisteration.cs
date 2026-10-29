using ECommerce.Application.Contract;
using ECommerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application
{
    public static class ApplicationServiceRegisteration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(c => {  }, typeof(ApplicationServiceRegisteration).Assembly);
            services.AddScoped<IProductService, ProductServices>();
            services.AddScoped<IBasketService, BasketService>();
            services.AddScoped<IcacheService, CacheService>();
            return services;
        }
    }
}