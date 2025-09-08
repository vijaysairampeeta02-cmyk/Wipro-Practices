using System;

class Report
{
    public void Create() => Console.WriteLine("Creating Report");
}

class FileSaver
{
    public void Save() => Console.WriteLine("Saving to File");
}

class Program
{
    static void Main()
    {
        Report report = new Report();
        FileSaver saver = new FileSaver();

        report.Create();
        saver.Save();
    }
}

