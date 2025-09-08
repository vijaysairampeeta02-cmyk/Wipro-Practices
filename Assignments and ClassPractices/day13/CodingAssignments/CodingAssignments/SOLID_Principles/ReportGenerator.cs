namespace CodingAssignments.SOLID_Principles
{
    // Generates the report content
    public class ReportGenerator
    {
        public string GenerateReport(string data)
        {
            Console.WriteLine("Report generated.");
            return $"Report Content: {data}";
        }
    }
}