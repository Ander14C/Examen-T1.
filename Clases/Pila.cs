using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Pila
    {
        private Nodo cima;

        public void Apilar(Caja c)
        {
            Nodo nuevo = new Nodo(c);
            nuevo.Siguiente = cima;
            cima = nuevo;
        }

        public Caja Desapilar()
        {
            if (cima == null)
                return null;

            Caja dato = cima.Dato;
            cima = cima.Siguiente;
            return dato;
        }

        public bool EstaVacia()
        {
            return cima == null;
        }

        public void Mostrar()
        {
            if (cima == null)
            {
                Console.WriteLine("La pila está vacía.");
                return;
            }

            Nodo aux = cima;

            while (aux != null)
            {
                Console.WriteLine(aux.Dato);
                aux = aux.Siguiente;
            }
        }
    }
}
