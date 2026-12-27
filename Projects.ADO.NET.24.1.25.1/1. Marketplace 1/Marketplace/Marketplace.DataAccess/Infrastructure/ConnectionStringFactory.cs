using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.Infrastructure
{
    public static class ConnectionStringFactory
    {
        public static string GetConnectionString()
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("dalsettings.json")
                .Build();

            return config.GetConnectionString("Main")!;
        }
    }
}