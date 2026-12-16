using Marketplace.Common.BusinessModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.Dtos
{
    public class OrderProductDto
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public ProductDto? Product { get; set; }

        public int Count { get; set; }

        public decimal Price { get; set; }
    }
}
