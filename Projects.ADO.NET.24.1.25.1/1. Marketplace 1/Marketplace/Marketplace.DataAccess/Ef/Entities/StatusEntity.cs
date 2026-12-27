using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels.Enums;

namespace Marketplace.DataAccess.Ef.Entities
{
    public class StatusEntity
    {
        public int Id { get; set; }
        public string StatusText { get; set; } = null!;
        public OrderStatusEnum StatusValue { get; set; }
    }
}