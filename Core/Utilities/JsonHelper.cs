using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog.Core;

namespace Core.Utilities;

public static class JsonHelper
{
    public static T? Deserialize<T>(string json)
    {
        try
        {
            return JsonConvert.DeserializeObject<T>(json);
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to deserialize JSON: {ex.Message}");
            throw;
        }
    }

    public static string Serialize(object obj, bool indented = false)
    {
        try
        {
            var formatting = indented ? Formatting.Indented : Formatting.None;
            return JsonConvert.SerializeObject(obj, formatting);
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to serialize object: {ex.Message}");
            throw;
        }
    }

    public static bool IsValidJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return false;

        try
        {
            JToken.Parse(json);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static JToken? GetValueByPath(string json, string path)
    {
        try
        {
            var jObject = JObject.Parse(json);
            return jObject.SelectToken(path);
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to get value by path '{path}': {ex.Message}");
            return null;
        }
    }

    public static T? GetValueByPath<T>(string json, string path)
    {
        var token = GetValueByPath(json, path);
        return token != null ? token.ToObject<T>() : default;
    }

    public static string UpdateValue(string json, string path, object newValue)
    {
        try
        {
            var jObject = JObject.Parse(json);
            var token = jObject.SelectToken(path);

            if (token != null)
            {
                token.Replace(JToken.FromObject(newValue));
            }

            return jObject.ToString();
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to update value at path '{path}': {ex.Message}");
            throw;
        }
    }

    public static string LoadFromFile(string filePath)
    {
        try
        {
            return File.ReadAllText(filePath);
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to load JSON from file '{filePath}': {ex.Message}");
            throw;
        }
    }

    public static void SaveToFile(string json, string filePath)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            File.WriteAllText(filePath, json);
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to save JSON to file '{filePath}': {ex.Message}");
            throw;
        }
    }

    public static Dictionary<string, object> ToDictionary(string json)
    {
        try
        {
            return JsonConvert.DeserializeObject<Dictionary<string, object>>(json)
                   ?? new Dictionary<string, object>();
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to convert JSON to dictionary: {ex.Message}");
            throw;
        }
    }

    public static bool CompareJson(string json1, string json2, bool ignoreOrder = true)
    {
        try
        {
            var token1 = JToken.Parse(json1);
            var token2 = JToken.Parse(json2);

            return JToken.DeepEquals(token1, token2);
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to compare JSON: {ex.Message}");
            return false;
        }
    }
}