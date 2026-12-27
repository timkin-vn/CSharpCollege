using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using Marketplace.Common.BusinessModels;

namespace Marketplace.Wpf.ViewServices
{
    [ValueConversion(typeof(ProductPrice), typeof(string))]
    public class PriceDecimalConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is ProductPrice price)
            {
                if (price is null) return "Цены нет";
                return $"{price.Price}₽ - {price.Date:D}";
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException("Converting a single string back to an arbitrary ProductPrice is not supported.");
        }
    }
}
