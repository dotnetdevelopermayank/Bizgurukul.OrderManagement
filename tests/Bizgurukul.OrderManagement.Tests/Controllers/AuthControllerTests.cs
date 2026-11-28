
using Bizgurukul.OrderManagement.API.Controllers;
using Bizgurukul.OrderManagement.Application.DTOs.Auth;
using Bizgurukul.OrderManagement.Application.DTOs.Common;
using Bizgurukul.OrderManagement.Application.Exceptions;
using Bizgurukul.OrderManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Bizgurukul.OrderManagement.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _authServiceMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _authServiceMock = new Mock<IAuthService>();
        _controller = new AuthController(_authServiceMock.Object);
    }

    [Fact]
    public async Task Login_ValidCredentials_Returns200OK()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "customer@bizgurukul.com",
            Password = "TestPassword123!"
        };

        var response = new LoginResponseDto
        {
            Token = "test-jwt-token",
            Email = request.Email,
            Role = "Customer",
            ExpiresAt = DateTime.UtcNow.AddMinutes(60)
        };

        _authServiceMock
            .Setup(x => x.LoginAsync(request))
            .ReturnsAsync(response);

        // Act
        var result = await _controller.Login(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);

        Assert.Equal(200, okResult.StatusCode);
        Assert.Equal(response, okResult.Value);

        _authServiceMock.Verify(
            x => x.LoginAsync(request),
            Times.Once);
    }

    [Fact]
    public async Task Login_InvalidCredentials_PropagatesException()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "customer@bizgurukul.com",
            Password = "WrongPassword"
        };

        _authServiceMock
            .Setup(x => x.LoginAsync(request))
            .ThrowsAsync(new InvalidCredentialsException());

        // Act & Assert
        await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => _controller.Login(request));
    }
}
