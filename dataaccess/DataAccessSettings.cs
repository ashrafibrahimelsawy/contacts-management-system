using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dataaccess
{
     public static class DataAccessSettings
    {
        
            // Uses Windows authentication against a local SQL Server instance.
            // Change "Server=." to your instance name (e.g. ".\\SQLEXPRESS") if needed.
            public static string connectionString = "Server=.;Database=ContactsDB;Integrated Security=True;TrustServerCertificate=True";

        
    }
}