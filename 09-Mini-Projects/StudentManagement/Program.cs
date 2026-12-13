using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int RollNumber { get; set; }
    public string Name { get; set; } = "";
}

class Program
{
    static readonly List<Student> students = new List<Student>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n1. Add student  2. List students  3. Search  4. Exit");
            Console.Write("Choose: ");
            switch (Console.ReadLine())
            {
                case "1": AddStudent(); break;
                case "2": ListStudents(); break;
                case "3": SearchStudent(); break;
                case "4": return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    static void AddStudent()
    {
        Console.Write("Roll number: ");
        if (!int.TryParse(Console.ReadLine(), out int roll))
        {
            Console.WriteLine("Invalid roll number.");
            return;
        }
        if (students.Any(s => s.RollNumber == roll))
        {
            Console.WriteLine("Roll number already exists.");
            return;
        }
        Console.Write("Name: ");
        string name = Console.ReadLine() ?? "";
        students.Add(new Student { RollNumber = roll, Name = name });
        Console.WriteLine("Student added.");
    }

    static void ListStudents()
    {
        if (students.Count == 0) { Console.WriteLine("No students found."); return; }
        foreach (Student student in students)
            Console.WriteLine($"{student.RollNumber} - {student.Name}");
    }

    static void SearchStudent()
    {
        Console.Write("Enter roll number: ");
        if (!int.TryParse(Console.ReadLine(), out int roll))
        {
            Console.WriteLine("Invalid roll number.");
            return;
        }
        Student? student = students.FirstOrDefault(s => s.RollNumber == roll);
        Console.WriteLine(student == null ? "Student not found." : $"{student.RollNumber} - {student.Name}");
    }
}