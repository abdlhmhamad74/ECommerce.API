using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Contract;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Specification;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class ProductServices : IProductService
    {

        private readonly IUnitOfWork unitOfWork;

        private readonly IMapper mapper;

        public ProductServices(IUnitOfWork unitOfWork,IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);
            var data = mapper.Map<IReadOnlyList<BrandDto>>(brands);
            return Result<IReadOnlyList<BrandDto>>.ok(data);    

        }
        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct = default)
        {

            var spec = new ProductWithBrandAndTypeSpec(queryParams);
            var products = await unitOfWork.GetRepository<Product, int>().GetAllAsync(spec);
            var data = mapper.Map<IReadOnlyList<ProductDto>>(products);
            var countSpec = new ProductCountSpeccification(queryParams);
            var countOfALLProoducts = await unitOfWork.GetRepository<Product, int>().CountAsync(countSpec);
            var Result= new PaginatedResult<ProductDto>(queryParams.PageIndex, queryParams.PageSize, countOfALLProoducts, data);
            return Result<PaginatedResult<ProductDto>>.ok(Result);

        }
        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await unitOfWork.GetRepository<ProductType , int>().GetAllAsync(ct);
            var data = mapper.Map<IReadOnlyList<TypeDto>>(types);
            return Result<IReadOnlyList<TypeDto>>.ok(data);
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var spec =new ProductWithBrandAndTypeSpec(id);
            var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec ,ct);
            if (product is null)
            {
                return Result<ProductDto>.Fail(Errors.Notfound("Product not found",$"Product with id {id} not found"));
            }
            return Result<ProductDto>.ok(mapper.Map<ProductDto>(product));
        }
    }
}
