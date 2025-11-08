using System;
using Assignment_Creational_Patterns_Program;

namespace Assignment_Creational_Patterns_Program
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SINGLETON PATTERN DEMONSTRATION ===\n");
            Console.WriteLine("Demonstrating Singleton Pattern with EventLogger and SettingsManager\n");

            // === EventLogger Singleton Demo ===
            Console.WriteLine("--- EventLogger Singleton ---");
            
            // Get the first instance of EventLogger
            var logger1 = EventLogger.Instance;
            logger1.LogEvent("Application started");
            logger1.LogEvent("User logged in");

            // Get another "instance" - it's actually the same instance
            var logger2 = EventLogger.Instance;
            logger2.LogEvent("Data loaded successfully");

            // Verify both references point to the same instance
            Console.WriteLine($"\nAre logger1 and logger2 the same instance? {ReferenceEquals(logger1, logger2)}");
            Console.WriteLine($"Total log entries: {logger1.GetLogCount()}\n");

            // === SettingsManager Singleton Demo ===
            Console.WriteLine("\n--- SettingsManager Singleton ---");
            
            // Get the first instance of SettingsManager
            var settings1 = SettingsManager.Instance;
            settings1.DisplaySettings();

            // Modify settings through first instance
            settings1.SetSetting("Theme", "Dark");
            settings1.SetSetting("Language", "English");

            // Get another "instance" - it's actually the same instance
            var settings2 = SettingsManager.Instance;
            
            // Verify both references point to the same instance
            Console.WriteLine($"Are settings1 and settings2 the same instance? {ReferenceEquals(settings1, settings2)}");
            
            // Display settings from second reference to prove they share state
            settings2.DisplaySettings();

            // === Demonstrate shared state ===
            Console.WriteLine("--- Demonstrating Shared State ---");
            logger2.LogEvent("Settings were modified");
            logger1.LogEvent("Application closing");
            
            Console.WriteLine($"\nFinal log count (accessed via logger1): {logger1.GetLogCount()}");
            Console.WriteLine($"Final log count (accessed via logger2): {logger2.GetLogCount()}");

            Console.WriteLine("\n=== END OF DEMONSTRATION ===");
            Console.WriteLine("\nKey Points of Singleton Pattern:");
            Console.WriteLine("1. Only ONE instance exists throughout the application");
            Console.WriteLine("2. Global point of access via Instance property");
            Console.WriteLine("3. Thread-safe implementation using Lazy<T>");
            Console.WriteLine("4. Private constructor prevents external instantiation");
            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}