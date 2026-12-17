using System.ComponentModel.DataAnnotations;
using Landora.Api.Validation;

namespace Landora.Api.Models;

/// <summary>Information for registering a visitor account.</summary>
public sealed record RegisterRequest(
    [param: Required(ErrorMessage = "An Ethiopian mobile number is required.")]
    [param: EthiopianMobile]
    string MobileNumber,
    [param: Required(ErrorMessage = "A password is required.")]
    [param: StringLength(128, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 128 characters.")]
    string Password);
