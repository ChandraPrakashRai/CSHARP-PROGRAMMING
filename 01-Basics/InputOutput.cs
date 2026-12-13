using System;
class InputOutput
{
    static void Main()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine() ?? "";
        Console.WriteLine($"Welcome, {name}!");
    }
}