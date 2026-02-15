using AventStack.ExtentReports;
using Core.Reporting;
using Core.Utilities;
using Core.WebDriver;
using NUnit.Framework;
using Reqnroll;

// This enables parallel execution across different Feature files
[assembly: Parallelizable(ParallelScope.Fixtures)]
// The number of threads is set here; however, CLI --workers usually overrides this
[assembly: LevelOfParallelism(4)]

namespace Tests.Hooks;

[Binding]
public class TestHooks
{
    private readonly ScenarioContext _scenarioContext;
    private PlaywrightDriverManager? _driverManager;
    private DriverContext? _driverContext;

    public TestHooks(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        Logger.Initialize();
        Logger.Info("========================================");
        Logger.Info("Test Execution Started");
        Logger.Info("========================================");

        ExtentReportManager.Instance.InitializeReport();
    }

    [BeforeScenario(Order = 100)]
    public async Task BeforeScenario()
    {
        var scenarioName = _scenarioContext.ScenarioInfo.Title;
        var tags = string.Join(", ", _scenarioContext.ScenarioInfo.Tags);

        Logger.Info($"Starting Scenario: {scenarioName}");

        if (!string.IsNullOrEmpty(tags))
        {
            Logger.Info($"Tags: {tags}");
        }

        // Create test in Extent Report
        ExtentReportManager.Instance.CreateTest(scenarioName,
            _scenarioContext.ScenarioInfo.Description ?? string.Empty);

        _scenarioContext["ExtentTest"] = ExtentReportManager.Instance.GetTest();

        // Add tags as categories
        if (_scenarioContext.ScenarioInfo.Tags.Length > 0)
        {
            ExtentReportManager.Instance.AssignCategory(_scenarioContext.ScenarioInfo.Tags);
        }

        // Initialize driver only for UI tests
        if (_scenarioContext.ScenarioInfo.Tags.Contains("UI") || _scenarioContext.ScenarioInfo.Tags.Contains("ui"))
        {
            Logger.Info("Initializing Playwright driver for UI test");
            _driverContext = new DriverContext(_scenarioContext);
            _driverManager = new PlaywrightDriverManager(_driverContext);
            await _driverManager.InitializeDriverAsync();

            ExtentReportManager.Instance.LogInfo("Browser initialized successfully");
        }
    }

    [BeforeStep]
    public void BeforeStep()
    {
        // Ensure we're working with the correct test instance
        if (_scenarioContext.ContainsKey("ExtentTest"))
        {
            var test = _scenarioContext["ExtentTest"] as ExtentTest;
            if (test != null)
            {
                ExtentReportManager.Instance.SetCurrentTest(test);
            }
        }

        var stepType = _scenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();
        var stepText = _scenarioContext.StepContext.StepInfo.Text;
        var fullStepText = $"<b>{stepType}</b> {stepText}";

        // Check if step has a binding (step definition)
        var hasBinding = _scenarioContext.StepContext.StepInfo.BindingMatch != null;

        if (!hasBinding)
        {
            // Step has no definition - mark as skipped immediately
            ExtentReportManager.Instance.LogSkip($"{fullStepText} - No step definition found");
            Logger.Warning($"Step has no definition: {stepType} {stepText}");
        }
    }

    [AfterStep]
    public void AfterStep()
    {
        // Ensure we're working with the correct test instance
        if (_scenarioContext.ContainsKey("ExtentTest"))
        {
            var test = _scenarioContext["ExtentTest"] as ExtentTest;
            if (test != null)
            {
                ExtentReportManager.Instance.SetCurrentTest(test);
            }
        }

        var stepType = _scenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();
        var stepText = _scenarioContext.StepContext.StepInfo.Text;
        var fullStepText = $"<b>{stepType}</b> {stepText}";

        // Check if step has a binding (only log if it has one, since BeforeStep handles undefined)
        var hasBinding = _scenarioContext.StepContext.StepInfo.BindingMatch != null;

        if (hasBinding)
        {
            if (_scenarioContext.TestError != null)
            {
                // Step failed
                ExtentReportManager.Instance.LogFail(fullStepText);
                ExtentReportManager.Instance.LogException(_scenarioContext.TestError);

                // Capture screenshot for UI tests on step failure
                if (_driverManager != null)
                {
                    try
                    {
                        var screenshotPath = ReportHelper.CaptureScreenshotOnFailure(
                            _driverManager,
                            $"{_scenarioContext.ScenarioInfo.Title}_Step_{DateTime.Now:HHmmss}").GetAwaiter().GetResult();

                        if (!string.IsNullOrEmpty(screenshotPath))
                        {
                            ExtentReportManager.Instance.AttachScreenshot(screenshotPath, "Step Failed");
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Warning($"Failed to capture screenshot: {ex.Message}");
                    }
                }
            }
            else
            {
                // Step passed
                ExtentReportManager.Instance.LogPass(fullStepText);
            }
        }
    }

    [AfterScenario(Order = 200)]
    public async Task AfterScenario()
    {
        var scenarioName = _scenarioContext.ScenarioInfo.Title;

        // Check scenario execution status
        var executionStatus = _scenarioContext.ScenarioExecutionStatus;

        if (executionStatus == ScenarioExecutionStatus.TestError)
        {
            Logger.Error($"Scenario Failed: {scenarioName}");
            Logger.Error($"Error: {_scenarioContext.TestError.Message}");
            Logger.Error($"Stack Trace: {_scenarioContext.TestError.StackTrace}");

            ExtentReportManager.Instance.LogFail($"Test Failed: {_scenarioContext.TestError.Message}");
            ExtentReportManager.Instance.LogException(_scenarioContext.TestError);

            // Capture screenshot on failure for UI tests
            if (_driverManager != null)
            {
                try
                {
                    var screenshotPath = await ReportHelper.CaptureScreenshotOnFailure(_driverManager, scenarioName);

                    if (!string.IsNullOrEmpty(screenshotPath))
                    {
                        _scenarioContext["ScreenshotPath"] = screenshotPath;
                        ExtentReportManager.Instance.AttachScreenshot(screenshotPath, "Test Failed");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Warning($"Failed to capture screenshot: {ex.Message}");
                }
            }
        }
        else if (executionStatus == ScenarioExecutionStatus.UndefinedStep ||
                 executionStatus == ScenarioExecutionStatus.StepDefinitionPending)
        {
            Logger.Warning($"Scenario has undefined or pending steps: {scenarioName}");
            ExtentReportManager.Instance.LogSkip("Scenario incomplete - contains undefined or pending steps");
        }
        else if (executionStatus == ScenarioExecutionStatus.OK)
        {
            Logger.Info($"Scenario Passed: {scenarioName}");
            ExtentReportManager.Instance.LogPass("Test Passed Successfully");
        }

        // Cleanup driver
        if (_driverManager != null)
        {
            Logger.Info("Closing Playwright driver");
            await _driverManager.QuitDriverAsync();
        }

        Logger.Info($"Scenario Completed: {scenarioName}");
        Logger.Info("----------------------------------------");
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        ExtentReportManager.Instance.FlushReport();

        Logger.Info("========================================");
        Logger.Info("Test Execution Completed");
        Logger.Info("========================================");
        Logger.Close();
    }
}