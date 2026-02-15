using Microsoft.Playwright;

namespace Core.API;

public class RequestBuilder
{
    private readonly APIRequestContextOptions _options;

    public RequestBuilder()
    {
        _options = new APIRequestContextOptions
        {
            Headers = new Dictionary<string, string>(),
            Params = new Dictionary<string, object>()
        };
    }

    public RequestBuilder AddHeader(string name, string value)
    {
        if (_options.Headers == null)
            _options.Headers = new Dictionary<string, string>();

        ((Dictionary<string, string>)_options.Headers)[name] = value;
        return this;
    }

    public RequestBuilder AddHeaders(Dictionary<string, string> headers)
    {
        if (_options.Headers == null)
            _options.Headers = new Dictionary<string, string>();

        foreach (var header in headers)
        {
            ((Dictionary<string, string>)_options.Headers)[header.Key] = header.Value;
        }
        return this;
    }

    public RequestBuilder AddQueryParameter(string name, object value)
    {
        if (_options.Params == null)
            _options.Params = new Dictionary<string, object>();

        ((Dictionary<string, object>)_options.Params)[name] = value;
        return this;
    }

    public RequestBuilder AddQueryParameters(Dictionary<string, object> parameters)
    {
        if (_options.Params == null)
            _options.Params = new Dictionary<string, object>();

        foreach (var param in parameters)
        {
            ((Dictionary<string, object>)_options.Params)[param.Key] = param.Value;
        }
        return this;
    }

    public RequestBuilder WithJsonBody(object body)
    {
        _options.DataObject = body;
        return this;
    }

    public RequestBuilder WithStringBody(string body)
    {
        _options.Data = body;
        return this;
    }

    public RequestBuilder WithFormUrlEncoded(Dictionary<string, string> formData)
    {
        var formBody = string.Join("&", formData.Select(kvp =>
            $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));

        _options.Data = formBody;

        if (_options.Headers == null)
            _options.Headers = new Dictionary<string, string>();

        ((Dictionary<string, string>)_options.Headers)["Content-Type"] = "application/x-www-form-urlencoded";

        return this;
    }

    public RequestBuilder WithFormData(Action<IFormData> configureForm)
    {
        var formData = new PlaywrightFormData();
        configureForm(formData);
        _options.Form = formData;
        return this;
    }

    public RequestBuilder WithMultipartData(Action<IFormData> configureMultipart)
    {
        var formData = new PlaywrightFormData();
        configureMultipart(formData);
        _options.Multipart = formData;
        return this;
    }

    public RequestBuilder WithBearerToken(string token)
    {
        AddHeader("Authorization", $"Bearer {token}");
        return this;
    }

    public RequestBuilder WithBasicAuth(string username, string password)
    {
        var credentials = Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes($"{username}:{password}"));
        AddHeader("Authorization", $"Basic {credentials}");
        return this;
    }

    public RequestBuilder WithTimeout(float timeoutMs)
    {
        _options.Timeout = timeoutMs;
        return this;
    }

    public RequestBuilder IgnoreHttpsErrors(bool ignore = true)
    {
        _options.IgnoreHTTPSErrors = ignore;
        return this;
    }

    public RequestBuilder WithMaxRedirects(int maxRedirects)
    {
        _options.MaxRedirects = maxRedirects;
        return this;
    }

    public RequestBuilder FailOnStatusCode(bool fail = true)
    {
        _options.FailOnStatusCode = fail;
        return this;
    }

    public APIRequestContextOptions Build()
    {
        return _options;
    }

    // Static helper methods for common scenarios
    public static APIRequestContextOptions CreateGetRequest()
    {
        return new RequestBuilder().Build();
    }

    public static APIRequestContextOptions CreatePostRequest(object body)
    {
        return new RequestBuilder()
            .WithJsonBody(body)
            .Build();
    }

    public static APIRequestContextOptions CreatePutRequest(object body)
    {
        return new RequestBuilder()
            .WithJsonBody(body)
            .Build();
    }

    public static APIRequestContextOptions CreatePatchRequest(object body)
    {
        return new RequestBuilder()
            .WithJsonBody(body)
            .Build();
    }

    public static APIRequestContextOptions CreateDeleteRequest()
    {
        return new RequestBuilder().Build();
    }

    public static APIRequestContextOptions CreateAuthenticatedRequest(string token)
    {
        return new RequestBuilder()
            .WithBearerToken(token)
            .Build();
    }
}