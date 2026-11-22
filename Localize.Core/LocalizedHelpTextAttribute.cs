namespace Localize;

/// <summary>Help text read from the string catalog. Read <see cref="HelpText"/> from the attribute.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class LocalizedHelpTextAttribute(string key) : Attribute
{
    /// <summary>The catalog key passed to the attribute.</summary>
    public string Key { get; } = key;

    /// <summary>The current culture's text, or <see cref="Key"/> when the host has not started.</summary>
    public string HelpText => LocalizeRuntime.GetString(Key);
}
