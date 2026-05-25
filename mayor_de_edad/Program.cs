using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mayor_de_edad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Por favor ingrese su edad: ");
            
            int edad = int.Parse(Console.ReadLine());

            if (edad >= 18) 
            {
                Console.Write("eres mayor de edad, puedes pasar");
            }
            else
            {
                Console.WriteLine("eres menor de edad,vayase para su casa");
            }
        }    
    }
}
