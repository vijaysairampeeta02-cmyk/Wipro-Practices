using ReportingSystem.Services;

namespace ReportingSystem.Services
{
    public class ReportService
    {
        private readonly IReportFormatter _reportFormatter;

        public ReportService(IReportFormatter reportFormatter)
        {
            _reportFormatter = reportFormatter;
        }

        public void CreateAndSaveReport()
        {
            var generator = new ReportGenerator();
            var reportContent = generator.GenerateReport();
            var formattedReport = _reportFormatter.Format(reportContent);
            var saver = new ReportSaver();
            saver.SaveReport(formattedReport);
        }
    }
}
