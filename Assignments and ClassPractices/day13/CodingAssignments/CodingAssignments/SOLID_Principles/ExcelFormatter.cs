namespace CodingAssignments.SOLID_Principles
{
    // Concrete implementation for Excel formatting
    public class ExcelFormatter : IReportFormatter
    {
        public void Format(string report)
        {
            Console.WriteLine($"Formatting report as Excel: {report}");
        }
    }
}