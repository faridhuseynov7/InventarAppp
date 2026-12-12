using System;
using System.Configuration;
using System.Data.SqlClient;

namespace InventarApp.DataAccess
{
    public static class InventoryDb
    {
        public static SqlConnection CreateConnection()
        {
            var cs = ConfigurationManager.ConnectionStrings["InventoryDB"];
            if (cs == null)
                throw new InvalidOperationException("InventoryDB bağlantı sətri App.config-də tapılmadı.");
            return new SqlConnection(cs.ConnectionString);
        }
    }
}
