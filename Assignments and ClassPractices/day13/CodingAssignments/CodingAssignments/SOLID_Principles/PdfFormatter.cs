namespace CodingAssignments.SOLID_Principles
{
    // Concrete implementation for PDF formatting
    public class PdfFormatter : IReportFormatter
    {
        public void Format(string report)
        {
            Console.WriteLine($"Formatting report as PDF: {report}");
        }
    }
}