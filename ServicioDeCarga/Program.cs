
using ServicioDeCarga;
using ServicioDeCarga.Services;

Console.WriteLine("Ejecutando carga...");


Carga carga = new Carga();

if(carga.TestConnection()) Console.WriteLine($"Conexión a la base de datos exitosa. {carga.ToString()}");
else Console.WriteLine($"Conexión a la base de datos fallida :(. {carga.ToString()}"); 


Console.ReadLine();



//try
//{
//    carga.readFiles();
//}
//catch (Exception ex)
//{
//    Console.WriteLine("Error: " + ex.Message);
//}
    

//Console.WriteLine("Carga de pagos finalizada.");

//Console.WriteLine("Próxima carga se realiza en " + DateTime.Now + " horas");

//Console.ReadLine();


