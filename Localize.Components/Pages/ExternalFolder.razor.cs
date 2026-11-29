namespace Localize.Components.Pages;

/// <summary>The languages in one external folder.</summary>
public partial class ExternalFolder
{
    /// <summary>The folder row id from the route.</summary>
    [Parameter]
    public int FolderId { get; set; }

    /// <summary>Loads the folder and writes its originals back to disk.</summary>
    [Inject]
    public IExternalStringService ExternalStrings { get; set; } = default!;

    /// <summary>The options that decide who may open this page.</summary>
    [Inject]
    public IOptions<LocalizeOptions> Options { get; set; } = default!;

    /// <summary>The circuit services used to check that access.</summary>
    [Inject]
    public IServiceProvider Services { get; set; } = default!;

    /// <summary>Shows the result of a reset.</summary>
    [Inject]
    public ToastService Toasts { get; set; } = default!;

    /// <summary>Confirms a reset before it runs.</summary>
    [Inject]
    public DialogService Dialogs { get; set; } = default!;

    private ExternalFolderDetail? detail;
    private string? loadError;
    private int loadedFor;
    private bool loading = true;
    private bool denied;
    private bool accessChecked;
    private bool busy;

    private string Title => detail?.Name ?? "External folder";

    private string Description => detail is null
        ? ""
        : "These files keep their names and folders. Reset copies back the text saved when the folder was added.";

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

        if (loadedFor == FolderId && detail is not null)
        {
            return;
        }

        loadedFor = FolderId;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        loading = true;
        var loaded = await ExternalStrings.GetAsync(FolderId);
        loading = false;
        if (!loaded.IsSuccess)
        {
            detail = null;
            loadError = loaded.GetDisplayMessage();
            return;
        }

        loadError = null;
        detail = loaded.Value;
    }

    private async Task ResetAsync()
    {
        if (detail is null)
        {
            return;
        }

        bool confirmed = await Dialogs.ConfirmAsync(
            "Reset to default?",
            "Every file goes back to the text saved when this folder was added. Language files added after that are removed.",
            "Reset",
            isDestructive: true);

        if (!confirmed)
        {
            return;
        }

        busy = true;
        var reset = await ExternalStrings.ResetAsync(FolderId);
        busy = false;
        if (!reset.IsSuccess)
        {
            Toasts.ShowFailure(reset);
            return;
        }

        Toasts.Success("Files were reset to the saved originals.");
        loadedFor = 0;
        await LoadAsync();
    }
}
