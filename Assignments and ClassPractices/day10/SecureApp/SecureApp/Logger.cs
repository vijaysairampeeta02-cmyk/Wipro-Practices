using System;
using System.IO;

public class Logger
{
    private readonly string logFilePath = "log.txt";

    public void LogError(string message)
    {
        File.AppendAllText(logFilePath, $"{DateTime.Now}: ERROR - {message}\n");
    }

    public void LogInfo(string message)
    {
        File.AppendAllText(logFilePath, $"{DateTime.Now}: INFO - {message}\n");
    }
}
