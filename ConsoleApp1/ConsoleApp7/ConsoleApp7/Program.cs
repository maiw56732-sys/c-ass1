using System;
class Program
{
    static void Main()
    {
        Console.Write("First: ");
        string a = Console.ReadLine()!;
        Console.Write("Second: ");
        string b = Console.ReadLine()!;
        string combined = a + " " + b;
        Console.WriteLine(combined);
    }
}
