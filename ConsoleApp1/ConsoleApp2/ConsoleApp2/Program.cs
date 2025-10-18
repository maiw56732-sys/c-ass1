using System;
class Program
{
    static void Main()
    {
        string s = "12a34";
        try
        {
            int x = int.Parse(s);
            Console.WriteLine(x);
        }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.GetType().Name + " - " + e.Message);
        }
    }
}
