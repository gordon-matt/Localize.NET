namespace Localize.Components.Pages;

/// <summary>The external folder list at <see cref="LocalizeRoutes.External"/>.</summary>
public partial class External
{
    /// <summary>Adds and removes folders for the current scope.</summary>
    [Inject]
    public IExternalStringService ExternalStrings { get; set; } = default!;

    /// <summary>The options that decide who may open this page.</summary>
    [Inject]
    public IOptions<LocalizeOptions> Options { get; set; } = default!;

    /// <summary>The circuit services used to check that access.</summary>
    [Inject]
    public IServiceProvider Services { get; set; } = default!;

    /// <summary>Shows the result of an add or a remove.</summary>
    [Inject]
    public ToastService Toasts { get; set; } = default!;

    /// <summary>Confirms a remove before it runs.</summary>
    [Inject]
    public DialogService Dialogs { get; set; } = default!;

    private List<ExternalFolderModel> folders = [];
    private string? path;
    private string? name;
    private string? loadError;
    private bool loading = true;
    private bool denied;
    private bool busy;

    /// <inheritdoc/>
    protected override async Task OnInitializedAsync()
    {
        if (!await LocalizeAccess.AllowAsync(Options.Value, Services))
        {
            denied = true;
            loading = false;
            return;
        }

        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        loading = true;
        var listed = await ExternalStrings.ListAsync();
        loading = false;
        if (!listed.IsSuccess)
        {
            loadError = listed.GetDisplayMessage();
            return;
        }

        loadError = null;
        folders = [.. listed.Value];
    }

    private async Task AddAsync()
    {
        busy = true;
        var added = await ExternalStrings.AddAsync(path ?? "", name);
        busy = false;
        if (!added.IsSuccess)
        {
            Toasts.ShowFailure(added);
            return;
        }

        path = "";
        name = "";
        Toasts.Success($"{added.Value.Name} was added. The current text was saved as the default.");
        await LoadAsync();
    }

    private async Task RemoveAsync(ExternalFolderModel folder)
    {
        bool confirmed = await Dialogs.ConfirmAsync(
            $"Remove {folder.Name}?",
            "The files stay on disk. The saved originals used by Reset are deleted.",
            "Remove",
            isDestructive: true);

        if (!confirmed)
        {
            return;
        }

        busy = true;
        var removed = await ExternalStrings.RemoveAsync(folder.Id);
        busy = false;
        if (!removed.IsSuccess)
        {
            Toasts.ShowFailure(removed);
            return;
        }

        Toasts.Success($"{folder.Name} was removed.");
        await LoadAsync();
    }
}
