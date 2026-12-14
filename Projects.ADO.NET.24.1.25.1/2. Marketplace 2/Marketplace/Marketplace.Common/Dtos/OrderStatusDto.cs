using Marketplace.Common.BusinessModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.Dtos
{
    public class OrderStatusDto
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public StatusDto Status { get; set; }

        public DateTime Date { get; set; }
    }
}
