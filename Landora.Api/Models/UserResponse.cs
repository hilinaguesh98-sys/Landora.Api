namespace Landora.Api.Models;

/// <summary>Public account fields returned by the authentication API.</summary>
public sealed record UserResponse(Guid Id, string MobileNumber, UserRole Role);
