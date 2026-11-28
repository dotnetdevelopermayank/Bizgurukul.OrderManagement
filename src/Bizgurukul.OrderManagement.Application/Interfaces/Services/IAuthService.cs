using Bizgurukul.OrderManagement.Application.DTOs.Auth;

namespace Bizgurukul.OrderManagement.Application.Interfaces.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
}