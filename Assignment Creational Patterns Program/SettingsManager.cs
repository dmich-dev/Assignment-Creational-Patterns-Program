using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Creational_Patterns_Program
{
    /// <summary>
    /// SettingsManager - Singleton Pattern Implementation
    /// Manages application settings with a single shared instance
    /// </summary>
    public sealed class SettingsManager
    {
        // Private static instance (lazy initialization with thread safety)
        private static readonly Lazy<SettingsManager> _instance = 
            new Lazy<SettingsManager>(() => new SettingsManager());

        // Private dictionary to store settings
        private readonly Dictionary<string, string> _settings;

        // Private constructor prevents external instantiation
        private SettingsManager()
        {
            _settings = new Dictionary<string, string>();
            // Initialize with some default settings
            _settings["AppName"] = "Creational Patterns Demo";
            _settings["Version"] = "1.0.0";
            _settings["Theme"] = "Light";
            Console.WriteLine("SettingsManager instance created with default settings.");
        }

        // Public static property to access the single instance
        public static SettingsManager Instance => _instance.Value;

        // Method to get a setting value
        public string? GetSetting(string key)
        {
            if (_settings.TryGetValue(key, out string? value))
            {
                return value;
            }
            return null;
        }

        // Method to set a setting value
        public void SetSetting(string key, string value)
        {
            if (_settings.ContainsKey(key))
            {
                _settings[key] = value;
                Console.WriteLine($"Setting updated: {key} = {value}");
            }
            else
            {
                _settings.Add(key, value);
                Console.WriteLine($"Setting added: {key} = {value}");
            }
        }

        // Method to get all settings
        public IReadOnlyDictionary<string, string> GetAllSettings()
        {
            return _settings;
        }

        // Method to remove a setting
        public bool RemoveSetting(string key)
        {
            if (_settings.Remove(key))
            {
                Console.WriteLine($"Setting removed: {key}");
                return true;
            }
            return false;
        }

        // Method to display all settings
        public void DisplaySettings()
        {
            Console.WriteLine("\n--- Current Settings ---");
            foreach (var setting in _settings)
            {
                Console.WriteLine($"{setting.Key}: {setting.Value}");
            }
            Console.WriteLine("------------------------\n");
        }
    }
}
