using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;






namespace SistemaReciclaje
{
    class Program
    {
        static void Main()
        {
            // Crear un usuario
            Usuario u = new Usuario { Nombre = "Ana", Correo = "ana@email.com", PuntosAcumulados = 0 };

            // Crear un material reciclable
            Material m = new Material { NombreMaterial = "Plástico", PuntosPorKg = 10 };

            // Registrar el reciclaje
            RegistroReciclaje r = new RegistroReciclaje
            {
                Usuario = u,
                Material = m,
                CantidadKg = 5 // Cantidad reciclada (kg)
            };

            // Calcular los puntos por el reciclaje
            int puntos = r.CalcularPuntos();
            u.PuntosAcumulados += puntos;

            // Mostrar el resultado
            Console.WriteLine($"Usuario: {u.Nombre}");
            Console.WriteLine($"Material: {m.NombreMaterial}");
            Console.WriteLine($"Puntos obtenidos: {puntos}");
            Console.WriteLine($"Total puntos: {u.PuntosAcumulados}");

            // Esperar que el usuario presione una tecla antes de cerrar
            Console.ReadKey();
        }
    }
}
