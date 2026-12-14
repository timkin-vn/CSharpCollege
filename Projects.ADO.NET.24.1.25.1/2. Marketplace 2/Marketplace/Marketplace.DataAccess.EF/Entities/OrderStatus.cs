using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.EF.Entities
{
    public class OrderStatus
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int StatusId { get; set; }

        public DateTime Date { get; set; }

        public Order Order { get; set; }

        public Status Status { get; set; }
    }
}
