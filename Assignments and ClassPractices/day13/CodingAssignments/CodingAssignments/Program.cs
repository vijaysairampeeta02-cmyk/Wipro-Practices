using CodingAssignments.Design_Patterns;
using CodingAssignments.SOLID_Principles;
using System;

// Main entry point of the application
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- SOLID Principles Demonstration ---");

        // 1. Single Responsibility Principle (SRP)
        Console.WriteLine("\n1. SRP Demonstration:");
        var reportGenerator = new ReportGenerator();
        var reportSaver = new ReportSaver();
        string myReport = reportGenerator.GenerateReport("Weekly Sales Data");
        reportSaver.SaveReportToFile(myReport, "WeeklyReport.txt");

        // 2. Open/Closed Principle (OCP)
        Console.WriteLine("\n2. OCP Demonstration:");
        IReportFormatter pdfFormatter = new PdfFormatter();
        IReportFormatter excelFormatter = new ExcelFormatter();
        pdfFormatter.Format(myReport);
        excelFormatter.Format(myReport);

        // 3. Liskov Substitution Principle (LSP)
        Console.WriteLine("\n3. LSP Demonstration:");
        Report salesReport = new SalesReport();
        Report performanceReport = new PerformanceReport();
        Console.WriteLine(salesReport.Generate());
        Console.WriteLine(performanceReport.Generate());

        // 4. & 5. ISP and DIP are demonstrated through design and are not typically 'runnable' on their own.
        // Their benefit is in the clean structure and decoupling, which we have implemented.
        Console.WriteLine("\n4. ISP & 5. DIP are demonstrated in the code's structure.");

        Console.WriteLine("\n\n--- Design Patterns Demonstration ---");

        // Singleton Pattern
        Console.WriteLine("\nSingleton Pattern Demonstration:");
        Logger.Instance.Log("Application has started.");

        // Accessing the logger from another part of the app
        DoSomeWork();

        Logger.Instance.Log("Application is closing.");

        Console.WriteLine("\nCheck the 'application.log' file in the project's bin/Debug folder.");
    }

    static void DoSomeWork()
    {
        // No matter where we get the instance, it's the same one.
        Logger.Instance.Log("Executing a task in the DoSomeWork method.");
    }
}