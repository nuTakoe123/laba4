using System;

abstract class Animal
{
    protected string _name;

    public Animal(string name)
    {
        _name = name;
    }

    public virtual void MakeSound()
    {
        Console.WriteLine("Some animal sound");
    }

    public void Eat()
    {
        Console.WriteLine("Eating...");
    }
}

class Mammal : Animal
{
    private int _gestationPeriod;

    public Mammal(string name, int gestationPeriod) : base(name)
    {
        _gestationPeriod = gestationPeriod;
    }

    public override void MakeSound()
    {
        Console.WriteLine("Mammal sound");
    }

    public void GiveBirth()
    {
        Console.WriteLine("Giving birth to live young");
    }
}

class Dog : Mammal
{
    public string Breed;

    public Dog(string name, int gestationPeriod, string breed)
        : base(name, gestationPeriod)
    {
        Breed = breed;
    }

    public override void MakeSound()
    {
        Console.WriteLine("Woof!");
    }

    public void Fetch()
    {
        Console.WriteLine("Fetching the stick");
    }
}

class Program
{
    private static void Main(string[] args)
    {
        Animal a = new Dog("Бобик", 63, "Овчарка");

        a.MakeSound();                 // Woof!
        ((Mammal)a).GiveBirth();       // Giving birth to live young
    }
}