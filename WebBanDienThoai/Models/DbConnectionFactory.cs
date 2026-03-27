using System;
using System;
using System.Configuration;

namespace WebBanDienThoai.Models
{
    public static class DbConnectionFactory
    {
        public static string ConnectionString
        {
            get
            {
                var connection = ConfigurationManager.ConnectionStrings["WebBanDienThoaiConnectionString"];
                if (connection == null || string.IsNullOrWhiteSpace(connection.ConnectionString))
                {
                    throw new InvalidOperationException("Không tìm th?y connection string 'WebBanDienThoaiConnectionString' trong Web.config.");
                }

                return connection.ConnectionString;
            }
        }
    }
}
