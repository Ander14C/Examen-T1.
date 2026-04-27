using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Lista
    {
        private Nodo inicio;
        private Nodo fin;

        public Lista()
        {
            inicio = null;
            fin = null;
        }

        public bool Vacia()
        {
            if (inicio == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Agregar(Caja dato)
        {
            Nodo nuevo = new Nodo(dato);

            if (inicio == null)
            {
                inicio = fin = nuevo;
            }
            else
            {
                fin.Siguiente = nuevo;
                fin = nuevo;
            }
        }

        public void Mostrar()
        {
            if (inicio == null)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            Nodo aux = inicio;

            while (aux != null)
            {
                Console.WriteLine(aux.Dato);
                aux = aux.Siguiente;
            }
        }

        public Caja Buscar(string codigo)
        {
            Nodo aux = inicio;

            while (aux != null)
            {
                if (aux.Dato.Codigo == codigo)
                {
                    return aux.Dato;
                }

                aux = aux.Siguiente;
            }

            return null;
        }
    }
}
