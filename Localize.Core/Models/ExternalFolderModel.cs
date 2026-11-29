namespace Localize.Models;

/// <summary>One external folder in the current scope.</summary>
/// <param name="Id">The row id.</param>
/// <param name="Name">The name shown in the admin.</param>
/// <param name="Path">The stored path. A relative path is resolved from the content root.</param>
/// <param name="Languages">How many cultures were copied when the folder was added.</param>
/// <param name="Keys">How many distinct keys were copied. The same key in two languages counts once.</param>
public sealed record ExternalFolderModel(int Id, string Name, string Path, int Languages, int Keys);
