namespace Core.Configuration;
public class TestSettings
{
    public BrowserSettings BrowserSettings { get; set; } = new();
    public ExecutionSettings ExecutionSettings { get; set; } = new();
    public EnvironmentSettings Environment { get; set; } = new();
    public ReportingSettings Reporting { get; set; } = new();
    public DatabaseSettings DatabaseSettings { get; set; } = new();
}

public class BrowserSettings
{
    public string Browser { get; set; } = "chromium";
    public bool Headless { get; set; } = false;
    public int SlowMo { get; set; } = 0;
    public int Timeout { get; set; } = 30000;
    public int ViewportWidth { get; set; } = 1920;
    public int ViewportHeight { get; set; } = 1080;
    public bool AcceptDownloads { get; set; } = true;
    public bool IgnoreHTTPSErrors { get; set; } = true;
}

public class ExecutionSettings
{
    public int ParallelThreads { get; set; } = 4;
    public int MaxRetries { get; set; } = 1;
    public bool CaptureScreenshotOnFailure { get; set; } = true;
    public bool CaptureTrace { get; set; } = true;
    public bool VideoRecording { get; set; } = false;
    public int ImplicitWait { get; set; } = 10000;
}

public class EnvironmentSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiBaseUrl { get; set; } = string.Empty;
    public string Name { get; set; } = "Development";
    public Dictionary<string, string> Credentials { get; set; } = new();
}

public class ReportingSettings
{
    public string ReportPath { get; set; } = "./TestResults/";
    public string ReportName { get; set; } = "TestExecutionReport";
    public bool AttachScreenshots { get; set; } = true;
    public bool AttachApiLogs { get; set; } = true;
    public bool AttachTraces { get; set; } = true;
}

public class DatabaseSettings
{
    public string Provider { get; set; } = "SqlServer";
    public string ConnectionString { get; set; } = string.Empty;
    public int CommandTimeout { get; set; } = 30;
    public bool EnableLogging { get; set; } = true;
    public bool EnableRetry { get; set; } = true;
    public int MaxRetryAttempts { get; set; } = 3;
    public int RetryDelayMilliseconds { get; set; } = 1000;
}