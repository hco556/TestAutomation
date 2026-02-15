using Microsoft.Playwright;
using FluentAssertions;
using Newtonsoft.Json.Linq;

namespace Core.API;

public static class ResponseValidator
{
    public static void ValidateStatusCode(IAPIResponse response, int expectedStatusCode)
    {
        response.Status.Should().Be(expectedStatusCode,
            $"Expected status code {expectedStatusCode} but got {response.Status}");
    }

    public static void ValidateIsSuccessful(IAPIResponse response)
    {
        response.Ok.Should().BeTrue(
            $"Expected successful response but got {response.Status}: {response.StatusText}");
    }

    public static void ValidateStatusText(IAPIResponse response, string expectedStatusText)
    {
        response.StatusText.Should().Be(expectedStatusText,
            $"Expected status text '{expectedStatusText}' but got '{response.StatusText}'");
    }

    public static void ValidateContentType(IAPIResponse response, string expectedContentType)
    {
        var contentType = response.Headers.ContainsKey("content-type")
            ? response.Headers["content-type"]
            : string.Empty;

        contentType.Should().Contain(expectedContentType,
            $"Expected content type to contain '{expectedContentType}' but got '{contentType}'");
    }

    public static void ValidateHeaderExists(IAPIResponse response, string headerName)
    {
        response.Headers.Should().ContainKey(headerName.ToLower(),
            $"Expected header '{headerName}' to exist");
    }

    public static void ValidateHeaderValue(IAPIResponse response, string headerName, string expectedValue)
    {
        response.Headers.Should().ContainKey(headerName.ToLower(),
            $"Expected header '{headerName}' to exist");

        response.Headers[headerName.ToLower()].Should().Be(expectedValue,
            $"Expected header '{headerName}' to have value '{expectedValue}'");
    }

    public static async Task ValidateJsonPropertyAsync(IAPIResponse response, string propertyPath, object expectedValue)
    {
        var body = await response.TextAsync();
        body.Should().NotBeNullOrEmpty("Response body should not be empty");

        var json = JObject.Parse(body);
        var token = json.SelectToken(propertyPath);

        token.Should().NotBeNull($"Property '{propertyPath}' should exist in response");

        var actualValue = token!.ToObject<object>();
        actualValue.Should().Be(expectedValue,
            $"Expected property '{propertyPath}' to have value '{expectedValue}'");
    }

    public static async Task ValidateJsonPropertyExistsAsync(IAPIResponse response, string propertyPath)
    {
        var body = await response.TextAsync();
        body.Should().NotBeNullOrEmpty("Response body should not be empty");

        var json = JObject.Parse(body);
        var token = json.SelectToken(propertyPath);

        token.Should().NotBeNull($"Property '{propertyPath}' should exist in response");
    }

    public static async Task ValidateJsonPropertyTypeAsync(IAPIResponse response, string propertyPath, JTokenType expectedType)
    {
        var body = await response.TextAsync();
        body.Should().NotBeNullOrEmpty("Response body should not be empty");

        var json = JObject.Parse(body);
        var token = json.SelectToken(propertyPath);

        token.Should().NotBeNull($"Property '{propertyPath}' should exist in response");
        token!.Type.Should().Be(expectedType,
            $"Expected property '{propertyPath}' to be of type '{expectedType}' but was '{token.Type}'");
    }

    public static async Task ValidateArrayCountAsync(IAPIResponse response, string arrayPath, int expectedCount)
    {
        var body = await response.TextAsync();
        body.Should().NotBeNullOrEmpty("Response body should not be empty");

        var json = JObject.Parse(body);
        var array = json.SelectToken(arrayPath) as JArray;

        array.Should().NotBeNull($"Property '{arrayPath}' should be an array");
        array!.Count.Should().Be(expectedCount,
            $"Expected array '{arrayPath}' to have {expectedCount} elements but had {array.Count}");
    }

    public static async Task ValidateArrayNotEmptyAsync(IAPIResponse response, string arrayPath)
    {
        var body = await response.TextAsync();
        body.Should().NotBeNullOrEmpty("Response body should not be empty");

        var json = JObject.Parse(body);
        var array = json.SelectToken(arrayPath) as JArray;

        array.Should().NotBeNull($"Property '{arrayPath}' should be an array");
        array.Should().NotBeEmpty($"Array '{arrayPath}' should not be empty");
    }

    public static async Task ValidateArrayContainsAsync(IAPIResponse response, string arrayPath, object expectedItem)
    {
        var body = await response.TextAsync();
        body.Should().NotBeNullOrEmpty("Response body should not be empty");

        var json = JObject.Parse(body);
        var array = json.SelectToken(arrayPath) as JArray;

        array.Should().NotBeNull($"Property '{arrayPath}' should be an array");
        array.Should().Contain(item => item.ToString() == expectedItem.ToString(),
            $"Array '{arrayPath}' should contain '{expectedItem}'");
    }

    public static async Task<T> DeserializeResponseAsync<T>(IAPIResponse response)
    {
        var body = await response.TextAsync();
        body.Should().NotBeNullOrEmpty("Response body should not be empty");

        var result = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(body);
        result.Should().NotBeNull("Failed to deserialize response body");

        return result!;
    }

    public static async Task ValidateResponseBodyContainsAsync(IAPIResponse response, string expectedSubstring)
    {
        var body = await response.TextAsync();
        body.Should().Contain(expectedSubstring,
            $"Response body should contain '{expectedSubstring}'");
    }

    public static async Task ValidateResponseBodyMatchesRegexAsync(IAPIResponse response, string regexPattern)
    {
        var body = await response.TextAsync();
        body.Should().MatchRegex(regexPattern,
            $"Response body should match pattern '{regexPattern}'");
    }

    public static async Task ValidateJsonSchemaAsync(IAPIResponse response, string schemaPath)
    {
        var body = await response.TextAsync();
        body.Should().NotBeNullOrEmpty("Response body should not be empty");

        // Placeholder for JSON schema validation
        // You would need to add Newtonsoft.Json.Schema package for full implementation
        // var schema = JSchema.Parse(File.ReadAllText(schemaPath));
        // var json = JObject.Parse(body);
        // json.IsValid(schema).Should().BeTrue("Response should match the JSON schema");

        throw new NotImplementedException("JSON Schema validation requires additional package. Add Newtonsoft.Json.Schema if needed.");
    }
}