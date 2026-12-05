using System;

namespace Chapter03Workshop
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Write("Score (0-100): ");
int score = int.Parse(Console.ReadLine()!);
string grade;

if (score >= 80)
{
    grade = "A";
}
else if (score >= 70)
{
    grade = "B";
}
else if (score >= 60)
{
    grade = "C";
}
else if (score >= 50)
{
    grade = "D";
}
else
{
    grade = "F";
}
Console.WriteLine($"Grade: {grade}");
        }
    }
}
