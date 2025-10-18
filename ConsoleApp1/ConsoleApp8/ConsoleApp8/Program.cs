using System;
class Program
{
    static void Main()
    {
        Console.Write("Principal: ");
        double p = double.Parse(Console.ReadLine()!);
        Console.Write("Rate (% per year): ");
        double r = double.Parse(Console.ReadLine()!);
        Console.Write("Time (years): ");
        double t = double.Parse(Console.ReadLine()!);
        double simpleInterest = (p * r * t) / 100.0;
        Console.WriteLine("Simple Interest: " + simpleInterest);
    }
}

