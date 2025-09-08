/// <summary>
/// Singleton class for logging.
/// </summary>
namespace ReportingSystem.Patterns 
{
    public class Logger
    {
        private static Logger _instance;

        private Logger() { }

        /// <summary>
        /// Gets the single instance of the Logger class.
        /// </summary>
        public static Logger Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Logger();
                }
                return _instance;
            }
        }

        /// <summary>
        /// Logs a message.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public void Log(string message)
        {
            // Logic to log message
        }
    }



}
