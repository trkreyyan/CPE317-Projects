using System;

namespace PowerCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("How many devices? ");
            int deviceCount = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= deviceCount; i++)
            {
                Console.WriteLine("\n--- Device " + i + " ---");
                Console.Write("Enter Voltage (V): ");
                double voltage = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Current (A): ");
                double current = Convert.ToDouble(Console.ReadLine());

                double power = voltage * current;
                Console.Write("Power = " + power + " W -> ");

                if (power < 100)
                {
                    Console.WriteLine("Low");
                }
                else if (power <= 500)
                {
                    Console.WriteLine("Medium");
                }
                else
                {
                    Console.WriteLine("High");
                }
            }

            Console.ReadKey();
        }
    }
}