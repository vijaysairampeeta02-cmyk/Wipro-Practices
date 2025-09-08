using System;

interface IDevice
{
    void On();
}

class LightBulb : IDevice
{
    public void On() => Console.WriteLine("Bulb On");
}

class Switch
{
    private IDevice device;

    public Switch(IDevice d) => device = d;

    public void TurnOn() => device.On();
}

class Program
{
    static void Main()
    {
        IDevice bulb = new LightBulb();
        Switch sw = new Switch(bulb);
        sw.TurnOn();
    }
}
