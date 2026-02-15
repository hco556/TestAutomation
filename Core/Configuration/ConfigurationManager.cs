using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace Core.Configuration;

public class ConfigurationManager
{
    private static readonly Lazy<ConfigurationManager> _instance =
        new(() => new ConfigurationManager());

    private readonly IConfiguration _configuration;
    private readonly TestSettings _testSettings;

    public static ConfigurationManager Instance => _instance.Value;

    private ConfigurationManager()
    {
        var environment = Environment.GetEnvironmentVariable("TEST_ENVIRONMENT") ?? "Development";

        var configPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var configDirectory = FindConfigDirectory(configPath);

        _configuration = new ConfigurationBuilder()
            .SetBasePath(configDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables(prefix: "TEST_")
            .Build();

        _testSettings = new TestSettings();
        _configuration.Bind(_testSettings);

        OverrideWithEnvironmentVariables();
    }

    public TestSettings GetSettings() => _testSettings;

    private string FindConfigDirectory(string? startPath)
    {
        var currentPath = startPath ?? Directory.GetCurrentDirectory();

        while (!string.IsNullOrEmpty(currentPath))
        {
            var configPath = Path.Combine(currentPath, "config");
            if (Directory.Exists(configPath))
                return configPath;

            var parentPath = Directory.GetParent(currentPath)?.FullName;
            if (parentPath == currentPath)
                break;

            currentPath = parentPath;
        }
        return Directory.GetCurrentDirectory();
    }

    private void OverrideWithEnvironmentVariables()
    {
        if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TEST_BROWSER")))
            _testSettings.BrowserSettings.Browser = Environment.GetEnvironmentVariable("TEST_BROWSER")!;

        if (bool.TryParse(Environment.GetEnvironmentVariable("TEST_HEADLESS"), out var headless))
            _testSettings.BrowserSettings.Headless = headless;

        if (int.TryParse(Environment.GetEnvironmentVariable("TEST_PARALLEL_THREADS"), out var threads))
            _testSettings.ExecutionSettings.ParallelThreads = threads;

        if (bool.TryParse(Environment.GetEnvironmentVariable("TEST_CAPTURE_TRACE"), out var trace))
            _testSettings.ExecutionSettings.CaptureTrace = trace;

        if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TEST_BASE_URL")))
            _testSettings.Environment.BaseUrl = Environment.GetEnvironmentVariable("TEST_BASE_URL")!;

        if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TEST_API_BASE_URL")))
            _testSettings.Environment.ApiBaseUrl = Environment.GetEnvironmentVariable("TEST_API_BASE_URL")!;
    }

    public T GetSection<T>(string sectionName) where T : new()
    {
        var section = new T();
        _configuration.GetSection(sectionName).Bind(section);
        return section;
    }

    public string GetValue(string key, string defaultValue = "")
    {
        return _configuration[key] ?? defaultValue;
    }
}