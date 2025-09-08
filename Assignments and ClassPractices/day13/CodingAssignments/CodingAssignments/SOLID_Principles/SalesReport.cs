namespace CodingAssignments.SOLID_Principles
{
    // Derived class for a sales report
    public class SalesReport : Report
    {
        public override string Generate()
        {
            return "Generating Sales Report.";
        }
    }
}