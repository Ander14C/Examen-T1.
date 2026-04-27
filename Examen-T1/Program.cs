using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Examen_T1
{
    public class Program
    {
        static void Main(string[] args)
        {
            Pila pila = new Pila();
            Lista pesadas = new Lista();
            Lista livianas = new Lista();

            string opcion;

            do
            {
                Console.WriteLine("\n=== MENU ===");
                Console.WriteLine("1. Registrar caja");
                Console.WriteLine("2. Procesar cajas");
                Console.WriteLine("3. Mostrar pesadas");
                Console.WriteLine("4. Mostrar livianas");
                Console.WriteLine("5. Buscar caja");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("\n=== REGISTRO ===");

                        Console.Write("Código: ");
                        string codigo = Console.ReadLine();

                        Console.Write("Descripción: ");
                        string descripcion = Console.ReadLine();

                        Console.Write("Peso: ");
                        double peso = double.Parse(Console.ReadLine());

                        Caja c = new Caja();
                        c.Codigo = codigo;
                        c.Descripcion = descripcion;
                        c.Peso = peso;

                        pila.Apilar(c);

                        Console.WriteLine("Caja registrada.");
                        break;

                    case "2":
                        while (!pila.EstaVacia())
                        {
                            Caja x = pila.Desapilar();

                            if (x.Peso > 50)
                                pesadas.Agregar(x);
                            else
                                livianas.Agregar(x);
                        }

                        Console.WriteLine("Cajas procesadas.");
                        break;

                    case "3":
                        Console.WriteLine("\n=== PESADAS ===");
                        pesadas.Mostrar();
                        break;

                    case "4":
                        Console.WriteLine("\n=== LIVIANAS ===");
                        livianas.Mostrar();
                        break;

                    case "5":
                        Console.Write("Ingrese código: ");
                        string cod = Console.ReadLine();

                        Caja encontrada = pesadas.Buscar(cod);

                        if (encontrada == null)
                            encontrada = livianas.Buscar(cod);

                        if (encontrada != null)
                            Console.WriteLine("Encontrada: " + encontrada);
                        else
                            Console.WriteLine("No existe la caja.");
                        break;

                    case "0":
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcion != "0");
        }
    }
}
