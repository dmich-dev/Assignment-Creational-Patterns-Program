# Singleton Pattern Implementation

## Overview
This project demonstrates the **Singleton Pattern**, a creational design pattern that ensures a class has only one instance and provides a global point of access to it.

## Implementations

### 1. EventLogger (Singleton)
**Purpose**: Centralized logging system for the entire application

**Key Features**:
- Only one logger instance exists throughout the application lifetime
- Thread-safe implementation using `Lazy<T>`
- Logs events with timestamps
- Stores and retrieves log history

**Usage**:
```csharp
var logger = EventLogger.Instance;
logger.LogEvent("User logged in");
logger.LogEvent("Data loaded successfully");
int count = logger.GetLogCount();
```

### 2. SettingsManager (Singleton)
**Purpose**: Centralized configuration management for the entire application

**Key Features**:
- Only one settings manager instance exists
- Thread-safe implementation using `Lazy<T>`
- Stores key-value pairs for application settings
- Supports CRUD operations on settings

**Usage**:
```csharp
var settings = SettingsManager.Instance;
settings.SetSetting("Theme", "Dark");
string theme = settings.GetSetting("Theme");
settings.DisplaySettings();
```

## Singleton Pattern Key Characteristics

### 1. **Private Constructor**
Prevents external instantiation:
```csharp
private EventLogger()
{
    _logEntries = new List<string>();
}
```

### 2. **Static Instance**
Holds the single instance:
```csharp
private static readonly Lazy<EventLogger> _instance = 
    new Lazy<EventLogger>(() => new EventLogger());
```

### 3. **Public Access Point**
Provides global access:
```csharp
public static EventLogger Instance => _instance.Value;
```

### 4. **Thread Safety**
Uses `Lazy<T>` for thread-safe lazy initialization

## Benefits
? **Controlled Access**: Only one instance exists
? **Global Access Point**: Easy to access from anywhere in the application
? **Lazy Initialization**: Instance created only when first accessed
? **Thread-Safe**: Multiple threads can safely access the singleton
? **Resource Conservation**: Saves memory by having only one instance

## When to Use Singleton
- Logging systems
- Configuration/Settings managers
- Database connection pools
- Cache managers
- Print spoolers
- Device drivers (hardware interfaces)

## When NOT to Use Singleton
- When you need multiple instances
- When testing is difficult due to global state
- When it creates tight coupling
- When subclassing is needed

## Running the Demo
Simply run the application to see:
1. Creation of singleton instances
2. Verification that multiple references point to the same instance
3. Shared state between references
4. Practical usage of EventLogger and SettingsManager

## Technical Details
- **Framework**: .NET 8.0
- **Language**: C# 12.0
- **Thread Safety**: Implemented using `Lazy<T>`
- **Pattern Type**: Creational Design Pattern
