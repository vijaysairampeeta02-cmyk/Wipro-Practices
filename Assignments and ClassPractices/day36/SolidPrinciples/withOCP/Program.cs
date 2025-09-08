using System;

interface IShape
{
    double GetArea();
}

class Circle : IShape
{
    public double GetArea() => 3.14 * 2 * 2;
}

class Square : IShape
{
    public double GetArea() => 4 * 4;
}

class Program
{
    static void Main()
    {
        IShape shape = new Circle();
        Console.WriteLine(shape.GetArea());
    }
}

