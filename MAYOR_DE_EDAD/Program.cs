using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAYOR_DE_EDAD
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Por favor, ingrese su edad:");
            int edad = int.Parse(Console.ReadLine());

            if (edad >= 18) 
            {
                Console.Write("Eres mayor de edad c: puedes pasar.");
            }
            else
            {
                Console.Write("Eres menor de edad, no puedes pasar :c");
            }

        }
    }
}
