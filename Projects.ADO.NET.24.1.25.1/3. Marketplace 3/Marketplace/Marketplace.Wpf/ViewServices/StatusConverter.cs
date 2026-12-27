using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using Marketplace.Common.BusinessModels;

namespace Marketplace.Wpf.ViewServices
{
    public class StatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is IEnumerable<OrderStatus> statuses)
            {
                if (statuses is null || statuses.Count() == 0) return "Нет статусов";
                var statusValue = statuses.Last().Status.StatusText;
                return statusValue;
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
