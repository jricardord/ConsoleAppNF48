using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppNF48
{
    public class Gato : Animal
    {
        private bool _esIndependiente;
        public Gato(string nombre, int edad, bool esIndependiente) : base (nombre, edad, "Felino")
        {
            _esIndependiente = esIndependiente;
        }

        // Sobrescribiendo el método virtual
        public override void HacerSonido()
        {
            Console.WriteLine($"{nombre} dice: ¡Miau! ¡Miau!");
        }

        public override void MostrarInformacion()
        {
            string personalidad = _esIndependiente ? "Sí" : "No";
            Console.WriteLine($"[{especie}] - Nombre: {nombre} | Edad: {edad} años | ¿Es independiente?: {personalidad}");
        }
    }
}
