using System;

namespace MyApp // Note: actual namespace depends on the project name.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] dias = new int[10];
            double suma = 0;
            int TemperaturaMayor = 0;
            int TemperaturaMenor = 0;


            for (int i = 0; i < dias.Length; i++)
            {
                Console.WriteLine($"Ingrese la temperatura del dia {i + 1}: ");
                dias[i] = int.Parse(Console.ReadLine()!);
                suma += dias[i];
            }

            double promedio = suma / dias.Length;
            TemperaturaMayor = dias.Max();
            TemperaturaMenor = dias.Min();

            
            Console.WriteLine("Promedio: " + promedio);
            Console.WriteLine("Dia mas caluroso: " + TemperaturaMayor);
            Console.WriteLine("Dia mas frio: " + TemperaturaMenor);
        }
    }
}