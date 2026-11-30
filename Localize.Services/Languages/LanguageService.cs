namespace Localize.Languages;

/// <summary>Stores languages for the current scope.</summary>
public sealed class LanguageService(
    IRepository<Language> languages,
    IRepository<LocalizableString> strings,
    ILocalizationScope scope,
    ILocalizationCache cache,
    IOptions<LocalizeOptions> options,
    IServiceScopeFactory scopes,
    ILogger<LanguageService> logger,
    IStringLocalizer T) : ILanguageService
{
    /// <inheritdoc/>
    public async Task<Result<IReadOnlyList<LanguageModel>>> ListAsync(CancellationToken cancellationToken = default)
    {
        string current = CurrentScope();
        var page = await languages.FindAsync(new SearchOptions<Language>
        {
            Query = language => language.ScopeId == current,
            OrderBy = query => query.OrderBy(language => language.SortOrder).ThenBy(language => language.Name),
            CancellationToken = cancellationToken,
        });

        return Result<IReadOnlyList<LanguageModel>>.Success(page.Select(ToModel).ToArray());
    }

    /// <inheritdoc/>
    public async Task<Result<IReadOnlyList<LanguageModel>>> ListEnabledAsync(CancellationToken cancellationToken = default)
    {
        var listed = await ListAsync(cancellationToken);
        return !listed.IsSuccess
            ? listed
            : Result<IReadOnlyList<LanguageModel>>.Success(listed.Value.Where(language => language.IsEnabled).ToArray());
    }

    /// <inheritdoc/>
    public async Task<Result<IReadOnlyList<PackLanguage>>> ListPackLanguagesAsync(CancellationToken cancellationToken = default)
    {
        var listed = await ListAsync(cancellationToken);
        if (!listed.IsSuccess)
        {
            return listed.To<IReadOnlyList<PackLanguage>>();
        }

        var present = listed.Value.Select(language => language.CultureCode).ToHashSet(StringComparer.Ordinal);
        LibraryPackDiscovery.Discover(options.Value.DiscoverLibraryPacks);
        using var providerScope = scopes.CreateScope();
        var grouped = new Dictionary<string, PackBuild>(StringComparer.Ordinal);
        foreach (var pack in LanguagePackReader.All(providerScope.ServiceProvider))
        {
            string culture = CultureCodes.Normalize(pack.CultureCode);
            if (culture.Length == 0 || !CultureCodes.IsKnown(culture) || present.Contains(culture))
            {
                continue;
            }

            if (!grouped.TryGetValue(culture, out var build))
            {
                build = new PackBuild();
                grouped[culture] = build;
            }

            string? library = pack.GetType().Assembly.GetName().Name;
            if (!string.IsNullOrEmpty(library))
            {
                build.Libraries.Add(library);
            }

            if (pack.LocalizedStrings is null)
            {
                continue;
            }

            foreach (var (key, value) in pack.LocalizedStrings)
            {
                if (!string.IsNullOrWhiteSpace(key) && value is not null)
                {
                    build.Keys.Add(key.Trim());
                }
            }
        }

        IReadOnlyList<PackLanguage> suggestions = grouped
            .Where(pair => pair.Value.Keys.Count > 0)
            .Select(pair => new PackLanguage(
                pair.Key,
                CultureCodes.DisplayName(pair.Key),
                CultureCodes.IsRightToLeft(pair.Key),
                pair.Value.Keys.Count,
                pair.Value.Libraries.OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToArray()))
            .OrderBy(pack => pack.Name, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(pack => pack.CultureCode, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return Result<IReadOnlyList<PackLanguage>>.Success(suggestions);
    }

    /// <inheritdoc/>
    public async Task<Result<LanguageModel>> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        var found = await FindInScopeAsync(id, cancellationToken);
        return found.IsSuccess ? Result<LanguageModel>.Success(ToModel(found.Value)) : found.To<LanguageModel>();
    }

    /// <inheritdoc/>
    public async Task<Result<LanguageModel>> SaveAsync(LanguageForm form, CancellationToken cancellationToken = default)
    {
        string current = CurrentScope();
        var validation = Validate(form, creating: form.Id == 0);
        if (!validation.IsSuccess)
        {
            return validation.To<LanguageModel>();
        }

        string culture = CultureCodes.Normalize(form.CultureCode);
        var duplicate = await languages.FindOneAsync(new SearchOptions<Language>
        {
            Query = language => language.ScopeId == current && language.CultureCode == culture && language.Id != form.Id,
            CancellationToken = cancellationToken,
        });

        if (duplicate is not null)
        {
            return Result<LanguageModel>.Invalid(new ValidationError(
                nameof(form.CultureCode),
                T[LocalizeStrings.Errors.AlreadyInList, CultureCodes.DisplayName(culture)]));
        }

        if (form.Id == 0)
        {
            var inserted = await languages.InsertAsync(new Language
            {
                ScopeId = current,
                Name = form.Name.Trim(),
                CultureCode = culture,
                IsRightToLeft = form.IsRightToLeft,
                IsEnabled = form.IsEnabled,
                SortOrder = form.SortOrder,
            }, ContextOptions.ForCancellationToken(cancellationToken));

            logger.LogInformation("Added language {Culture} in scope {Scope}.", culture, current);
            return Result<LanguageModel>.Success(ToModel(inserted));
        }

        var existing = await FindInScopeAsync(form.Id, cancellationToken);
        if (!existing.IsSuccess)
        {
            return existing.To<LanguageModel>();
        }

        var entity = existing.Value;
        entity.Name = form.Name.Trim();
        entity.IsRightToLeft = form.IsRightToLeft;
        entity.IsEnabled = form.IsEnabled;
        entity.SortOrder = form.SortOrder;
        await languages.UpdateAsync(entity, ContextOptions.ForCancellationToken(cancellationToken));
        return Result<LanguageModel>.Success(ToModel(entity));
    }

    /// <inheritdoc/>
    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await FindInScopeAsync(id, cancellationToken);
        if (!existing.IsSuccess)
        {
            return existing.ToVoid();
        }

        string culture = existing.Value.CultureCode;
        string current = existing.Value.ScopeId;
        await languages.DeleteAsync(existing.Value, ContextOptions.ForCancellationToken(cancellationToken));
        await strings.DeleteAsync(
            row => row.ScopeId == current && row.CultureCode == culture,
            ContextOptions.ForCancellationToken(cancellationToken));
        cache.Invalidate();
        logger.LogInformation("Removed language {Culture} in scope {Scope}.", culture, current);
        return Result.Success();
    }

    /// <inheritdoc/>
    public async Task<Result<LanguageModel>> EnsureDefaultAsync(CancellationToken cancellationToken = default)
    {
        if (!CultureCodes.IsKnown(options.Value.DefaultCulture))
        {
            return Result<LanguageModel>.Invalid(new ValidationError(
                nameof(LocalizeOptions.DefaultCulture),
                T[LocalizeStrings.Errors.DefaultCultureUnknown]));
        }

        string culture = CultureCodes.Normalize(options.Value.DefaultCulture);
        string current = CurrentScope();
        var existing = await languages.FindOneAsync(new SearchOptions<Language>
        {
            Query = language => language.ScopeId == current && language.CultureCode == culture,
            CancellationToken = cancellationToken,
        });

        return existing is not null
            ? Result<LanguageModel>.Success(ToModel(existing))
            : await SaveAsync(new LanguageForm
            {
                Name = CultureCodes.DisplayName(culture),
                CultureCode = culture,
                IsRightToLeft = CultureCodes.IsRightToLeft(culture),
                IsEnabled = true,
            }, cancellationToken);
    }

    private async Task<Result<Language>> FindInScopeAsync(int id, CancellationToken cancellationToken)
    {
        string current = CurrentScope();
        var entity = await languages.FindOneAsync(new SearchOptions<Language>
        {
            Query = language => language.Id == id && language.ScopeId == current,
            CancellationToken = cancellationToken,
        });

        return entity is null
            ? Result<Language>.NotFound(T[LocalizeStrings.Errors.NotInList])
            : Result<Language>.Success(entity);
    }

    private string CurrentScope() => CultureCodes.NormalizeScope(scope.GetScopeId());

    private Result Validate(LanguageForm form, bool creating)
    {
        if (creating && string.IsNullOrWhiteSpace(form.CultureCode))
        {
            return Result.Invalid(new ValidationError(nameof(form.CultureCode), T[LocalizeStrings.Errors.ChooseCulture]));
        }

        return creating && !CultureCodes.IsKnown(form.CultureCode)
            ? Result.Invalid(new ValidationError(nameof(form.CultureCode), T[LocalizeStrings.Errors.UnknownCulture]))
            : creating && CultureCodes.Normalize(form.CultureCode).Length > Constants.MaxLengths.CultureCode
            ? Result.Invalid(new ValidationError(nameof(form.CultureCode), T[LocalizeStrings.Errors.CultureTooLong]))
            : string.IsNullOrWhiteSpace(form.Name)
            ? Result.Invalid(new ValidationError(nameof(form.Name), T[LocalizeStrings.Errors.NameRequired]))
            : form.Name.Trim().Length > Constants.MaxLengths.Name
            ? Result.Invalid(new ValidationError(nameof(form.Name), T[LocalizeStrings.Errors.NameTooLong]))
            : Result.Success();
    }

    private sealed class PackBuild
    {
        public HashSet<string> Libraries { get; } = new(StringComparer.OrdinalIgnoreCase);

        public HashSet<string> Keys { get; } = new(StringComparer.Ordinal);
    }

    private static LanguageModel ToModel(Language language) => new(
        language.Id,
        language.Name,
        language.CultureCode,
        language.IsRightToLeft,
        language.IsEnabled,
        language.SortOrder);
}