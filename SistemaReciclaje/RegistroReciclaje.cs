using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SistemaReciclaje
{
    class RegistroReciclaje
    {
        public Usuario Usuario { get; set; }
        public Material Material { get; set; }
        public decimal CantidadKg { get; set; }

        public int CalcularPuntos()
        {
            return (int)(CantidadKg * Material.PuntosPorKg);
        }
    }
}



