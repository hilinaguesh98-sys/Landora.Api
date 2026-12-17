using Landora.Api.Models;

namespace Landora.Api.Services;

public interface IAuthService
{
    Result<User> Register(RegisterRequest request);
    Result<AuthTokenResponse> Login(LoginRequest request);
}
