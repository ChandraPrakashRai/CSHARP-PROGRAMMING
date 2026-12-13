using System;
class Student
{
    public string Name { get; set; } = "";
    public int RollNumber { get; set; }
    public void Display() => Console.WriteLine($"Name: {Name}, Roll: {RollNumber}");
}
class ClassesAndObjects
{
    static void Main()
    {
        Student student = new Student { Name = "Aman", RollNumber = 101 };
        student.Display();
    }
}