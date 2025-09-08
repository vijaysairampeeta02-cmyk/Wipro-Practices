using System;

class LightBulb
{
    public void On() => Console.WriteLine("Bulb On");
}

class Switch
{
    private LightBulb bulb = new LightBulb();
    public void TurnOn() => bulb.On();
}

class Program
{
    static void Main()
    {
        Switch sw = new Switch();
        sw.TurnOn();
    }
}

