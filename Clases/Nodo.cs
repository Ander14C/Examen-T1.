using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Nodo
    {
        public Caja Dato;
        public Nodo Siguiente;

        public Nodo(Caja dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}
