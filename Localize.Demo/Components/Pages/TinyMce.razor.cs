using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Localize.Demo.Components.Pages;

public partial class TinyMce : IAsyncDisposable
{
    private const string HostId = "tinymce-host";

    [Inject]
    public IJSRuntime Js { get; set; } = default!;

    [Inject]
    public IWebHostEnvironment Host { get; set; } = default!;

    private IJSObjectReference? module;
    private string? scriptError;

    private string Culture { get; set; } = "";

    private string? PackCode { get; set; }

    private string? PackUrl { get; set; }

    private bool PackExists { get; set; }

    private string Summary =>
        Culture.Length == 0
            ? "No culture is selected."
            : $"The current culture is {Culture}.";

    protected override void OnInitialized()
    {
        Culture = CultureInfo.CurrentUICulture.Name;
        (PackCode, PackUrl, PackExists) = Resolve(Culture, Host.WebRootPath);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
        {
            return;
        }

        try
        {
            module = await Js.InvokeAsync<IJSObjectReference>("import", "./js/tinymce-demo.js");
            await module.InvokeVoidAsync("start", HostId, PackCode, PackUrl);
        }
        catch (JSException ex)
        {
            scriptError = ex.Message;
            StateHasChanged();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (module is null)
        {
            return;
        }

        try
        {
            await module.InvokeVoidAsync("stop");
            await module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is already gone.
        }
    }

    private static (string? Code, string? Url, bool Exists) Resolve(string culture, string webRoot)
    {
        if (culture.Length == 0
            || culture.Equals("en", StringComparison.OrdinalIgnoreCase)
            || culture.StartsWith("en-", StringComparison.OrdinalIgnoreCase))
        {
            return (null, null, true);
        }

        string directory = Path.Combine(webRoot, "js", "tinymce", "langs");
        foreach (string candidate in Candidates(culture))
        {
            if (File.Exists(Path.Combine(directory, candidate + ".js")))
            {
                return (candidate, "/js/tinymce/langs/" + candidate + ".js", true);
            }
        }

        return (culture, "/js/tinymce/langs/" + culture + ".js", false);
    }

    private static IEnumerable<string> Candidates(string culture)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (seen.Add(culture))
        {
            yield return culture;
        }

        string underscored = culture.Replace('-', '_');
        if (seen.Add(underscored))
        {
            yield return underscored;
        }

        CultureInfo? info = null;
        try
        {
            info = CultureInfo.GetCultureInfo(culture);
        }
        catch (CultureNotFoundException)
        {
            yield break;
        }

        while (info.Parent is { Name.Length: > 0 } parent)
        {
            if (seen.Add(parent.Name))
            {
                yield return parent.Name;
            }

            string parentUnderscored = parent.Name.Replace('-', '_');
            if (seen.Add(parentUnderscored))
            {
                yield return parentUnderscored;
            }

            info = parent;
        }
    }
}
