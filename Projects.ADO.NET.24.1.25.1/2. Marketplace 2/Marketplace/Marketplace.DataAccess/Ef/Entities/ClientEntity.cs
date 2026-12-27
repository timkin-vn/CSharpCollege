using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.Ef.Entities
{
    public class ClientEntity
    {
        public int Id { get; set; }
        public string Login { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Address { get; set; } = null!;
    }
}