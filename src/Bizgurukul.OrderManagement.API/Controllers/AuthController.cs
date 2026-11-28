using Bizgurukul.OrderManagement.Application.DTOs.Auth;
using Bizgurukul.OrderManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bizgurukul.OrderManagement.API.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // POST: /auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequestDto request)
    {
        var response = await _authService.LoginAsync(request);

        return Ok(response);
    }
}