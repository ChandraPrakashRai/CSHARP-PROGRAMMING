using System;
class LoopsExample
{
    static void Main()
    {
        for (int i = 1; i <= 5; i++) Console.WriteLine($"For: {i}");
        int count = 1;
        while (count <= 3) { Console.WriteLine($"While: {count}"); count++; }
    }
}