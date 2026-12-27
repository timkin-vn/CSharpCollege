using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using Marketplace.Common.BusinessModels;

namespace Marketplace.Wpf.ViewServices
{
    [ValueConversion(typeof(IEnumerable<ProductPrice>), typeof(string))]
    public class PriceConverter : IValueConverter
    {
        public string Separator { get; set; }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is  IEnumerable<ProductPrice> prices)
            {
                string separator = parameter as string ?? Separator;
                if (prices.ToList().Count == 0) return "Нет больше цен";
                return "Цены:" + string.Join(separator, prices.Select(p => $"{p.Price}₽ - {p.Date:D}"));
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException("Converting a single string back to an arbitrary IEnumerable is not supported.");
        }
    }
}
