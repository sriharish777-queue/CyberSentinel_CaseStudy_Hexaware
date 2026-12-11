using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace Util
{
    public class PropertyUtil
    {
        public static string GetPropertyString()
        {
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            SqlConnectionStringBuilder builder = new()
            {
                DataSource = config["Database:Host"],
                InitialCatalog = config["Database:DatabaseName"],
                IntegratedSecurity = bool.Parse(
                    config["Database:IntegratedSecurity"]!),
                TrustServerCertificate = bool.Parse(
                    config["Database:TrustServerCertificate"]!)
            };

            return builder.ConnectionString;
        }
    }
}