using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ServicioDeCarga.Data
{
    public class DapperRepository
    {
        private readonly string _connectionString;

        public DapperRepository(string connectionString)
        {
            var configuration = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
               .Build();

            _connectionString = configuration.GetConnectionString("LocalConnection");
        }


        public dynamic ExecuteQuery(string query)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            string sql = query;
            return connection.Query<dynamic>(sql);
        }

        public bool TestConnection(string connectionString1)
        {
            Console.WriteLine($"Probando conexión a la base de datos con la cadena: {connectionString1}");
            using (SqlConnection connection = new SqlConnection())
            {
                connection.ConnectionString = connectionString1;
                connection.Open();
                connection.Close();
                return true;
            }
        }

    }
}
