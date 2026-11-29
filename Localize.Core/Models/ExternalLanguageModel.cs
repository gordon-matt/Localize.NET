namespace Localize.Models;

/// <summary>One culture in an external folder.</summary>
/// <param name="CultureCode">The culture. Empty is the default file.</param>
/// <param name="Name">The name shown in the list.</param>
/// <param name="Translated">Keys this culture's files currently have.</param>
/// <param name="Missing">Keys found in the folder that this culture's files do not have.</param>
public sealed record ExternalLanguageModel(string CultureCode, string Name, int Translated, int Missing);
