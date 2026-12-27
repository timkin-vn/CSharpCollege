using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Helpers;

namespace Marketplace.Wpf.Models
{
    public class OrderEnumConverter
    {
        private OrderStatusEnum _status;

        public OrderEnumConverter(OrderStatusEnum status)
        {
            _status = status;
        }

        public static implicit operator Status(OrderEnumConverter converter) => new()
        {
            Id = (int)converter._status,
            StatusText = EnumHelper.GetDescription(converter._status),
            StatusValue = converter._status
        };
    }
}
