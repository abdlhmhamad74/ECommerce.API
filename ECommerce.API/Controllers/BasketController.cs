using ECommerce.Application.Contract;
using ECommerce.Application.DTOs.Baskets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController : ApiBaseController
    {
        private readonly IBasketService _basketService;

        public BasketController(IBasketService _basketService ) 
        {
            this._basketService = _basketService;
        }
        [HttpGet("{Id}")]
        public async Task<ActionResult<BasketDto>> GetBasket(string Id, CancellationToken ct )
        {
            var result = await _basketService.GetBasketAsync(Id, ct);
            return ToActionResult(result);
        }
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basket, CancellationToken ct, TimeSpan? timetolive = null)
        {
            var result = await _basketService.CreateOrUpdateBasketAsync(basket, timetolive, ct);
            return ToActionResult(result);
        }

        [HttpDelete("{Id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string Id, CancellationToken ct )
        {
            var result = await _basketService.DeleteBasketAsync(Id, ct);
            return ToActionResult(result);
        }
    }
}
