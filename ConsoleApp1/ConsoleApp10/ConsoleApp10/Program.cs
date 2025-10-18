using System;
class Program
{
    static void Main()
    {
        Console.Write("Enter temperature: ");
        double temp = Convert.ToDouble(Console.ReadLine());
        string result = temp < 10 ? "Just Cold" : temp > 30 ? "Just Hot" : "Just Good";
        Console.WriteLine(result);
    }
}
