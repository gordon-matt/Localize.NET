namespace Localize.Models;

/// <summary>What one import wrote into the current scope.</summary>
/// <param name="Added">Rows inserted.</param>
/// <param name="Updated">Rows whose text changed.</param>
/// <param name="Skipped">Keys that were blank, too long, unchanged, null, or unknown when only known keys are imported.</param>
/// <param name="LanguageCreated"><see langword="true"/> when the culture was added to the scope, switched off.</param>
public sealed record ImportResult(int Added, int Updated, int Skipped, bool LanguageCreated);
