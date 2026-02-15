using Microsoft.Playwright;
using Core.Configuration;

namespace Core.WebDriver;

public class BrowserFactory
{
    private readonly BrowserSettings _settings;

    public BrowserFactory(BrowserSettings settings)
    {
        _settings = settings;
    }

    public async Task<IBrowser> CreateBrowserAsync(IPlaywright playwright)
    {
        var launchOptions = new BrowserTypeLaunchOptions
        {
            Headless = _settings.Headless,
            SlowMo = _settings.SlowMo,
            Timeout = _settings.Timeout,
            Args = new[] { "--start-maximized" }
        };

        return _settings.Browser.ToLower() switch
        {
            "chromium" => await playwright.Chromium.LaunchAsync(launchOptions),
            "firefox" => await playwright.Firefox.LaunchAsync(launchOptions),
            "webkit" => await playwright.Webkit.LaunchAsync(launchOptions),
            _ => throw new ArgumentException($"Unsupported browser: {_settings.Browser}")
        };
    }

    public async Task<IBrowserContext> CreateContextAsync(IBrowser browser, bool enableTracing = false)
    {
        var contextOptions = new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize
            {
                Width = _settings.ViewportWidth,
                Height = _settings.ViewportHeight
            },
            AcceptDownloads = _settings.AcceptDownloads,
            IgnoreHTTPSErrors = _settings.IgnoreHTTPSErrors
        };

        var context = await browser.NewContextAsync(contextOptions);

        if (enableTracing)
        {
            await context.Tracing.StartAsync(new TracingStartOptions
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });
        }

        return context;
    }

    public async Task<IPage> CreatePageAsync(IBrowserContext context)
    {
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(_settings.Timeout);
        return page;
    }
}