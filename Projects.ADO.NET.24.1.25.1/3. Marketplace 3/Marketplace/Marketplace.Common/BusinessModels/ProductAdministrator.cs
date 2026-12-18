using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.BusinessModels
{
    public class ProductAdministrator
    {
        public int Id { get; set; }
        public int AdministratorId { get; set; }

        public int ProductId { get; set; }

        public DateTime Date { get; set; }
    }
}
