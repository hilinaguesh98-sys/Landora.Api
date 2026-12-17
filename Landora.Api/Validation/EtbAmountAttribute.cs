using System.ComponentModel.DataAnnotations;

namespace Landora.Api.Validation;

[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property)]
public sealed class EtbAmountAttribute : ValidationAttribute
{
    public EtbAmountAttribute()
    {
        ErrorMessage = "The ETB amount must be greater than zero and have at most two decimal places.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is not decimal amount)
        {
            return new ValidationResult(ErrorMessageString);
        }

        var scale = (decimal.GetBits(amount)[3] >> 16) & 0x7F;
        return amount > 0 && scale <= 2
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessageString);
    }
}
