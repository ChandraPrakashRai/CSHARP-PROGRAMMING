using System;
using System.Collections.Generic;
class ListAndDictionary
{
    static void Main()
    {
        List<string> skills = new List<string> { "C#", "SQL" };
        skills.Add("ASP.NET Core");
        Dictionary<int, string> students = new Dictionary<int, string>
        {
            [101] = "Aman", [102] = "Riya"
        };
        foreach (string skill in skills) Console.WriteLine(skill);
        foreach (var student in students) Console.WriteLine($"{student.Key}: {student.Value}");
    }
}