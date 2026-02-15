using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;
using Core.Configuration;

namespace Core.Reporting;

public class ExtentReportManager
{
    private static readonly Lazy<ExtentReportManager> _instance =
        new(() => new ExtentReportManager());

    private ExtentReports? _extent;
    private readonly TestSettings _settings;
    private readonly ThreadLocal<ExtentTest> _test = new();
    private readonly ThreadLocal<ExtentTest> _scenario = new();
    private string? _reportPath;

    public static ExtentReportManager Instance => _instance.Value;

    private ExtentReportManager()
    {
        _settings = ConfigurationManager.Instance.GetSettings();
    }

    public void InitializeReport()
    {
        var reportFileName = $"{_settings.Reporting.ReportName}_{DateTime.Now:yyyyMMdd_HHmmss}.html";
        var absoluteReportDir = Path.GetFullPath(_settings.Reporting.ReportPath);

        _reportPath = Path.Combine(absoluteReportDir, reportFileName);

        Directory.CreateDirectory(absoluteReportDir);

        var htmlReporter = new ExtentSparkReporter(_reportPath);

        htmlReporter.Config.DocumentTitle = "Test Automation Report";
        htmlReporter.Config.ReportName = "Test Execution Results";
        htmlReporter.Config.Theme = Theme.Dark;
        htmlReporter.Config.Encoding = "UTF-8";

        _extent = new ExtentReports();
        _extent.AttachReporter(htmlReporter);

        _extent.AddSystemInfo("Environment", _settings.Environment.Name);
        _extent.AddSystemInfo("Base URL", _settings.Environment.BaseUrl);
        _extent.AddSystemInfo("API Base URL", _settings.Environment.ApiBaseUrl);
        _extent.AddSystemInfo("Browser", _settings.BrowserSettings.Browser);
        _extent.AddSystemInfo("Headless", _settings.BrowserSettings.Headless.ToString());
        _extent.AddSystemInfo("Operating System", Environment.OSVersion.ToString());
        _extent.AddSystemInfo("User", Environment.UserName);
        _extent.AddSystemInfo("Execution Date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
    }

    public void CreateTest(string testName, string description = "")
    {
        if (_extent == null)
            throw new InvalidOperationException("Extent report not initialized. Call InitializeReport first.");

        _test.Value = _extent.CreateTest(testName, description);
    }

    public void SetCurrentTest(ExtentTest test)
    {
        _test.Value = test;
    }

    public void CreateScenario(string scenarioName, string description = "")
    {
        if (_test.Value == null)
            throw new InvalidOperationException("Test not created. Call CreateTest first.");

        _scenario.Value = _test.Value.CreateNode(scenarioName, description);
    }

    public void LogInfo(string message)
    {
        GetCurrentTest()?.Info(message);
    }

    public void LogPass(string message)
    {
        GetCurrentTest()?.Pass(message);
    }

    public void LogFail(string message)
    {
        GetCurrentTest()?.Fail(message);
    }

    public void LogWarning(string message)
    {
        GetCurrentTest()?.Warning(message);
    }

    public void LogSkip(string message)
    {
        GetCurrentTest()?.Skip(message);
    }

    public void LogException(Exception exception)
    {
        GetCurrentTest()?.Fail(exception);
    }

    public void AttachScreenshot(string screenshotPath, string title = "Screenshot")
    {
        if (File.Exists(screenshotPath))
        {
            GetCurrentTest()?.AddScreenCaptureFromPath(screenshotPath, title);
        }
    }

    public void AttachApiDetails(string requestDetails, string responseDetails)
    {
        var details = $"<details><summary><b>API Request</b></summary><pre>{requestDetails}</pre></details>" +
                     $"<details><summary><b>API Response</b></summary><pre>{responseDetails}</pre></details>";

        GetCurrentTest()?.Info(details);
    }

    public void AttachTrace(string tracePath)
    {
        if (File.Exists(tracePath))
        {
            GetCurrentTest()?.Info($"<a href='{tracePath}' target='_blank'>View Playwright Trace</a>");
        }
    }

    public void AssignCategory(params string[] categories)
    {
        GetCurrentTest()?.AssignCategory(categories);
    }

    public void AssignAuthor(string author)
    {
        GetCurrentTest()?.AssignAuthor(author);
    }

    public void AssignDevice(string device)
    {
        GetCurrentTest()?.AssignDevice(device);
    }

    public void FlushReport()
    {
        _extent?.Flush();
    }

    private ExtentTest? GetCurrentTest()
    {
        return _scenario.Value ?? _test.Value;
    }

    public ExtentTest? GetTest() => _test.Value;

    public ExtentTest? GetScenario() => _scenario.Value;
}