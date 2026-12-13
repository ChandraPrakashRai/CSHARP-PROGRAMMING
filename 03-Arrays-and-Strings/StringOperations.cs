using System;
class StringOperations
{
    static void Main()
    {
        string text = "Learn C Sharp";
        Console.WriteLine(text.ToUpper());
        Console.WriteLine(text.ToLower());
        Console.WriteLine($"Length: {text.Length}");
        Console.WriteLine(string.Join(" | ", text.Split(' ')));
    }
}