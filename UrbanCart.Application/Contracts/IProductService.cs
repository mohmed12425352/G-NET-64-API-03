using UrbanCart.Application.Common;
using UrbanCart.Application.DTOs.Product;

namespace UrbanCart.Application.Contracts
{
    public interface IProductService
    {
        Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(CancellationToken cancellationToken = default);
        Task<Result<ProductDto>> GetProductAsync(int id, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken cancellationToken = default);
    }
}
