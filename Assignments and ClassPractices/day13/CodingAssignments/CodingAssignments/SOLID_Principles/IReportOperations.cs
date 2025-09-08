namespace CodingAssignments.SOLID_Principles
{
    // Interface for generating a report
    public interface IReportGeneratorISP
    {
        string GenerateReport(string data);
    }

    // Interface for saving a report
    public interface IReportSaverISP
    {
        void SaveReport(string reportContent, string path);
    }
}