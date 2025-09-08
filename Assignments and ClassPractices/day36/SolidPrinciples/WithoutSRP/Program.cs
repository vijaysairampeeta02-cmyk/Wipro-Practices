using System;

class Report
{
    public void Create() => Console.WriteLine("Creating Report");
    public void SaveToFile() => Console.WriteLine("Saving to File");
}

class Program
{
    static void Main()
    {
        Report report = new Report();
        report.Create();
        report.SaveToFile();
    }
}

