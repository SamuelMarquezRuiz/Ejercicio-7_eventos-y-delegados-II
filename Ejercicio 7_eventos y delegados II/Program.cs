using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_7_eventos_y_delegados_II
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string opcion = "";
            bool continuar = true;
            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=== Selecciona el ejercicio a ejecutar ===");
                Console.WriteLine("1 - Ejercicio 1");
                Console.WriteLine("2 - Ejercicio 2");
                Console.WriteLine("3 - Ejercicio 3");
                Console.WriteLine("4 - Ejercicio 4");
                Console.WriteLine("5 - Ejercicio 5");
                Console.WriteLine("6 - Ejercicio 6");
                Console.WriteLine("0 - Salir");
                Console.Write("Opción: ");

                string opciones = Console.ReadLine();
                Console.Clear();

                switch (opciones)
                {
                    case "1":
                        Ejercicio1.Ejecutar();
                        break;
                    case "2":
                        Ejercicio2.Ejecutar();
                        break;
                    case "3":
                        Ejercicio3.Ejecutar();
                        break;
                    case "4":
                        Ejercicio4.Ejecutar();
                        break;
                    case "5":
                        Ejercicio5.Ejecutar();
                        break;
                    case "6":
                        Ejercicio6.Ejecutar();
                        break;
                    case "0":
                        continuar = false;
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
                if (continuar)
                {
                    Console.WriteLine("\nEjecución terminada. Presiona una tecla para volver al menú...");
                    Console.ReadKey();
                }
            }
        }
    }
}
