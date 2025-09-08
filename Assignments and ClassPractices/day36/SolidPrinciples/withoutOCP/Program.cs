using System;

class Shape
{
    public string Type;
}

class AreaCalculator
{
    public double GetArea(Shape shape)
    {
        if (shape.Type == "Circle") return 3.14 * 2 * 2;
        if (shape.Type == "Square") return 4 * 4;
        return 0;
    }
}

class Program
{
    static void Main()
    {
        Shape shape = new Shape { Type = "Circle" };
        AreaCalculator calc = new AreaCalculator();
        Console.WriteLine(calc.GetArea(shape));
    }
}

