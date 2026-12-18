using System.ComponentModel.DataAnnotations;

namespace Landora.Api.Models;

/// <summary>Information for registering a visitor account.</summary>
public sealed class RegisterRequest
{
    [Required(ErrorMessage = "An email address is required.")]
    [EmailAddress(ErrorMessage = "A valid email address is required.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A password is required.")]
    [StringLength(128, MinimumLength = 4, ErrorMessage = "Password must be between 4 and 128 characters.")]
    public string Password { get; set; } = string.Empty;
}
