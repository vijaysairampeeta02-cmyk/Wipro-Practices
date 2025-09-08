namespace CodingAssignments.Design_Patterns
{
    // Logger class implemented as a Singleton
    public sealed class Logger
    {
        private static readonly Logger _instance = new Logger();

        // Private constructor ensures no other instances can be created
        private Logger() { }

        public static Logger Instance => _instance;

        public void Log(string message)
        {
            // Appends to a log file with a timestamp
            string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            Console.WriteLine(logMessage);
            File.AppendAllText("application.log", logMessage + Environment.NewLine);
        }
    }
}