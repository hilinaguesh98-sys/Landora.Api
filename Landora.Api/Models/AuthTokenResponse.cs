namespace Landora.Api.Models;

/// <summary>Access and refresh tokens issued after successful authentication.</summary>
public sealed record AuthTokenResponse(
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt);
