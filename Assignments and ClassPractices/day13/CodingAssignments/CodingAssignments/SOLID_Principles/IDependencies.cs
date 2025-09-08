namespace CodingAssignments.SOLID_Principles
{
    // Abstraction for report generation
    public interface IGenerator
    {
        string Generate(string data);
    }

    // Abstraction for report sending
    public interface ISender
    {
        void Send(string report);
    }
}