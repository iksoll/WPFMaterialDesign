using System.Globalization;
using System.Windows.Controls;

namespace НикитенкоWPF2.ValidationRules
{
    public class RequiredRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string input = value as string;
            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, "Поле обязательно для заполнения");
            return ValidationResult.ValidResult;
        }
    }
}