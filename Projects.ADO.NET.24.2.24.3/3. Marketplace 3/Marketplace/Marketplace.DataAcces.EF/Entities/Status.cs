using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAcces.EF.Entities
{
    public class Status
    {
        public int Id { get; set; }

        public string StatusDescription { get; set; } = "";

        public int Value { get; set; }
    }
}
