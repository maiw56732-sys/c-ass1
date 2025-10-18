using System;
class Program
{
    static void Main()
    {
        Console.Write("Enter a string: ");
        string s = Console.ReadLine()!;
        Console.Write("Start index: ");
        int start = int.Parse(Console.ReadLine()!);
        Console.Write("Length: ");
        int len = int.Parse(Console.ReadLine()!);
        string sub = s.Substring(start, len);
        Console.WriteLine(sub);
    }
}
