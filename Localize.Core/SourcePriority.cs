namespace Localize;

/// <summary>Default priorities. A higher number wins when two sources have the same key.</summary>
public static class SourcePriority
{
    /// <summary>Language packs. The value is 10, so every other source can replace them.</summary>
    public const int LanguagePack = 10;

    /// <summary>RESX resources. The value is 40.</summary>
    public const int Resx = 40;

    /// <summary>JSON files when the database is allowed to override them. The value is 50.</summary>
    public const int Json = 50;

    /// <summary>Stored strings. The value is 100, so an editor overrides packs, RESX, and JSON.</summary>
    public const int Database = 100;

    /// <summary>Used when <see cref="LocalizeOptions.JsonOverridesDatabase"/> is set.</summary>
    public const int JsonOverride = 200;
}
