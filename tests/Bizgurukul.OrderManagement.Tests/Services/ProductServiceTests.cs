
using Bizgurukul.OrderManagement.Application.DTOs.Products;
using Bizgurukul.OrderManagement.Application.Exceptions;
using Bizgurukul.OrderManagement.Application.Interfaces.Repositories;
using Bizgurukul.OrderManagement.Application.Services.Products;
using Bizgurukul.OrderManagement.Domain.Entities;
using Moq;

namespace Bizgurukul.OrderManagement.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _productRepositoryMock = new Mock<IProductRepository>();

        _unitOfWorkMock
            .Setup(x => x.Products)
            .Returns(_productRepositoryMock.Object);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        _productService = new ProductService(
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidProduct_ReturnsProduct()
    {
        // Arrange
        var request = new CreateProductDto
        {
            Name = "Laptop",
            Price = 55000,
            StockQuantity = 10
        };

        Product? savedProduct = null;

        _productRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Product>()))
            .Callback<Product>(product => savedProduct = product)
            .Returns(Task.CompletedTask);

        // Act
        var result = await _productService.CreateAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Laptop", result.Name);
        Assert.Equal(55000, result.Price);
        Assert.Equal(10, result.StockQuantity);

        Assert.NotNull(savedProduct);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_EmptyName_ThrowsArgumentException()
    {
        // Arrange
        var request = new CreateProductDto
        {
            Name = "",
            Price = 1000,
            StockQuantity = 5
        };

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.CreateAsync(request));

        // Assert
        Assert.Equal("Product name is required.", exception.Message);
    }

    [Fact]
    public async Task CreateAsync_InvalidPrice_ThrowsArgumentException()
    {
        // Arrange
        var request = new CreateProductDto
        {
            Name = "Laptop",
            Price = 0,
            StockQuantity = 5
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.CreateAsync(request));
    }

    [Fact]
    public async Task CreateAsync_NegativeStock_ThrowsArgumentException()
    {
        // Arrange
        var request = new CreateProductDto
        {
            Name = "Laptop",
            Price = 55000,
            StockQuantity = -1
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.CreateAsync(request));
    }

    [Fact]
    public async Task UpdateAsync_ExistingProduct_UpdatesProduct()
    {
        // Arrange
        var productId = Guid.NewGuid();

        var product = new Product
        {
            Id = productId,
            Name = "Old Laptop",
            Price = 40000,
            StockQuantity = 5
        };

        var request = new UpdateProductDto
        {
            Name = "New Laptop",
            Price = 55000,
            StockQuantity = 10
        };

        _productRepositoryMock
            .Setup(x => x.GetByIdAsync(productId))
            .ReturnsAsync(product);

        // Act
        var result = await _productService.UpdateAsync(
            productId, request);

        // Assert
        Assert.Equal("New Laptop", result.Name);
        Assert.Equal(55000, result.Price);
        Assert.Equal(10, result.StockQuantity);

        _productRepositoryMock.Verify(
            x => x.Update(product),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ProductNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var productId = Guid.NewGuid();

        var request = new UpdateProductDto
        {
            Name = "Laptop",
            Price = 55000,
            StockQuantity = 10
        };

        _productRepositoryMock
            .Setup(x => x.GetByIdAsync(productId))
            .ReturnsAsync((Product?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _productService.UpdateAsync(productId, request));
    }

    [Fact]
    public async Task GetAllAsync_ExistingProducts_ReturnsProducts()
    {
        // Arrange
        var products = new List<Product>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Laptop",
                Price = 55000,
                StockQuantity = 10
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Mobile",
                Price = 25000,
                StockQuantity = 5
            }
        };

        _productRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(products);

        // Act
        var result = await _productService.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, x => x.Name == "Laptop");
        Assert.Contains(result, x => x.Name == "Mobile");
    }
}
