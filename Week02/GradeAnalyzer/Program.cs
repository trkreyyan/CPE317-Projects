using System;

namespace GradeAnalyzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("How many students? ");
            int numberOfStudents = Convert.ToInt32(Console.ReadLine());

            double total = 0;

            for (int i = 1; i <= numberOfStudents; i++)
            {
                Console.Write("Enter grade for student " + i + ": ");
                double grade = Convert.ToDouble(Console.ReadLine());
                total += grade;
            }

            double average = total / numberOfStudents;
            Console.WriteLine("Average = " + average);
            Console.ReadKey();
        }
    }
}