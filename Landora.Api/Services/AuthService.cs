using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Landora.Api.Models;
using Landora.Api.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Landora.Api.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserStore _userStore;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly JwtOptions _jwtOptions;

    public AuthService(
        IUserStore userStore,
        IPasswordHasher<User> passwordHasher,
        IOptions<JwtOptions> jwtOptions)
    {
        _userStore = userStore;
        _passwordHasher = passwordHasher;
        _jwtOptions = jwtOptions.Value;
    }

    public Result<User> Register(RegisterRequest request)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Email.Split('@')[0],
            Email = InMemoryUserStore.NormalizeEmail(request.Email),
            PasswordHash = string.Empty,
            Role = UserRole.Visitor
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        return _userStore.TryAdd(user)
            ? Result<User>.Success(user)
            : Result<User>.Failure(Error.UserAlreadyRegistered);
    }

    public Result<AuthTokenResponse> Login(LoginRequest request)
    {
        var user = _userStore.FindByEmail(request.Email);
        if (user is null)
        {
            return Result<AuthTokenResponse>.Failure(Error.InvalidCredentials);
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            return Result<AuthTokenResponse>.Failure(Error.InvalidCredentials);
        }

        if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
        }

        var now = DateTimeOffset.UtcNow;
        var accessTokenExpiresAt = now.AddMinutes(_jwtOptions.AccessTokenMinutes);
        var refreshTokenExpiresAt = now.AddDays(_jwtOptions.RefreshTokenDays);
        var accessToken = CreateAccessToken(user, now, accessTokenExpiresAt);
        var refreshToken = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(64));

        user.RefreshTokenHash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
        user.RefreshTokenExpiresAt = refreshTokenExpiresAt;

        return Result<AuthTokenResponse>.Success(new AuthTokenResponse(
            accessToken,
            "Bearer",
            accessTokenExpiresAt,
            refreshToken,
            refreshTokenExpiresAt));
    }

    private string CreateAccessToken(User user, DateTimeOffset issuedAt, DateTimeOffset expiresAt)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SigningKey));
        var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString("D")),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
            new Claim(
                JwtRegisteredClaimNames.Iat,
                issuedAt.ToUnixTimeSeconds().ToString(System.Globalization.CultureInfo.InvariantCulture),
                ClaimValueTypes.Integer64),
            new Claim("role", user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: issuedAt.UtcDateTime,
            expires: expiresAt.UtcDateTime,
            signingCredentials: signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
