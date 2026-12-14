using Marketplace.Common.BusinessModels.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.BusinessModels
{
    public class OrderStatus
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public OrderStatusEnum Status { get; set; }

        public int StatusId { get; set; }

        public DateTime Date { get; set; }
    }
}
