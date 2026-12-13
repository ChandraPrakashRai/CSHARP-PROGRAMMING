using System;
class TryCatchExample
{
    static void Main()
    {
        try
        {
            Console.Write("Enter an integer: ");
            int number = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Number: {number}");
        }
        catch (FormatException) { Console.WriteLine("Please enter a valid integer."); }
        finally { Console.WriteLine("Program completed."); }
    }
}