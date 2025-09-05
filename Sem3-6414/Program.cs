using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem3_6414
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //que lea e imprima los nombres , edad y estatura
            //de un alumno y determine su año de nacimiento

            //ENTRADA(declarar variables)
            string nombres;   // a-z 1-9 $"!$#!
            int edad;               // 18
            float estatura;        // 1.80
            int anio;
            //float:  12341.123456789
            //double: 123.123456789123456789
            //decimal: 12454.123456789123456789123456789123456789

            //PROCESO (logica)
            Console.WriteLine("ingrese sus nombres: ");
            nombres =  Console.ReadLine();//leer lineas en la consola
            Console.Beep(800,700);//sonido
            Console.WriteLine("ingrese su edad: ");
            edad =int.Parse(Console.ReadLine());//leer lineas en la consola
            Console.Beep(1000, 900);//sonido
            Console.WriteLine("ingrese su estatura: ");
            estatura = float.Parse(Console.ReadLine());
            Console.Beep(1300, 1100);//sonido
            anio = 2025 -edad; // anio = 2025 - 30
            //SALIDA (imprimir los resultados)
            Console.WriteLine("Bienvenido!!!!");
            Console.WriteLine(nombres +" tu edad es:"+edad+" años");
            Console.WriteLine("y tu año de nacimiento es"+anio);
        }
    }
}
