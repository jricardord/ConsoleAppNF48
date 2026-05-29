using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppNF48
{
    public class Animal
    {
        public string raza { get; set; }
        protected string nombre;
        protected int edad;
        protected string especie;

        // Constructor de la clase padre
        public Animal(string nombre, int edad, string especie)
        {
            this.nombre = nombre;
            this.edad = edad;
            this.especie = especie;
        }

        // Método virtual: permite que las clases hijas cambien su comportamiento (Override)
        public virtual void HacerSonido()
        {
            Console.WriteLine("Este animal hace un sonido genérico.");
        }

        // Método regular para mostrar la información base
        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"Especie: {especie} | Nombre: {nombre} | Edad: {edad} años");
        }
    }
}
