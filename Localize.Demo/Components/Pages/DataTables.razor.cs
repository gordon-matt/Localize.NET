using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Localize.Demo.Components.Pages;

public partial class DataTables : IAsyncDisposable
{
    private const string HostId = "datatables-host";

    [Inject]
    public IJSRuntime Js { get; set; } = default!;

    [Inject]
    public IWebHostEnvironment Host { get; set; } = default!;

    private IJSObjectReference? module;
    private string? scriptError;

    private string Culture { get; set; } = "";

    private string? PackUrl { get; set; }

    private bool PackExists { get; set; }

    private string Summary =>
        Culture.Length == 0
            ? "No culture is selected."
            : $"The current culture is {Culture}.";

    protected override void OnInitialized()
    {
        Culture = CultureInfo.CurrentUICulture.Name;
        (PackUrl, PackExists) = Resolve(Culture, Host.WebRootPath);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
        {
            return;
        }

        try
        {
            module = await Js.InvokeAsync<IJSObjectReference>("import", "./js/datatables-demo.js");
            await module.InvokeVoidAsync("start", HostId, PackUrl);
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

    private static (string? Url, bool Exists) Resolve(string culture, string webRoot)
    {
        if (culture.Length == 0
            || culture.Equals("en", StringComparison.OrdinalIgnoreCase)
            || culture.StartsWith("en-", StringComparison.OrdinalIgnoreCase))
        {
            return (null, true);
        }

        string directory = Path.Combine(webRoot, "lib", "datatables.net-plugins", "i18n");
        List<string> files = Directory.Exists(directory)
            ? Directory.GetFiles(directory, "*.json")
                .Select(Path.GetFileNameWithoutExtension)
                .OfType<string>()
                .ToList()
            : [];

        foreach (string candidate in Candidates(culture))
        {
            string? match = files.FirstOrDefault(file => file.Equals(candidate, StringComparison.OrdinalIgnoreCase));
            if (match is not null)
            {
                return (Url(match), true);
            }
        }

        string language = culture.Split('-', 2)[0];
        List<string> regional = files
            .Where(file => file.StartsWith(language + "-", StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (regional.Count == 1)
        {
            return (Url(regional[0]), true);
        }

        return (Url(culture), false);
    }

    private static string Url(string file) => "/lib/datatables.net-plugins/i18n/" + file + ".json";

    private static IEnumerable<string> Candidates(string culture)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (seen.Add(culture))
        {
            yield return culture;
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

            info = parent;
        }
    }
}
