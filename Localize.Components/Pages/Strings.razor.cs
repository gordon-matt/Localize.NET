namespace Localize.Components.Pages;

/// <summary>The string editor at <see cref="LocalizeRoutes.Strings"/>. A blank culture edits the default text.</summary>
public partial class Strings
{
    private static readonly int[] PageSizes = [25, 50, 100];

    /// <summary>The culture from the route. <see langword="null"/>, blank, or invariant edits the default text.</summary>
    [Parameter]
    public string? CultureCode { get; set; }

    /// <summary>Loads, saves, and deletes stored strings for the current scope.</summary>
    [Inject]
    public ILocalizableStringService StringService { get; set; } = default!;

    /// <summary>The options that decide who may open this page.</summary>
    [Inject]
    public IOptions<LocalizeOptions> Options { get; set; } = default!;

    /// <summary>The circuit services used to check that access.</summary>
    [Inject]
    public IServiceProvider Services { get; set; } = default!;

    /// <summary>Shows the result of a save or a delete.</summary>
    [Inject]
    public ToastService Toasts { get; set; } = default!;

    /// <summary>Confirms a delete before it runs.</summary>
    [Inject]
    public DialogService Dialogs { get; set; } = default!;

    private ComparativeString? selected;
    private string? draft;
    private string? search;
    private string? loadError;
    private string? error;
    private string? loadedFor;
    private bool loading = true;
    private bool denied;
    private bool accessChecked;
    private bool busy;
    private int pageNumber = 1;
    private int pageSize = 25;

    private bool IsInvariant => CultureCodes.IsInvariant(CultureCode);

    private string CultureLabel => IsInvariant ? T[LocalizeStrings.Common.Default] : CultureCodes.DisplayName(CultureCodes.Normalize(CultureCode));

    private string Title => IsInvariant
        ? T[LocalizeStrings.Editor.DefaultTitle]
        : T[LocalizeStrings.Editor.CultureTitle, CultureLabel];

    private string Description => IsInvariant
        ? T[LocalizeStrings.Editor.DefaultDescription]
        : T[LocalizeStrings.Editor.CultureDescription];

    private string ExportHref => $"{LocalizeRoutes.Export}/{(IsInvariant ? "invariant" : CultureCodes.Normalize(CultureCode))}";

    private IReadOnlyList<ComparativeString> filtered
    {
        get =>
        string.IsNullOrWhiteSpace(search)
            ? field
            : field.Where(row =>
                row.Key.Contains(search, StringComparison.OrdinalIgnoreCase)
                || (row.InvariantValue?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)
                || (row.LocalizedValue?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)).ToArray(); set;
    } = [];

    private IEnumerable<ComparativeString> pageRows =>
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

        string key = CultureCode ?? "";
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
        var listed = await StringService.ListComparativeAsync(CultureCode, search: null);
        loading = false;
        if (!listed.IsSuccess)
        {
            loadError = listed.GetDisplayMessage();
            filtered = [];
            return;
        }

        loadError = null;
        filtered = listed.Value;
    }

    private void Edit(ComparativeString row)
    {
        selected = row;
        draft = IsInvariant ? row.InvariantValue : row.LocalizedValue;
        error = null;
    }

    private void CloseEditor() => selected = null;

    private async Task SaveAsync()
    {
        if (selected is null)
        {
            return;
        }

        busy = true;
        var saved = await StringService.SaveAsync(CultureCode, selected.Key, draft);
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

    private async Task DeleteAsync()
    {
        if (selected is null)
        {
            return;
        }

        bool confirmed = await Dialogs.ConfirmAsync(
            T[LocalizeStrings.Editor.DeleteTitle],
            IsInvariant ? T[LocalizeStrings.Editor.DeleteDefault] : T[LocalizeStrings.Editor.DeleteCulture],
            T[LocalizeStrings.Common.Delete],
            isDestructive: true);

        if (!confirmed)
        {
            return;
        }

        busy = true;
        var deleted = await StringService.DeleteAsync(CultureCode, selected.Key);
        busy = false;
        if (!deleted.IsSuccess)
        {
            error = deleted.GetDisplayMessage();
            return;
        }

        selected = null;
        Toasts.Success(T[LocalizeStrings.Editor.Deleted]);
        loadedFor = null;
        await OnParametersSetAsync();
    }

    private Task OnSearch(string? value)
    {
        search = value;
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
}