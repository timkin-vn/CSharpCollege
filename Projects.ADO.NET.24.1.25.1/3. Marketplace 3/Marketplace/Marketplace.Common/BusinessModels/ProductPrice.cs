using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.BusinessModels
{
    public class ProductPrice
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public decimal Price { get; set; }

        public DateTime Date { get; set; }
    }
}
