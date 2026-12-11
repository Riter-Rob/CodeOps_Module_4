using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace AddisEats.Api.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public class EthiopianMobileAttribute : ValidationAttribute
{
    private static readonly Regex EthiopianRegex = new(@"^(?:\+251|0)[97]\d{8}$", RegexOptions.Compiled);

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return ValidationResult.Success;
        }

        string stringValue = value.ToString()!.Trim();
        if (!EthiopianRegex.IsMatch(stringValue))
        {
            return new ValidationResult("Phone number must be a valid Ethiopian mobile (+2519..., +2517..., 09..., or 07...).");
        }

        return ValidationResult.Success;
    }
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public class EtbAmountAttribute : ValidationAttribute
{
    private readonly decimal _min;
    private readonly decimal _max;

    public EtbAmountAttribute(double min = 10.0, double max = 50000.0)
    {
        _min = (decimal)min;
        _max = (decimal)max;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is decimal amount)
        {
            if (amount < _min || amount > _max)
            {
                return new ValidationResult($"Amount must be between {_min:N2} ETB and {_max:N2} ETB.");
            }
        }

        return ValidationResult.Success;
    }
}
