using Serilog;
using Serilog.Events;
using Core.Configuration;

namespace Core.Utilities;

public static class Logger
{
    private static bool _isInitialized;

    public static void Initialize()
    {
        if (_isInitialized)
            return;

        var settings = ConfigurationManager.Instance.GetSettings();
        var logPath = Path.Combine(settings.Reporting.ReportPath, "logs", "test-execution-.log");

        Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console(
                restrictedToMinimumLevel: LogEventLevel.Information,
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                logPath,
                rollingInterval: RollingInterval.Day,
                outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {Message:lj}{NewLine}{Exception}",
                retainedFileCountLimit: 30)
            .CreateLogger();

        _isInitialized = true;
        Info("Logger initialized successfully");
    }

    public static void Debug(string message)
    {
        EnsureInitialized();
        Log.Debug(message);
    }

    public static void Info(string message)
    {
        EnsureInitialized();
        Log.Information(message);
    }

    public static void Warning(string message)
    {
        EnsureInitialized();
        Log.Warning(message);
    }

    public static void Error(string message)
    {
        EnsureInitialized();
        Log.Error(message);
    }

    public static void Error(string message, Exception exception)
    {
        EnsureInitialized();
        Log.Error(exception, message);
    }

    public static void Fatal(string message)
    {
        EnsureInitialized();
        Log.Fatal(message);
    }

    public static void Fatal(string message, Exception exception)
    {
        EnsureInitialized();
        Log.Fatal(exception, message);
    }

    private static void EnsureInitialized()
    {
        if (!_isInitialized)
        {
            Initialize();
        }
    }

    public static void Close()
    {
        Log.CloseAndFlush();
    }
}