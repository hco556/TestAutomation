using Core.API;
using Core.Configuration;
using Core.Utilities;
using Microsoft.Playwright;
using Newtonsoft.Json;
using System.Xml;

namespace ApiServices;

public abstract class BaseApiService : IAsyncDisposable
{
    protected readonly ApiClient ApiClient;
    protected readonly TestSettings Settings;
    protected string? AuthToken;
    protected string? ApiKey;
    public int LastStatusCode { get; protected set; }

    protected BaseApiService(string? baseUrl = null)
    {
        Settings = ConfigurationManager.Instance.GetSettings();
        ApiClient = new ApiClient(baseUrl ?? Settings.Environment.ApiBaseUrl);
        Logger.Info($"Initialized {GetType().Name}");
    }

    public void SetApiKey(string apiKey)
    {
        ApiKey = apiKey;
        Logger.Info($"API key set for {GetType().Name}");
    }

    public void ClearApiKey()
    {
        ApiKey = null;
        Logger.Info($"API key cleared for {GetType().Name}");
    }

    public void SetAuthToken(string token)
    {
        AuthToken = token;
        Logger.Info($"Auth token set for {GetType().Name}");
    }

    public void ClearAuthToken()
    {
        AuthToken = null;
        Logger.Info($"Auth token cleared for {GetType().Name}");
    }

    protected RequestBuilder GetAuthenticatedRequestBuilder()
    {
        var builder = new RequestBuilder();

        if (!string.IsNullOrEmpty(ApiKey))
        {
            builder.AddHeader("api_key", ApiKey);
        }

        if (!string.IsNullOrEmpty(AuthToken))
        {
            builder.WithBearerToken(AuthToken);
        }

        return builder;
    }

    protected async Task<IAPIResponse> ValidateAndReturnResponseAsync(IAPIResponse response, string operationName)
    {
        LastStatusCode = response.Status;

        if (!response.Ok)
        {
            var errorBody = await response.TextAsync();
            Logger.Error($"{operationName} failed with status {response.Status}: {errorBody}");
            throw new ApiException($"{operationName} failed", response.Status, errorBody);
        }

        Logger.Info($"{operationName} completed successfully with status {response.Status}");
        return response;
    }

    protected async Task<T> DeserializeResponseAsync<T>(IAPIResponse response, string operationName)
    {
        await ValidateAndReturnResponseAsync(response, operationName);

        var body = await response.TextAsync();
        if (string.IsNullOrEmpty(body))
        {
            throw new ApiException($"{operationName} returned empty body", response.Status, body);
        }

        try
        {
            var result = JsonHelper.Deserialize<T>(body);
            if (result == null)
            {
                throw new ApiException($"{operationName} deserialization returned null", response.Status, body);
            }
            return result;
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to deserialize response for {operationName}: {ex.Message}");
            throw new ApiException($"{operationName} deserialization failed", response.Status, body, ex);
        }
    }

    protected void LogRequest(string method, string endpoint, object? body = null)
    {
        Logger.Debug($"API Request: {method} {endpoint}");
        if (body != null)
        {
            Logger.Debug($"Request Body: {JsonHelper.Serialize(body, true)}");
        }
    }

    protected async Task LogResponseAsync(IAPIResponse response)
    {
        var body = await response.TextAsync();
        Logger.Debug($"API Response: Status {response.Status}");
        Logger.Debug($"Response Body: {JsonConvert.SerializeObject(body, Newtonsoft.Json.Formatting.Indented)}");
    }

    public async ValueTask DisposeAsync()
    {
        await ApiClient.DisposeAsync();
        Logger.Info($"Disposed {GetType().Name}");
    }
}

public class ApiException : Exception
{
    public int StatusCode { get; }
    public string ResponseBody { get; }

    public ApiException(string message, int statusCode, string responseBody, Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }
}