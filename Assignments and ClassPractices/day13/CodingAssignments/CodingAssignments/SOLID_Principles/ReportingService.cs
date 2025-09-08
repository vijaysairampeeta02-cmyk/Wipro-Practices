namespace CodingAssignments.SOLID_Principles
{
    // High-level module depending on abstractions
    public class ReportingService
    {
        private readonly IGenerator _generator;
        private readonly ISender _sender;

        public ReportingService(IGenerator generator, ISender sender)
        {
            _generator = generator;
            _sender = sender;
        }

        public void GenerateAndSendReport(string data)
        {
            var report = _generator.Generate(data);
            _sender.Send(report);
        }
    }
}