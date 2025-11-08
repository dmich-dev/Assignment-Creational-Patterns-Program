using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Creational_Patterns_Program
{
    /// <summary>
    /// EventLogger - Singleton Pattern Implementation
    /// Ensures only one instance of the logger exists throughout the application
    /// </summary>
    public sealed class EventLogger
    {
        // Private static instance (lazy initialization with thread safety)
        private static readonly Lazy<EventLogger> _instance = 
            new Lazy<EventLogger>(() => new EventLogger());

        // Private list to store log entries
        private readonly List<string> _logEntries;

        // Private constructor prevents external instantiation
        private EventLogger()
        {
            _logEntries = new List<string>();
            Console.WriteLine("EventLogger instance created.");
        }

        // Public static property to access the single instance
        public static EventLogger Instance => _instance.Value;

        // Method to log an event
        public void LogEvent(string message)
        {
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            _logEntries.Add(logEntry);
            Console.WriteLine(logEntry);
        }

        // Method to get all log entries
        public IReadOnlyList<string> GetAllLogs()
        {
            return _logEntries.AsReadOnly();
        }

        // Method to clear all logs
        public void ClearLogs()
        {
            _logEntries.Clear();
            Console.WriteLine("All logs cleared.");
        }

        // Method to get log count
        public int GetLogCount()
        {
            return _logEntries.Count;
        }
    }
}


