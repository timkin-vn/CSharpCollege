using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.Dapper.Infrastructure
{
    internal static class ConnectionStringFactory
    {
        public static string GetConnectionString()
        {
            var config = new ConfigurationBuilder().AddJsonFile("appsettingsdapper.json").Build();
            return config.GetConnectionString("Main");
        }
    }
}
