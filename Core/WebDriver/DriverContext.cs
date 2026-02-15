using Microsoft.Playwright;
using Reqnroll;

namespace Core.WebDriver;

public class DriverContext
{
    private readonly ScenarioContext _scenarioContext;
    private const string PlaywrightKey = "Playwright";
    private const string BrowserKey = "Browser";
    private const string BrowserContextKey = "BrowserContext";
    private const string PageKey = "Page";
    private const string TracePathKey = "TracePath";

    public DriverContext(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    public IPlaywright Playwright
    {
        get => _scenarioContext.Get<IPlaywright>(PlaywrightKey);
        set => _scenarioContext.Set(value, PlaywrightKey);
    }

    public IBrowser Browser
    {
        get => _scenarioContext.Get<IBrowser>(BrowserKey);
        set => _scenarioContext.Set(value, BrowserKey);
    }

    public IBrowserContext BrowserContext
    {
        get => _scenarioContext.Get<IBrowserContext>(BrowserContextKey);
        set => _scenarioContext.Set(value, BrowserContextKey);
    }

    public IPage Page
    {
        get => _scenarioContext.Get<IPage>(PageKey);
        set => _scenarioContext.Set(value, PageKey);
    }

    public string TracePath
    {
        get => _scenarioContext.ContainsKey(TracePathKey) ? _scenarioContext.Get<string>(TracePathKey) : string.Empty;
        set => _scenarioContext.Set(value, TracePathKey);
    }

    public bool IsInitialized()
    {
        return _scenarioContext.ContainsKey(PlaywrightKey) &&
               _scenarioContext.ContainsKey(BrowserKey) &&
               _scenarioContext.ContainsKey(BrowserContextKey) &&
               _scenarioContext.ContainsKey(PageKey);
    }

    public async Task CleanupAsync()
    {
        try
        {
            if (_scenarioContext.ContainsKey(PageKey))
            {
                var page = _scenarioContext.Get<IPage>(PageKey);
                await page.CloseAsync();
                _scenarioContext.Remove(PageKey);
            }

            if (_scenarioContext.ContainsKey(BrowserContextKey))
            {
                var context = _scenarioContext.Get<IBrowserContext>(BrowserContextKey);
                await context.CloseAsync();
                _scenarioContext.Remove(BrowserContextKey);
            }

            if (_scenarioContext.ContainsKey(BrowserKey))
            {
                var browser = _scenarioContext.Get<IBrowser>(BrowserKey);
                await browser.CloseAsync();
                _scenarioContext.Remove(BrowserKey);
            }

            if (_scenarioContext.ContainsKey(PlaywrightKey))
            {
                var playwright = _scenarioContext.Get<IPlaywright>(PlaywrightKey);
                playwright.Dispose();
                _scenarioContext.Remove(PlaywrightKey);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during cleanup: {ex.Message}");
        }
    }
}