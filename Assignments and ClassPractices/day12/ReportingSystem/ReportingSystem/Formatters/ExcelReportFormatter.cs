/// <summary>
/// Class for formatting reports as Excel.
/// </summary>
public class ExcelReportFormatter : IReportFormatter
{
    /// <summary>
    /// Formats the report content as Excel.
    /// </summary>
    /// <param name="reportContent">The content of the report.</param>
    /// <returns>Formatted Excel report content.</returns>
    public string Format(string reportContent)
    {
        // Logic to format report as Excel
        return "Excel Formatted: " + reportContent;
    }
}
