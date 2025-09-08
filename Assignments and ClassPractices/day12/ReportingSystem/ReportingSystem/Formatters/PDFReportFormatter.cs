/// <summary>
/// Class for formatting reports as PDF.
/// </summary>
public class PDFReportFormatter : IReportFormatter
{
    /// <summary>
    /// Formats the report content as PDF.
    /// </summary>
    /// <param name="reportContent">The content of the report.</param>
    /// <returns>Formatted PDF report content.</returns>
    public string Format(string reportContent)
    {
        // Logic to format report as PDF
        return "PDF Formatted: " + reportContent;
    }
}
