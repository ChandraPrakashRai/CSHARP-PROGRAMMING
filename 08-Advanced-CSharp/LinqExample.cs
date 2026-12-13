using System;
using System.Collections.Generic;
using System.Linq;
class LinqExample
{
    static void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
        var squaresOfEvens = numbers.Where(n => n % 2 == 0).Select(n => n * n);
        foreach (int number in squaresOfEvens) Console.WriteLine(number);
    }
}