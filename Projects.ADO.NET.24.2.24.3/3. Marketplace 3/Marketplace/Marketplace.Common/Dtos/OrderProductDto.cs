using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.Dtos
{
    public class OrderProductDto
    {
        public decimal Sum => Price * Count;
        public string Name { get; set; } = "";
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public decimal Price { get; set; }

        public int Count { get; set; }
    }
}
