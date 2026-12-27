using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.Ef.Entities
{
    public class OrderStatusEntity
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int StatusId { get; set; }
        public DateTime Date { get; set; }

        public StatusEntity? Status { get; set; }
    }
}