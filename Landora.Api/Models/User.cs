namespace Landora.Api.Models;

public enum UserRole
{
    Visitor,
    TourismEditor,
    Administrator
}

public sealed class User
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Email { get; init; }
    public required string PasswordHash { get; set; }
    public UserRole Role { get; init; }
    public string? RefreshTokenHash { get; set; }
    public DateTimeOffset? RefreshTokenExpiresAt { get; set; }
}
