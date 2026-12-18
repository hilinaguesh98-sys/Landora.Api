using System.ComponentModel.DataAnnotations;

namespace Landora.Api.Models;

/// <summary>Credentials for requesting access and refresh tokens.</summary>
public sealed class LoginRequest
{
    [Required(ErrorMessage = "An email address is required.")]
    [EmailAddress(ErrorMessage = "A valid email address is required.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A password is required.")]
    public string Password { get; set; } = string.Empty;
}
