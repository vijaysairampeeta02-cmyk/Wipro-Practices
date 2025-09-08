using System;

namespace ReportingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            // Example usage of the ReportService with PDF formatting
            IReportFormatter pdfFormatter = new PDFReportFormatter();
            ReportService reportService = new ReportService(pdfFormatter);
            reportService.CreateAndSaveReport();

            Console.WriteLine("Report created and saved successfully.");
        }
    }
}
