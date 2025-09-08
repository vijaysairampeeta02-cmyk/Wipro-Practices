using System;

class Bird { }

class FlyingBird : Bird
{
    public void Fly() => Console.WriteLine("Flying");
}

class Penguin : Bird
{
    public void Swim() => Console.WriteLine("Swimming");
}

class Program
{
    static void Main()
    {
        FlyingBird fb = new FlyingBird();
        fb.Fly();

        Penguin p = new Penguin();
        p.Swim();
    }
}

