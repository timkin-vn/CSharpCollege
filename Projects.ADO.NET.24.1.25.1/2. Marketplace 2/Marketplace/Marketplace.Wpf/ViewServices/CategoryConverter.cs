using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using Marketplace.Common.BusinessModels;

namespace Marketplace.Wpf.ViewServices
{
    [ValueConversion(typeof(ProductCategory), typeof(string))]
    public class CategoryConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is ProductCategory category)
            {
                if (category == null) return "Нет категории";
                return $"Категория: {category.CategoryName}";
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException("Converting a single string back to an arbitrary ProductCategory is not supported.");
        }
    }
}
