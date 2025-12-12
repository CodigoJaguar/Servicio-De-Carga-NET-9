using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicioDeCarga
{
    public class Functions
    {

        public static DataTable GetTableFromArchive(string contenido, string[] columnsFromDb)
        {
            DataTable tabla = new DataTable();
            // Supongamos que no conocemos el número exacto de columnas hasta leer el primer archivo
            bool columnasCreadas = false;

            string[] registros = contenido.Split(
                new[] { "\r\n", "\r", "\n" },           // acepta saltos de línea Windows, Linux, Mac
                StringSplitOptions.RemoveEmptyEntries   //  quita líneas vacías
                );


            foreach (string registro in registros)
            {
                // Dividir cada línea en columnas usando coma
                string[] columnas = registro.Split(',');


                // Si las columnas no coinciden con las de la base de datos, ajustar el número de columnas
                if (!checkArraySizes(columnas,columnsFromDb))
                {
                    Console.WriteLine("Los tamaños de los arreglos no coinciden.");
                    throw new Exception("Columnas no coinciden");
                    Array.Resize(ref columnas, columnsFromDb.Length);
                }
      

                // Si aún no hemos creado columnas en la tabla -> crearlas
                if (!columnasCreadas)
                {
                    for (int i = 0; i < columnas.Length; i++)
                    {
                        tabla.Columns.Add(columnsFromDb[i], typeof(string));
                    }
                    columnasCreadas = true;
                }

                // Agregar la fila a la tabla
                tabla.Rows.Add(columnas);
            }


            return tabla;
        }


        public static bool checkArraySizes(string[] array1, string[] array2)
        {
            // Verifica si los tamaños de los dos arreglos son iguales
            if (array1.Length != array2.Length)
            {
                return false;
            }
            else
            {
                return true;
            }
        }


    }
}


