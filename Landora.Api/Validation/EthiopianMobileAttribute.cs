using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Landora.Api.Validation;

[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property)]
public sealed class EthiopianMobileAttribute : ValidationAttribute
{
    private static readonly Regex MobileNumberPattern = new(
        @"\A(?:(?:09|07)\d{8}|\+251(?:9|7)\d{8})\z",
        RegexOptions.CultureInvariant);

    public EthiopianMobileAttribute()
    {
        ErrorMessage = "Enter an Ethiopian mobile number beginning with 09, 07, +2519, or +2517.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        return value is string mobileNumber && MobileNumberPattern.IsMatch(mobileNumber)
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessageString);
    }
}
