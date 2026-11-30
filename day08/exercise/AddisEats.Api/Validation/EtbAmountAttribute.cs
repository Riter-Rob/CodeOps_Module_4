using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Validation;

public class EtbAmountAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is not decimal d || d <= 0m)
        {
            return new ValidationResult("Amount must be greater than zero.");
        }

        if (decimal.Round(d, 2) != d)
        {
            return new ValidationResult("Amount cannot have more than two decimal places.");
        }

        return ValidationResult.Success;
    }
}
