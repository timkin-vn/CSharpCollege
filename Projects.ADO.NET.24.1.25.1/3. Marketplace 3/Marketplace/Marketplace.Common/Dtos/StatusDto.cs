using Marketplace.Common.BusinessModels.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.Dtos
{
    public class StatusDto
    {
        public int Id { get; set; }

        public string StatusText { get; set; }

        public OrderStatusEnum StatusValue { get; set; }
    }
}
