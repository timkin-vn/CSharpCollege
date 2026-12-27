using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.BusinessModels
{
    public class ProductCount
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int Count { get; set; }

        public DateTime Date { get; set; }

        public string ChangeReason { get; set; } = "";
    }
}
