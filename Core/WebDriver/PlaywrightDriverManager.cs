using Core.Configuration;
using Microsoft.Playwright;

namespace Core.WebDriver;

public class PlaywrightDriverManager
{
    private readonly TestSettings _settings;
    private readonly BrowserFactory _browserFactory;
    private readonly DriverContext _driverContext;

    public PlaywrightDriverManager(DriverContext driverContext)
    {
        _driverContext = driverContext;
        _settings = ConfigurationManager.Instance.GetSettings();
        _browserFactory = new BrowserFactory(_settings.BrowserSettings);
    }

    public async Task InitializeDriverAsync()
    {
        try
        {
            Utilities.Logger.Info("Initializing Playwright driver...");

            _driverContext.Playwright = await Playwright.CreateAsync();
            Utilities.Logger.Debug("Playwright instance created");

            _driverContext.Browser = await _browserFactory.CreateBrowserAsync(_driverContext.Playwright);
            Utilities.Logger.Debug($"Browser created: {_settings.BrowserSettings.Browser}");

            var enableTracing = _settings.ExecutionSettings.CaptureTrace;
            _driverContext.BrowserContext = await _browserFactory.CreateContextAsync(
                _driverContext.Browser,
                enableTracing);
            Utilities.Logger.Debug("Browser context created");

            _driverContext.Page = await _browserFactory.CreatePageAsync(_driverContext.BrowserContext);
            Utilities.Logger.Debug("Page created");

            if (enableTracing)
            {
                var tracePath = Path.Combine(
                    _settings.Reporting.ReportPath,
                    "traces",
                    $"trace_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid()}.zip");

                Directory.CreateDirectory(Path.GetDirectoryName(tracePath)!);
                _driverContext.TracePath = tracePath;
                Utilities.Logger.Debug($"Tracing enabled: {tracePath}");
            }

            try
            {
                var page = _driverContext.Page;
                Utilities.Logger.Info($"Playwright driver initialized successfully. Browser: {_settings.BrowserSettings.Browser}, Headless: {_settings.BrowserSettings.Headless}");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Driver initialization verification failed: {ex.Message}", ex);
            }
        }
        catch (Exception ex)
        {
            Utilities.Logger.Error($"Failed to initialize Playwright driver: {ex.Message}");
            Utilities.Logger.Error($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }

    public async Task<string> CaptureScreenshotAsync(string screenshotName)
    {
        try
        {
            var screenshotPath = Path.Combine(
                _settings.Reporting.ReportPath,
                "screenshots",
                $"{screenshotName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");

            Directory.CreateDirectory(Path.GetDirectoryName(screenshotPath)!);

            await _driverContext.Page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = screenshotPath,
                FullPage = true
            });

            Core.Utilities.Logger.Info($"Screenshot captured: {screenshotPath}");
            return screenshotPath;
        }
        catch (Exception ex)
        {
            Core.Utilities.Logger.Error($"Failed to capture screenshot: {ex.Message}");
            return string.Empty;
        }
    }

    public async Task<string> StopTracingAsync()
    {
        try
        {
            if (!string.IsNullOrEmpty(_driverContext.TracePath))
            {
                await _driverContext.BrowserContext.Tracing.StopAsync(new TracingStopOptions
                {
                    Path = _driverContext.TracePath
                });

                Core.Utilities.Logger.Info($"Trace saved: {_driverContext.TracePath}");
                return _driverContext.TracePath;
            }
        }
        catch (Exception ex)
        {
            Core.Utilities.Logger.Error($"Failed to stop tracing: {ex.Message}");
        }

        return string.Empty;
    }

    public async Task QuitDriverAsync()
    {
        try
        {
            Core.Utilities.Logger.Info("Closing Playwright driver...");

            if (_settings.ExecutionSettings.CaptureTrace &&
                !string.IsNullOrEmpty(_driverContext.TracePath))
            {
                await StopTracingAsync();
            }

            await _driverContext.CleanupAsync();
            Core.Utilities.Logger.Info("Playwright driver closed successfully");
        }
        catch (Exception ex)
        {
            Core.Utilities.Logger.Error($"Error while closing driver: {ex.Message}");
        }
    }

    public async Task NavigateToUrlAsync(string url)
    {
        Core.Utilities.Logger.Info($"Navigating to: {url}");
        await _driverContext.Page.GotoAsync(url, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle
        });
    }
}