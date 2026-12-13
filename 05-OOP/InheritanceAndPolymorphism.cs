using System;
class Animal { public virtual void MakeSound() => Console.WriteLine("Animal sound"); }
class Dog : Animal { public override void MakeSound() => Console.WriteLine("Bark"); }
class InheritanceAndPolymorphism
{
    static void Main()
    {
        Animal animal = new Dog();
        animal.MakeSound();
    }
}