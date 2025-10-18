using System;
class Program
{
    static void Main()
    {
        Console.Write("Enter day: ");
        int day = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter month: ");
        int month = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter year: ");
        int year = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Today's date : {day} , {month} , {year}");
        Console.WriteLine($"Today's date : {day} / {month} / {year}");
        Console.WriteLine($"Today's date : {day} {month} - {year}");
    }
}

