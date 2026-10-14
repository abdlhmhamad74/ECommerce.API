using ECommerce.Application.Common;
using ECommerce.Application.Contract;
using ECommerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController] //automatic model validation and binding, and it provides a set of conventions for building RESTful APIs.
    public class ProductControllers : ControllerBase
    {
        private readonly IProductService productService;

        public ProductControllers(IProductService productService)
        {
            this.productService = productService;

        }
        #region Get All product

        // GET: api/ProductControllers => Get all products
        [HttpGet("products")]
        public async Task <ActionResult<Result<IReadOnlyList<ProductDto>>>> GetAllProducts (CancellationToken ct = default)
        {
            var result = await productService.GetAllProductsAsync(ct);
            return Ok(result);
        }
        #endregion

        #region Get Product By Id 
        // GET: api/ProductControllers/{id} => Get product by id
        [HttpGet("{id}")]
        public async Task<ActionResult<Result<ProductDto>>> GetProductById(int id, CancellationToken ct = default)
        {
            var result = await productService.GetProductByIdAsync(id, ct);
            return Ok(result);
        }
        #endregion

        #region Get All Types 
        // GET: api/ProductControllers/types => Get all types
        [HttpGet("types")]
        public async Task<ActionResult<Result<IReadOnlyList<TypeDto>>>> GetAllTypes(CancellationToken ct = default)
        {
            return Ok(await productService.GetAllTypesAsync(ct));
        }

        #endregion

        #region Get ALL Brands
        // GET: api/ProductControllers/brands => Get all brands
        [HttpGet("brands")]
        public async Task<ActionResult<Result<IReadOnlyList<BrandDto>>>> GetAllBrands(CancellationToken ct = default)
        {
            return Ok(await productService.GetAllBrandsAsync(ct));
        }
        #endregion

    }
}

