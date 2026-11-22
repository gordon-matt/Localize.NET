namespace Localize;

/// <summary>A generation the catalog includes in its cache key.</summary>
public interface ILocalizationCache
{
    /// <summary>The generation. It starts at 1 and increases each time <see cref="Invalidate"/> runs.</summary>
    int Version { get; }

    /// <summary>Bumps <see cref="Version"/> so the next catalog read rebuilds.</summary>
    void Invalidate();
}

/// <summary>The process-wide generation used by the catalog.</summary>
public sealed class LocalizationCache : ILocalizationCache
{
    private int version = 1;

    /// <inheritdoc/>
    public int Version => Volatile.Read(ref version);

    /// <inheritdoc/>
    public void Invalidate() => Interlocked.Increment(ref version);
}
