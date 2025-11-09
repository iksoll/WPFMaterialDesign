using System;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;

namespace НикитенкоWPF2.ValidationRules
{
    public class DateRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();
            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, "Дата обязательна для заполнения");

            if (!DateTime.TryParseExact(input, "dd.MM.yyyy", cultureInfo, DateTimeStyles.None, out var date))
                return new ValidationResult(false, "Неверный формат даты");

            if (date > DateTime.Today)
                return new ValidationResult(false, "Дата не может быть позже сегодняшней");

            return ValidationResult.ValidResult;
        }
    }
}