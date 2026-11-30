using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace AddisEats.Api.Validation;

public class EthiopianMobileAttribute : ValidationAttribute
{
    private static readonly Regex Pattern = new(@"^(?:\+251|0)(?:9|7)\d{8}$", RegexOptions.Compiled);

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is not string s || !Pattern.IsMatch(s))
        {
            return new ValidationResult("Enter a valid Ethiopian mobile number (e.g. 0911223344 or 0711223344).");
        }

        return ValidationResult.Success;
    }
}
