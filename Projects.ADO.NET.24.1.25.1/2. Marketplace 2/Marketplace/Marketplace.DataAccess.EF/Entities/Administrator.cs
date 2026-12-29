using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.EF.Entities
{
    public class Administrator
    {
        public int Id { get; set; }
        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Login { get; set; }
        public int Age { get; set; }

        public string Phone { get; set; }

        public string Password { get; set; }
    }
}
