using System;

namespace Chapter03Workshop
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Write("Score (0-100): ");
            int score = int.Parse(Console.ReadLine()!);

            if (score >= 50)
        {
            Console.WriteLine("Pass");
        }
            else
        {
            Console.WriteLine("Fail");
        }
        }
    }
}
