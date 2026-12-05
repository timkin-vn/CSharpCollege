using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace FifteenGame.Wpf
{
    public class ThemeColorConverter : IValueConverter
    {
        public static ThemeColorConverter Instance { get; } = new ThemeColorConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isDark && isDark)
                return Brushes.White;

            return Brushes.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}