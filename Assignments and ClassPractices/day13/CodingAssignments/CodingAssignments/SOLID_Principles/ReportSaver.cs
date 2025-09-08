namespace CodingAssignments.SOLID_Principles
{
    // Saves the report to a file
    public class ReportSaver
    {
        public void SaveReportToFile(string report, string filePath)
        {
            File.WriteAllText(filePath, report);
            Console.WriteLine($"Report saved to {filePath}");
        }
    }
}