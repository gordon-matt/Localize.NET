namespace Localize.Components.Pages;

/// <summary>Edits one language in an external folder. A missing key is a blank row.</summary>
public partial class ExternalStrings
{
    private static readonly int[] PageSizes = [25, 50, 100];

    /// <summary>The folder row id from the route.</summary>
    [Parameter]
    public int FolderId { get; set; }

    /// <summary>The culture from the route. <c>default</c> edits the default file.</summary>
    [Parameter]
    public string? CultureCode { get; set; }

    /// <summary>Loads and saves strings in the folder's files.</summary>
    [Inject]
    public IExternalStringService ExternalFiles { get; set; } = default!;

    /// <summary>The options that decide who may open this page.</summary>
    [Inject]
    public IOptions<LocalizeOptions> Options { get; set; } = default!;

    /// <summary>The circuit services used to check that access.</summary>
    [Inject]
    public IServiceProvider Services { get; set; } = default!;

    /// <summary>Shows the result of a save.</summary>
    [Inject]
    public ToastService Toasts { get; set; } = default!;

    private ExternalStringList? list;
    private ExternalStringModel? selected;
    private string? draft;
    private string? search;
    private string? loadError;
    private string? error;
    private string? loadedFor;
    private bool loading = true;
    private bool denied;
    private bool accessChecked;
    private bool busy;
    private bool missingOnly;
    private int pageNumber = 1;
    private int pageSize = 25;

    private bool IsReference => list is not null && list.CultureCode == list.ReferenceCulture;

    private string CultureLabel => list is null ? "" : LanguageName(list.CultureCode);

    private string ReferenceLabel => list is null ? "" : LanguageName(list.ReferenceCulture);

    private string Title => list is null
        ? T[LocalizeStrings.Files.Title]
        : T[LocalizeStrings.Files.Heading, CultureLabel, list.FolderName];

    private string Description => list is null
        ? ""
        : IsReference
            ? T[LocalizeStrings.Files.ReferenceDescription]
            : T[LocalizeStrings.Files.OtherDescription];

    private string BackHref => LocalizeRoutes.ExternalFolder(FolderId);

    private string EmptyTitle =>
        missingOnly
            ? T[LocalizeStrings.Files.NothingMissing]
            : string.IsNullOrWhiteSpace(search)
                ? T[LocalizeStrings.Editor.NoneTitle]
                : T[LocalizeStrings.Editor.NothingMatches];

    private bool ShowFile =>
        list is not null && list.Strings.Select(row => row.Template).Distinct(StringComparer.Ordinal).Skip(1).Any();

    private IReadOnlyList<ExternalStringModel> filtered
    {
        get =>
        string.IsNullOrWhiteSpace(search) && !missingOnly
            ? field
            : field.Where(row =>
                (!missingOnly || row.Value is null)
                && (string.IsNullOrWhiteSpace(search)
                    || row.Key.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || row.RelativePath.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || (row.ReferenceValue?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)
                    || (row.Value?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)
                    || (row.OriginalValue?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false))).ToArray(); set;
    } = [];

    private IEnumerable<ExternalStringModel> pageRows =>
        filtered.Skip((pageNumber - 1) * pageSize).Take(pageSize);

    /// <inheritdoc/>
    protected override async Task OnParametersSetAsync()
    {
        if (!accessChecked)
        {
            denied = !await LocalizeAccess.AllowAsync(Options.Value, Services);
            accessChecked = true;
        }

        if (denied)
        {
            loading = false;
            return;
        }

        string key = $"{FolderId}:{CultureCode}";
        if (loadedFor == key)
        {
            return;
        }

        loadedFor = key;
        pageNumber = 1;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        loading = true;
        var loaded = await ExternalFiles.ListStringsAsync(FolderId, CultureCode);
        loading = false;
        if (!loaded.IsSuccess)
        {
            list = null;
            filtered = [];
            loadError = loaded.GetDisplayMessage();
            return;
        }

        loadError = null;
        list = loaded.Value;
        filtered = loaded.Value.Strings;
    }

    private void Edit(ExternalStringModel row)
    {
        selected = row;
        draft = row.Value ?? "";
        error = null;
    }

    private void CloseEditor() => selected = null;

    private void UseOriginal()
    {
        if (selected is null)
        {
            return;
        }

        draft = selected.OriginalValue ?? "";
    }

    private async Task SaveAsync()
    {
        if (selected is null)
        {
            return;
        }

        busy = true;
        var saved = await ExternalFiles.SaveAsync(FolderId, CultureCode, selected.Template, selected.KeyPath, draft);
        busy = false;
        if (!saved.IsSuccess)
        {
            error = saved.GetDisplayMessage();
            return;
        }

        selected = null;
        Toasts.Success(T[LocalizeStrings.Editor.Saved]);
        loadedFor = null;
        await OnParametersSetAsync();
    }

    private Task OnSearch(string? value)
    {
        search = value;
        pageNumber = 1;
        return Task.CompletedTask;
    }

    private Task ShowAll()
    {
        missingOnly = false;
        pageNumber = 1;
        return Task.CompletedTask;
    }

    private Task ShowMissing()
    {
        missingOnly = true;
        pageNumber = 1;
        return Task.CompletedTask;
    }

    private Task ChangePage(int number)
    {
        pageNumber = number;
        return Task.CompletedTask;
    }

    private Task ChangePageSize(int size)
    {
        pageSize = size;
        pageNumber = 1;
        return Task.CompletedTask;
    }

    private string LanguageName(string culture) =>
        culture.Length == 0 ? T[LocalizeStrings.Common.Default] : CultureCodes.DisplayName(culture);
}
