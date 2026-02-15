using Core.Configuration;
using Microsoft.Playwright;
using Newtonsoft.Json;

namespace Core.API;

public class ApiClient : IAsyncDisposable
{
    private readonly IPlaywright _playwright;
    private readonly IAPIRequestContext _apiContext;
    private readonly TestSettings _settings;
    private IAPIResponse? _lastResponse;
    private ApiRequestDetails? _lastRequest;

    public ApiClient(string? baseUrl = null)
    {
        _settings = Configuration.ConfigurationManager.Instance.GetSettings();
        _playwright = Playwright.CreateAsync().GetAwaiter().GetResult();

        var options = new APIRequestNewContextOptions
        {
            BaseURL = baseUrl ?? _settings.Environment.ApiBaseUrl,
            IgnoreHTTPSErrors = true,
            ExtraHTTPHeaders = new Dictionary<string, string>
            {
                ["Accept"] = "application/json",
                ["Content-Type"] = "application/json"
            }
        };

        _apiContext = _playwright.APIRequest.NewContextAsync(options).GetAwaiter().GetResult();
    }

    public async Task<IAPIResponse> GetAsync(string endpoint, APIRequestContextOptions? options = null)
    {
        LogRequest("GET", BuildFullUrl(endpoint), options);
        _lastResponse = await _apiContext.GetAsync(BuildFullUrl(endpoint), options);
        await LogResponseAsync("GET", BuildFullUrl(endpoint));
        return _lastResponse;
    }

    public async Task<IAPIResponse> PostAsync(string endpoint, APIRequestContextOptions? options = null)
    {
        LogRequest("POST", BuildFullUrl(endpoint), options);
        _lastResponse = await _apiContext.PostAsync(BuildFullUrl(endpoint), options);
        await LogResponseAsync("POST", BuildFullUrl(endpoint));
        return _lastResponse;
    }

    public async Task<IAPIResponse> PutAsync(string endpoint, APIRequestContextOptions? options = null)
    {
        LogRequest("PUT", BuildFullUrl(endpoint), options);
        _lastResponse = await _apiContext.PutAsync(BuildFullUrl(endpoint), options);
        await LogResponseAsync("PUT", BuildFullUrl(endpoint));
        return _lastResponse;
    }

    public async Task<IAPIResponse> PatchAsync(string endpoint, APIRequestContextOptions? options = null)
    {
        LogRequest("PATCH", BuildFullUrl(endpoint), options);
        _lastResponse = await _apiContext.PatchAsync(BuildFullUrl(endpoint), options);
        await LogResponseAsync("PATCH", BuildFullUrl(endpoint));
        return _lastResponse;
    }

    public async Task<IAPIResponse> DeleteAsync(string endpoint, APIRequestContextOptions? options = null)
    {
        LogRequest("DELETE", BuildFullUrl(endpoint), options);
        _lastResponse = await _apiContext.DeleteAsync(BuildFullUrl(endpoint), options);
        await LogResponseAsync("DELETE", BuildFullUrl(endpoint));
        return _lastResponse;
    }

    public async Task<string> GetRequestDetailsAsync()
    {
        if (_lastRequest == null)
            return "No request made yet";

        var details = new
        {
            Method = _lastRequest.Method,
            Endpoint = _lastRequest.Endpoint,
            Headers = _lastRequest.Headers,
            QueryParams = _lastRequest.QueryParams,
            Body = _lastRequest.Body
        };

        return JsonConvert.SerializeObject(details, Formatting.Indented);
    }

    public async Task<string> GetResponseDetailsAsync()
    {
        if (_lastResponse == null)
            return "No response received yet";

        var body = await _lastResponse.TextAsync();

        var details = new
        {
            StatusCode = _lastResponse.Status,
            StatusText = _lastResponse.StatusText,
            Headers = _lastResponse.Headers,
            Body = body,
            IsOk = _lastResponse.Ok
        };

        return JsonConvert.SerializeObject(details, Formatting.Indented);
    }

    public IAPIResponse? GetLastResponse() => _lastResponse;

    public void SetDefaultHeader(string name, string value)
    {
        Utilities.Logger.Warning("Default headers must be set during ApiClient initialization. Consider recreating the client.");
    }

    private void LogRequest(string method, string endpoint, APIRequestContextOptions? options)
    {
        _lastRequest = new ApiRequestDetails
        {
            Method = method,
            Endpoint = endpoint,
            Headers = options?.Headers as Dictionary<string, string> ?? new Dictionary<string, string>(),
            QueryParams = options?.Params as Dictionary<string, object> ?? new Dictionary<string, object>(),
            Body = options?.Data?.ToString() ?? options?.DataObject ?? string.Empty
        };

        Utilities.Logger.Info($"API Request: {method} {endpoint}");
        Utilities.Logger.Debug($"Request Headers: {JsonConvert.SerializeObject(_lastRequest.Headers)}");

        if (_lastRequest.Body != null && !string.IsNullOrEmpty(_lastRequest.Body.ToString()))
        {
            Utilities.Logger.Debug($"Request Body: {JsonConvert.SerializeObject(_lastRequest.Body, Formatting.Indented)}");
        }
    }

    private async Task LogResponseAsync(string method, string endpoint)
    {
        if (_lastResponse == null) return;

        var body = await _lastResponse.TextAsync();
        Utilities.Logger.Info($"API Response: {method} {endpoint} - Status: {_lastResponse.Status}");
        Utilities.Logger.Debug($"Response Headers: {JsonConvert.SerializeObject(_lastResponse.Headers)}");
        Utilities.Logger.Debug($"Response Body: {body}");
    }

    private string BuildFullUrl(string endpoint)
    {
        var baseUrl = _settings.Environment.ApiBaseUrl ?? string.Empty;
        if (string.IsNullOrEmpty(baseUrl)) return endpoint ?? string.Empty;

        return $"{baseUrl.TrimEnd('/')}/{(endpoint ?? string.Empty).TrimStart('/')}";
    }

    public async ValueTask DisposeAsync()
    {
        await _apiContext.DisposeAsync();
        _playwright?.Dispose();
    }
}

internal class ApiRequestDetails
{
    public string Method { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    public Dictionary<string, string> Headers { get; set; } = new();
    public Dictionary<string, object> QueryParams { get; set; } = new();
    public object? Body { get; set; }
}