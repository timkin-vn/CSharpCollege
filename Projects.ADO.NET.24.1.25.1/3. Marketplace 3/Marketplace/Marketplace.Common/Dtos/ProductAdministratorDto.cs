using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.Dtos
{
    public class ProductAdministratorDto
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int AdministratorId { get; set; }

        public DateTime Date {  get; set; }
    }
}
