
using System;
using MySql.Data.MySqlClient;

namespace BarbershopManagementSystem
{
    public class DatabaseConnection
    {
        private string connectionString =
            "Server=localhost;" +
            "Database=barbershop_db;" +
            "Uid=root;" +
            "Pwd=;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
