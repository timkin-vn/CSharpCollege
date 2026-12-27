using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using Marketplace.Common.BusinessModels;
using Marketplace.Wpf.Models;

namespace Marketplace.Wpf.ViewServices
{
    [ValueConversion(typeof(IEnumerable<ProductCount>), typeof(string))]
    public class CountConverter : IValueConverter
    {
        public string Separator { get; set; } = ", ";
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is IEnumerable<ProductCount> counts)
            {
                string separator = parameter as string ?? Separator;
                if (counts.ToList().Count == 0) return "Нет больше количеств";
                return "Количества:\n" + string.Join(separator, counts.Select(c =>
                {
                    return string.Join(" - ", new string[]
                    {
                        string.Join(" ", new string[]
                        {
                            c.Count.ToString(), "продуктов"
                        }.Where(s => !string.IsNullOrWhiteSpace(s))),
                        c.ChangeReason,
                        c.Date.ToString("D")
                    }.Where(s => !string.IsNullOrWhiteSpace(s)));
                }));
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException("Converting a single string back to an arbitrary IEnumerable is not supported.");
        }
    }
}
