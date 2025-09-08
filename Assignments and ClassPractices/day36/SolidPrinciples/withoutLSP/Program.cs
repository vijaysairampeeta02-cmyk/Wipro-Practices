using System;

class Bird
{
    public virtual void Fly() => Console.WriteLine("Flying");
}

class Penguin : Bird
{
    public override void Fly() => throw new Exception("Can't fly");
}

class Program
{
    static void Main()
    {
        Bird b = new Penguin();
        b.Fly();  // crash
    }
}

