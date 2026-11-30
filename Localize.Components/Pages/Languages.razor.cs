using Microsoft.AspNetCore.Components.Forms;

namespace Localize.Components.Pages;

/// <summary>The language admin at <see cref="LocalizeRoutes.Languages"/>. It also imports a pack and resets stored strings.</summary>
public partial class Languages
{
    /// <summary>Loads and saves languages for the current scope.</summary>
    [Inject]
    public ILanguageService LanguageService { get; set; } = default!;

    /// <summary>Imports a file and resets the scope to its language packs.</summary>
    [Inject]
    public ILocalizableStringService Strings { get; set; } = default!;

    /// <summary>The options that decide who may open this page.</summary>
    [Inject]
    public IOptions<LocalizeOptions> Options { get; set; } = default!;

    /// <summary>The circuit services used to check that access.</summary>
    [Inject]
    public IServiceProvider Services { get; set; } = default!;

    /// <summary>Shows the result of a save, delete, import, or reset.</summary>
    [Inject]
    public ToastService Toasts { get; set; } = default!;

    /// <summary>Confirms a delete or a reset before it runs.</summary>
    [Inject]
    public DialogService Dialogs { get; set; } = default!;

    private List<LanguageModel> languages = [];
    private List<PackLanguage> packLanguages = [];
    private LanguageForm form = new();

    // Display name last copied from the culture. A name that still matches it is replaced when the culture changes.
    private string? suggestedName;

    private string? importCulture;
    private string? loadError;
    private string? error;
    private bool loading = true;
    private bool denied;
    private bool editing;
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
        var listed = await LanguageService.ListAsync();
        loading = false;
        if (!listed.IsSuccess)
        {
            loadError = listed.GetDisplayMessage();
            return;
        }

        var shipped = await LanguageService.ListPackLanguagesAsync();
        if (!shipped.IsSuccess)
        {
            loadError = shipped.GetDisplayMessage();
            return;
        }

        loadError = null;
        languages = [.. listed.Value];
        packLanguages = [.. shipped.Value];
    }

    private async Task AddPackAsync(PackLanguage pack)
    {
        busy = true;
        var saved = await LanguageService.SaveAsync(new LanguageForm
        {
            Name = pack.Name,
            CultureCode = pack.CultureCode,
            IsRightToLeft = pack.IsRightToLeft,
            IsEnabled = true,
        });
        busy = false;
        if (!saved.IsSuccess)
        {
            Toasts.ShowFailure(saved);
            return;
        }

        Toasts.Success(T[LocalizeStrings.Languages.Added]);
        await LoadAsync();
    }

    private void NewLanguage()
    {
        form = new LanguageForm();
        suggestedName = null;
        error = null;
        editing = true;
    }

    private void Edit(LanguageModel language)
    {
        form = new LanguageForm
        {
            Id = language.Id,
            Name = language.Name,
            CultureCode = language.CultureCode,
            IsRightToLeft = language.IsRightToLeft,
            IsEnabled = language.IsEnabled,
            SortOrder = language.SortOrder,
        };
        error = null;
        editing = true;
    }

    private void CloseEditor() => editing = false;

    private void ApplyCultureDefaults()
    {
        if (form.Id != 0)
        {
            return;
        }

        bool nameFollowsCulture = string.IsNullOrWhiteSpace(form.Name) || form.Name == suggestedName;
        if (!CultureCodes.IsKnown(form.CultureCode))
        {
            if (nameFollowsCulture)
            {
                form.Name = "";
            }

            suggestedName = null;
            return;
        }

        string displayName = CultureCodes.DisplayName(form.CultureCode);
        if (nameFollowsCulture)
        {
            form.Name = displayName;
            form.IsRightToLeft = CultureCodes.IsRightToLeft(form.CultureCode);
        }

        suggestedName = displayName;
    }

    private async Task SaveAsync()
    {
        if (form.Id == 0 && string.IsNullOrWhiteSpace(form.Name) && CultureCodes.IsKnown(form.CultureCode))
        {
            form.Name = CultureCodes.DisplayName(form.CultureCode);
            form.IsRightToLeft = CultureCodes.IsRightToLeft(form.CultureCode);
        }

        busy = true;
        var saved = await LanguageService.SaveAsync(form);
        busy = false;
        if (!saved.IsSuccess)
        {
            error = saved.GetDisplayMessage();
            return;
        }

        editing = false;
        Toasts.Success(form.Id == 0 ? T[LocalizeStrings.Languages.Added] : T[LocalizeStrings.Languages.Saved]);
        await LoadAsync();
    }

    private async Task DeleteAsync(LanguageModel language)
    {
        bool confirmed = await Dialogs.ConfirmAsync(
            T[LocalizeStrings.Languages.DeleteTitle, language.Name],
            T[LocalizeStrings.Languages.DeleteBody],
            T[LocalizeStrings.Common.Delete],
            isDestructive: true);

        if (!confirmed)
        {
            return;
        }

        busy = true;
        var deleted = await LanguageService.DeleteAsync(language.Id);
        busy = false;
        if (!deleted.IsSuccess)
        {
            Toasts.ShowFailure(deleted);
            return;
        }

        Toasts.Success(T[LocalizeStrings.Languages.Deleted, language.Name]);
        await LoadAsync();
    }

    private async Task ResetAsync()
    {
        bool confirmed = await Dialogs.ConfirmAsync(
            T[LocalizeStrings.Languages.ResetTitle],
            T[LocalizeStrings.Languages.ResetBody],
            T[LocalizeStrings.Common.Reset],
            isDestructive: true);

        if (!confirmed)
        {
            return;
        }

        busy = true;
        var reset = await Strings.ResetToPacksAsync();
        busy = false;
        if (!reset.IsSuccess)
        {
            Toasts.ShowFailure(reset);
            return;
        }

        Toasts.Success(T[LocalizeStrings.Languages.Restored, reset.Value]);
    }

    private async Task ImportAsync(InputFileChangeEventArgs args)
    {
        var file = args.File;
        if (file.Size > 2 * 1024 * 1024)
        {
            Toasts.Error(T[LocalizeStrings.Languages.FileTooLarge]);
            return;
        }

        busy = true;
        try
        {
            await using var stream = file.OpenReadStream(2 * 1024 * 1024);
            using var reader = new StreamReader(stream);
            string json = await reader.ReadToEndAsync();
            var imported = await Strings.ImportAsync(json, importCulture);
            if (!imported.IsSuccess)
            {
                Toasts.ShowFailure(imported);
                return;
            }

            var result = imported.Value;
            string created = result.LanguageCreated ? T[LocalizeStrings.Languages.LanguageCreated] : "";
            Toasts.Success(T[LocalizeStrings.Languages.Imported, result.Added, result.Updated, created]);
            await LoadAsync();
        }
        finally
        {
            busy = false;
        }
    }
}