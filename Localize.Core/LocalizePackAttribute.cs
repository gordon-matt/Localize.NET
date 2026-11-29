namespace Localize;

/// <summary>
/// Marks an <see cref="ILanguagePack"/> that a referenced library wants the host to manage.
/// <c>AddLocalize</c> constructs the class and lists its keys in the string editor.
/// The class needs a public parameterless constructor. It can be public or internal.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class LocalizePackAttribute : Attribute;