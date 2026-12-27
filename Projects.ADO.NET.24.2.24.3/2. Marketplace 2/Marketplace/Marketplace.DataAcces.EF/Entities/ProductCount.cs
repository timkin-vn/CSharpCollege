using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAcces.EF.Entities
{
    public class ProductCount
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int Count { get; set; }

        public DateTime Date { get; set; }

        public string ChangeReason { get; set; } = "";

        public Product Product { get; set; } = null!;
    }
}
