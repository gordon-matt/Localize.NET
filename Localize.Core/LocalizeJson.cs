namespace Localize;

/// <summary>Serializer settings for a language-pack file: indented web JSON, with property names matched in any case.</summary>
public static class LocalizeJson
{
    /// <summary>The settings used to read and write a language pack.</summary>
    public static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
    };
}
