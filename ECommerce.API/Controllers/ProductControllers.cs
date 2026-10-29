using ECommerce.API.Attributes;
using ECommerce.Application.Common;
using ECommerce.Application.Contract;
using ECommerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    public class ProductControllers : ApiBaseController
    {
        private readonly IProductService productService;

        public ProductControllers(IProductService productService)
        {
            this.productService = productService;

        }
        #region Get All product

        // GET: api/ProductControllers => Get all products
        [HttpGet("products")]
        [RedisCache(90)]
        public async Task <ActionResult<PaginatedResult<ProductDto>>> GetAllProducts ([FromQuery]ProductQueryParams queryParams, CancellationToken ct )
        {
            var result = await productService.GetAllProductsAsync(queryParams,ct);
            return ToActionResult(result);
        }
        #endregion

        #region Get Product By Id 
        // GET: api/ProductControllers/{id} => Get product by id
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct (int id, CancellationToken ct )
        {
            var result = await productService.GetProductByIdAsync(id, ct);
            return ToActionResult(result);
        }
        #endregion

        #region Get All Types 
        // GET: api/ProductControllers/types => Get all types
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct )
        {
            return ToActionResult(await productService.GetAllTypesAsync(ct));
        }

        #endregion

        #region Get ALL Brands
        // GET: api/ProductControllers/brands => Get all brands
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct )
        {
            return ToActionResult(await productService.GetAllBrandsAsync(ct));
        }
        #endregion

    }
}

