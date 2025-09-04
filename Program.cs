//Se ingresa por teclado un valor entero, mostrar una leyenda que indique si el número es positivo, 
//nulo o negativo.

using System;

namespace valor_entero
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese un numero entero (positivo o negativo): ");
            int num = int.Parse(Console.ReadLine());

            if (num > 0)
            {
                Console.WriteLine("El numero es positivo");
            }
            else if (num < 0)
            {
                Console.WriteLine("El numero es negativo");
            }
            else
            {
                Console.WriteLine("El numero es nulo");
            }

            Console.ReadKey();
        }
    }
}
