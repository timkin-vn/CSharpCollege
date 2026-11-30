using Marketplace.Common.BusinessModels.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.BusinessModels
{
    public class Status
    {
        public int Id { get; set; }

        public string StatusText { get; set; }

        public OrderStatusEnum StatusValue { get; set; }
    }
}
