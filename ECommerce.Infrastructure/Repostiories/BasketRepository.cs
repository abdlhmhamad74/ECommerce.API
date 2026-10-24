using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Basket;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace ECommerce.Infrastructure.Repostiories
{
    public class BasketRepository : IBasketRepository
    {
        //redis connection => download package StackExchange.Redis
        private readonly IDatabase database;
        public BasketRepository(IConnectionMultiplexer connection) 
        {
            database = connection.GetDatabase();
        }

        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timetolive = null, CancellationToken ct = default)
        {
            // redis works with json, so we need to serialize the basket object to json
            var value = JsonSerializer.Serialize(basket);
            var result =await database.StringSetAsync(basket.Id, value, timetolive ?? TimeSpan.FromDays(7));
            return result ? basket : null;

        }

        public async Task<bool> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
           return await database.KeyDeleteAsync(basketId);
        }

        public async Task<CustomerBasket?> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await database.StringGetAsync(basketId);
            return basket.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(basket!);
        }

    }
}
