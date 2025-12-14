using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=localhost;Database=SistemaReciclaje;Trusted_Connection=True;";

        using (SqlConnection conexion = new SqlConnection(connectionString))
        {
            conexion.Open();

            string sql = "INSERT INTO Usuario (Nombre, Correo, PuntosAcumulados) " +
                         "VALUES ('Ana', 'ana@email.com', 50)";

            SqlCommand comando = new SqlCommand(sql, conexion);
            comando.ExecuteNonQuery();

            Console.WriteLine("Usuario guardado correctamente");
        }

        Console.ReadKey();
    }
}
namespace SistemaReciclaje
{
    public class Main
    {
        string connectionString = "Server=localhost;Database=SistemaReciclaje;Trusted_Connection=True;";
    }
}