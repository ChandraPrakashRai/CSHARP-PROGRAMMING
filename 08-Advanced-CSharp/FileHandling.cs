using System;
using System.IO;
class FileHandling
{
    static void Main()
    {
        string path = "sample.txt";
        File.WriteAllText(path, "Learning file handling in C#.");
        Console.WriteLine(File.ReadAllText(path));
    }
}