using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Contract;
using ECommerce.Application.DTOs.Baskets;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper mapper;

        public BasketService(IBasketRepository basketRepository, IMapper mapper)
        {
            this._basketRepository = basketRepository;
            this.mapper = mapper;
        }
        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan? timetolive = null, CancellationToken ct = default)
        {
           var customerBasket = mapper.Map<CustomerBasket>(basket);
           var basketResult = await _basketRepository.CreateOrUpdateBasketAsync(customerBasket, timetolive, ct);
            return basketResult == null ? Result<BasketDto>.Fail(Errors.failure("BasketCreationFailed", "Failed to create or update the basket."))
                : Result<BasketDto>.ok(basket);
        }

        public  async Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
           var result = await _basketRepository.DeleteBasketAsync(basketId, ct);
            return result ? Result<bool>.ok(true) : Result<bool>.Fail(Errors.failure("BasketDeletionFailed", "Failed to delete the basket."));
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await _basketRepository.GetBasketAsync(basketId, ct);
            return basket == null ? Result<BasketDto>.Fail(Errors.failure("BasketNotFound", "Basket not found."))
                : Result<BasketDto>.ok(mapper.Map<BasketDto>(basket));
        }
    }
}
