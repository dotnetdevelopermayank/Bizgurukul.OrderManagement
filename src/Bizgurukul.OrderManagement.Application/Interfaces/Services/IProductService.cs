using Bizgurukul.OrderManagement.Application.DTOs.Products;

namespace Bizgurukul.OrderManagement.Application.Interfaces.Services;

public interface IProductService
{
    Task<ProductResponseDto> CreateAsync(CreateProductDto request);

    Task<ProductResponseDto> UpdateAsync(
        Guid id,
        UpdateProductDto request);

    Task<IReadOnlyList<ProductResponseDto>> GetAllAsync();
}