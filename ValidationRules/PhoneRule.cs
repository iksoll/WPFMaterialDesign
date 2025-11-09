using System.Globalization;
using System.Linq;
using System.Windows.Controls;

namespace НикитенкоWPF2.ValidationRules
{
    public class PhoneRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();
            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, "Номер телефона обязателен");

            var digits = new string(input.Where(char.IsDigit).ToArray());
            if (digits.Length < 10 || digits.Length > 11)
                return new ValidationResult(false, "Номер должен содержать 10");


            return ValidationResult.ValidResult;
        }
    }
}
