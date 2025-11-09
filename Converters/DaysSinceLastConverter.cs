using System;
using System.Globalization;
using System.Windows.Data;

namespace НикитенкоWPF2.Converters
{
    public class DaysSinceLastConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Patient p)
                return p.GetDaysSinceLastAppointment();
            return "Ошибка";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}