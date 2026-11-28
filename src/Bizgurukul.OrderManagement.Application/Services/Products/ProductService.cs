using Bizgurukul.OrderManagement.Application.DTOs.Products;
using Bizgurukul.OrderManagement.Application.Exceptions;
using Bizgurukul.OrderManagement.Application.Interfaces.Repositories;
using Bizgurukul.OrderManagement.Application.Interfaces.Services;
using Bizgurukul.OrderManagement.Domain.Entities;

namespace Bizgurukul.OrderManagement.Application.Services.Products;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductResponseDto> CreateAsync(
        CreateProductDto request)
    {
        ValidateProduct(request.Name, request.Price, request.StockQuantity);

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Price = request.Price,
            StockQuantity = request.StockQuantity
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return MapToResponse(product);
    }

    public async Task<ProductResponseDto> UpdateAsync(
        Guid id,
        UpdateProductDto request)
    {
        ValidateProduct(request.Name, request.Price, request.StockQuantity);

        var product = await _unitOfWork.Products.GetByIdAsync(id);

        if (product is null)
        {
            throw new NotFoundException(
                $"Product with ID '{id}' was not found.");
        }

        product.Name = request.Name.Trim();
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return MapToResponse(product);
    }

    public async Task<IReadOnlyList<ProductResponseDto>> GetAllAsync()
    {
        var products = await _unitOfWork.Products.GetAllAsync();

        return products.Select(MapToResponse).ToList();
    }

    private static void ValidateProduct(
        string name,
        decimal price,
        int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Product name is required.");
        }

        if (name.Trim().Length > 200)
        {
            throw new ArgumentException(
                "Product name cannot exceed 200 characters.");
        }

        if (price <= 0)
        {
            throw new ArgumentException(
                "Product price must be greater than zero.");
        }

        if (stockQuantity < 0)
        {
            throw new ArgumentException(
                "Stock quantity cannot be negative.");
        }
    }

    private static ProductResponseDto MapToResponse(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            StockQuantity = product.StockQuantity
        };
    }
}