using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppNF48
{
    class Program
    {
        static void Main(string[] args)
        {
            Perro miPerro = new Perro("Firulais", 5, "Pastor Alemán");
            Gato miGato = new Gato("Michi", 3, true);

            // Almacenamos los animales en una lista del tipo padre 'Animal'
            List<Animal> listaAnimales = new List<Animal>
            {
                miPerro,
                miGato
            };

            Console.WriteLine("=== INFORMACIÓN Y SONIDOS DE LOS ANIMALES ===");
            Console.WriteLine("---------------------------------------------");

            // Recorremos la lista aplicando Polimorfismo
            foreach (Animal animal in listaAnimales)
            {
                animal.MostrarInformacion();
                animal.HacerSonido();
                Console.WriteLine("---------------------------------------------");
            }

            // Evita que la consola de .NET Framework se cierre inmediatamente
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
