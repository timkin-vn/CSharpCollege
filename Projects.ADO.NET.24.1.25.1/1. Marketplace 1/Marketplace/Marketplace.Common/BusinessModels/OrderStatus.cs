using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.BusinessModels
{
    public class OrderStatus
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public Status Status { get; set; }

        public DateTime Date { get; set; }
    }
}
