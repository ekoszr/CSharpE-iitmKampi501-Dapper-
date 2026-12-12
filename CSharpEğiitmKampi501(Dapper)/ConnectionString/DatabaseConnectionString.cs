using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEğiitmKampi501_Dapper_.ConnectionString
{
    public static class DatabaseConnectionString
    {
        public static void SQLDatabaseConnectionString()
        {
            SqlConnection connection = new SqlConnection("Server=DESKTOP-RCA8759\\EKOSZR;initial catalog=EgitimKampiDapperDb;integrated security=true");
        }
    }
}
