using System.ComponentModel.DataAnnotations;
using Landora.Api.Validation;

namespace Landora.Api.Models;

/// <summary>Credentials for requesting access and refresh tokens.</summary>
public sealed record LoginRequest(
    [param: Required(ErrorMessage = "An Ethiopian mobile number is required.")]
    [param: EthiopianMobile]
    string MobileNumber,
    [param: Required(ErrorMessage = "A password is required.")]
    string Password);
