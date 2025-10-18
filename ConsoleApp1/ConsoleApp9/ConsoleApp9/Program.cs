using System;
class Program
{
    static void Main()
    {
        Console.Write("Enter weight in kilograms: ");
        double weight = Convert.ToDouble(Console.ReadLine());
        Console.Write("Enter height in meters: ");
        double height = Convert.ToDouble(Console.ReadLine());
        double bmi = weight / (height * height);
        Console.WriteLine("BMI = " + bmi);
    }
}
