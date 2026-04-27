using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Caja
    {
        public string Codigo;
        public string Descripcion;
        public double Peso;

        public override string ToString()
        {
            return "Código: " + Codigo +
                   " | Descripción: " + Descripcion +
                   " | Peso: " + Peso + " kg";
        }
    }
}
