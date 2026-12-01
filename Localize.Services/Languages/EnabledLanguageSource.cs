namespace Localize.Languages;

/// <summary>Reads the enabled languages of the current scope for the culture switch.</summary>
internal sealed class EnabledLanguageSource(ILanguageService languages) : IEnabledLanguageSource
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<CultureChoice>?> ListEnabledAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var listed = await languages.ListEnabledAsync(cancellationToken);
            return listed.IsSuccess
                ? listed.Value.Select(language => new CultureChoice(language.CultureCode, language.Name)).ToArray()
                : null;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception)
        {
            return null;
        }
    }
}