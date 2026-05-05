using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    class DBConnection
    {
        public static MySqlConnection GetConnection()
        {
            string conn = "server=localhost;database=library_system;uid=root;pwd=;";

            MySqlConnection connection = new MySqlConnection(conn);

            return connection;
        }
    }
}