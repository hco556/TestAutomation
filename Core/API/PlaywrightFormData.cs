using Microsoft.Playwright;

namespace Core.API;

public class PlaywrightFormData : IFormData
{
    private readonly List<KeyValuePair<string, object>> _data = new();

    public IFormData Append(string name, string value)
    {
        _data.Add(new KeyValuePair<string, object>(name, value));
        return this;
    }

    public IFormData Append(string name, bool value)
    {
        _data.Add(new KeyValuePair<string, object>(name, value));
        return this;
    }

    public IFormData Append(string name, int value)
    {
        _data.Add(new KeyValuePair<string, object>(name, value));
        return this;
    }

    public IFormData Append(string name, FilePayload file)
    {
        _data.Add(new KeyValuePair<string, object>(name, file));
        return this;
    }

    public IFormData Set(string name, string value)
    {
        RemoveAll(name);
        return Append(name, value);
    }

    public IFormData Set(string name, bool value)
    {
        RemoveAll(name);
        return Append(name, value);
    }

    public IFormData Set(string name, int value)
    {
        RemoveAll(name);
        return Append(name, value);
    }

    public IFormData Set(string name, FilePayload file)
    {
        RemoveAll(name);
        return Append(name, file);
    }

    private void RemoveAll(string name)
    {
        _data.RemoveAll(kvp => kvp.Key == name);
    }

    // Internal method to get the data for Playwright
    internal IEnumerable<KeyValuePair<string, object>> GetData() => _data;

    // Implicit conversion to the format Playwright expects
    public static implicit operator List<KeyValuePair<string, object>>(PlaywrightFormData formData)
    {
        return formData._data;
    }
}