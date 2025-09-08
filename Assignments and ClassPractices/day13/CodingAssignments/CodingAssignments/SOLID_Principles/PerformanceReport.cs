namespace CodingAssignments.SOLID_Principles
{
    // Derived class for a performance report
    public class PerformanceReport : Report
    {
        public override string Generate()
        {
            return "Generating Performance Report.";
        }
    }
}