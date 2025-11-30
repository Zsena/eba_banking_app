using System;
using System.Globalization;
using System.Windows.Controls;

namespace EBA.Validation
{
    public class DecimalPositiveValidationRule : ValidationRule
    {
        public static bool TryValidate(string? text, CultureInfo cultureInfo, out decimal amount, out string error)
        {
            error = string.Empty;
            var normalized = text?.Trim() ?? string.Empty;

            if (!decimal.TryParse(normalized, NumberStyles.Number, cultureInfo, out amount))
            {
                error = "Csak numerikus érték adható meg.";
                return false;
            }

            if (amount <= 0)
            {
                error = "Az összegnek pozitívnak kell lennie.";
                return false;
            }

            return true;
        }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var text = value?.ToString() ?? string.Empty;
            var isValid = TryValidate(text, cultureInfo, out _, out var error);
            return isValid
                ? ValidationResult.ValidResult
                : new ValidationResult(false, error);
        }
    }
}
