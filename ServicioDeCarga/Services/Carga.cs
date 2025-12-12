using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Win32;
using ServicioDeCarga.Data;

namespace ServicioDeCarga.Services
{
    public class Carga
    {
        private readonly string _connectionString;
        private DapperRepository dapperConection;

        public Carga()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            //docker run -d -e SA_PASSWORD=C0ntrasena -e SQLSERVER_DATABASE=Test -e SQLSERVER_USER=davinci -e SQLSERVER_PASSWORD=C0ntraena -p 27017:1433 exoplatform/sqlserver
            _connectionString = configuration.GetConnectionString("LocalConnection");
            dapperConection = new DapperRepository(_connectionString);
        }


        public void readFiles()
        {
            string rutaCarpeta = @"D:\CARGA";
            string[] archivos = Directory.GetFiles(rutaCarpeta, "*.txt");


            foreach (string archivo in archivos)
            {
                try
                {
                    Console.WriteLine($"-----------------| Leyendo archivo: {Path.GetFileName(archivo)} |-----------------");
                    DataTable tabla = new DataTable();

                    string[] archiveColumnsFromDB = GetColumns();

                    string contenido = File.ReadAllText(archivo);
                    tabla = Functions.GetTableFromArchive(contenido, archiveColumnsFromDB);

                    Console.WriteLine("\n Datos cargados en DataTable");

                    InsertData(tabla,archiveColumnsFromDB);

                    Console.WriteLine("---------------------------------------------------");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al cargar el archivo {Path.GetFileName(archivo)}: {ex.Message}");
                }
                
            }

        }

        private dynamic ExecuteQuery(string query)
        {
            return dapperConection.ExecuteQuery(query);
        }

        public bool TestConnection()
        {
            try
            {
                var connect = dapperConection.TestConnection(_connectionString);
                if (connect)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex) 
            { 
                Console.WriteLine(ex.Message);
                return false;
            }
        }


        public string[] GetColumns()
        {
            var dataColumns = ExecuteQuery("SELECT TOP 1 * FROM ArchiveVersions ORDER BY [Version]");

            foreach (var row in dataColumns)
            {
                dynamic modelo = new ExpandoObject();
                foreach(var element in row)
                {
                    var dict = (IDictionary<string, object>)modelo;
                    dict.Add(element.Key, element.Value);

                    if (dict.ContainsKey("ArchiveColumns"))
                    {
                        string archiveColumns = (string)dict["ArchiveColumns"];
                        string[] columns = archiveColumns.Split('|');
                        return columns;
                    }
                }
            }
            return new string[] { };
        }


        public void InsertData(DataTable dataTable, string[] columnMapping)
        {
            try
            {
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    throw new Exception("No hay datos para insertar.");
                }
                if (columnMapping == null || columnMapping.Length == 0)
                {
                    throw new Exception("No hay columnas para mapear.");
                }

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(conn))
                    {
                        bulkCopy.DestinationTableName = "dbo.PagosClientes";

                        for (int i = 0; i < columnMapping.Length; i++)
                        {
                            bulkCopy.ColumnMappings.Add(columnMapping[i], columnMapping[i]);
                        }

                        // Si la primera fila es el encabezado se elimina
                        dataTable.Rows[0].Delete();
                        dataTable.AcceptChanges();

                        bulkCopy.WriteToServer(dataTable);
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return;
            }
                
        }

    }
}
