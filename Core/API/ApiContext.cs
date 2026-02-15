using Microsoft.Playwright;

namespace Core.API;

public class ApiContext
{
    private static readonly ThreadLocal<IPlaywright> _playwright = new();
    private static readonly ThreadLocal<IAPIRequestContext> _apiRequestContext = new();
    private static readonly ThreadLocal<IAPIResponse> _lastResponse = new();

    public static IPlaywright Playwright
    {
        get => _playwright.Value ?? throw new InvalidOperationException("Playwright not initialized for API");
        set => _playwright.Value = value;
    }

    public static IAPIRequestContext APIRequestContext
    {
        get => _apiRequestContext.Value ?? throw new InvalidOperationException("API Request Context not initialized");
        set => _apiRequestContext.Value = value;
    }

    public static IAPIResponse? LastResponse
    {
        get => _lastResponse.Value;
        set => _lastResponse.Value = value;
    }

    public static bool IsInitialized()
    {
        return _playwright.Value != null && _apiRequestContext.Value != null;
    }

    public static async Task CleanupAsync()
    {
        try
        {
            if (_apiRequestContext.Value != null)
            {
                await _apiRequestContext.Value.DisposeAsync();
                _apiRequestContext.Value = null!;
            }

            if (_playwright.Value != null)
            {
                _playwright.Value.Dispose();
                _playwright.Value = null!;
            }

            _lastResponse.Value = null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during API cleanup: {ex.Message}");
        }
    }
}