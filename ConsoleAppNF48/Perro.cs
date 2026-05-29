using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppNF48
{
    public class Perro : Animal
    {
        public Perro(string nombre, int edad, string raza): base(nombre, edad, "canino")
        {
            this.raza = raza;
        }

        // Sobrescribiendo el método virtual del padre
        public override void HacerSonido()
        {
            Console.WriteLine($"{nombre} dice: ¡Guau! ¡Guau!");
        }

        // Sobrescribiendo para mostrar la información completa, accediendo a los datos protegidos
        public override void MostrarInformacion()
        {
            // Podemos usar 'nombre' y 'edad' directamente porque son 'protected' en el padre
            Console.WriteLine($"[{especie}] - Nombre: {nombre} | Edad: {edad} años | Raza: {raza}");
        }
    }
}
