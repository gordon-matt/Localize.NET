namespace Localize;

/// <summary>
/// Catalog keys for the Localize admin. Each value is a key, not the English text.
/// The invariant text lives in the language pack shipped with Localize.Components.
/// </summary>
public static class LocalizeStrings
{
    /// <summary>Key prefix. The value is <c>Localize/</c>.</summary>
    public const string Prefix = "Localize/";

    /// <summary>Words used on more than one page.</summary>
    public static class Common
    {
        /// <summary>Catalog key <c>Localize/Common.Loading</c>.</summary>
        public const string Loading = Prefix + "Common.Loading";

        /// <summary>Catalog key <c>Localize/Common.Add</c>.</summary>
        public const string Add = Prefix + "Common.Add";

        /// <summary>Catalog key <c>Localize/Common.Save</c>.</summary>
        public const string Save = Prefix + "Common.Save";

        /// <summary>Catalog key <c>Localize/Common.Delete</c>.</summary>
        public const string Delete = Prefix + "Common.Delete";

        /// <summary>Catalog key <c>Localize/Common.Edit</c>.</summary>
        public const string Edit = Prefix + "Common.Edit";

        /// <summary>Catalog key <c>Localize/Common.Back</c>.</summary>
        public const string Back = Prefix + "Common.Back";

        /// <summary>Catalog key <c>Localize/Common.Name</c>.</summary>
        public const string Name = Prefix + "Common.Name";

        /// <summary>Catalog key <c>Localize/Common.Strings</c>.</summary>
        public const string Strings = Prefix + "Common.Strings";

        /// <summary>Catalog key <c>Localize/Common.Languages</c>.</summary>
        public const string Languages = Prefix + "Common.Languages";

        /// <summary>Catalog key <c>Localize/Common.Key</c>.</summary>
        public const string Key = Prefix + "Common.Key";

        /// <summary>Catalog key <c>Localize/Common.Default</c>.</summary>
        public const string Default = Prefix + "Common.Default";

        /// <summary>Catalog key <c>Localize/Common.DefaultCode</c>.</summary>
        public const string DefaultCode = Prefix + "Common.DefaultCode";

        /// <summary>Catalog key <c>Localize/Common.Missing</c>.</summary>
        public const string Missing = Prefix + "Common.Missing";

        /// <summary>Catalog key <c>Localize/Common.Reset</c>.</summary>
        public const string Reset = Prefix + "Common.Reset";

        /// <summary>Catalog key <c>Localize/Common.Remove</c>.</summary>
        public const string Remove = Prefix + "Common.Remove";

        /// <summary>Catalog key <c>Localize/Common.Home</c>.</summary>
        public const string Home = Prefix + "Common.Home";

        /// <summary>Catalog key <c>Localize/Common.Export</c>.</summary>
        public const string Export = Prefix + "Common.Export";

        /// <summary>Catalog key <c>Localize/Common.External</c>.</summary>
        public const string External = Prefix + "Common.External";

        /// <summary>Catalog key <c>Localize/Common.File</c>.</summary>
        public const string File = Prefix + "Common.File";

        /// <summary>Catalog key <c>Localize/Common.Text</c>.</summary>
        public const string Text = Prefix + "Common.Text";

        /// <summary>Catalog key <c>Localize/Common.Show</c>.</summary>
        public const string Show = Prefix + "Common.Show";

        /// <summary>Catalog key <c>Localize/Common.All</c>.</summary>
        public const string All = Prefix + "Common.All";

        /// <summary>Catalog key <c>Localize/Common.Original</c>.</summary>
        public const string Original = Prefix + "Common.Original";

        /// <summary>Catalog key <c>Localize/Common.Empty</c>.</summary>
        public const string Empty = Prefix + "Common.Empty";

        /// <summary>Catalog key <c>Localize/Common.MissingSentence</c>.</summary>
        public const string MissingSentence = Prefix + "Common.MissingSentence";

        /// <summary>Catalog key <c>Localize/Common.NoDefault</c>.</summary>
        public const string NoDefault = Prefix + "Common.NoDefault";

        /// <summary>Catalog key <c>Localize/Common.FolderWord</c>.</summary>
        public const string FolderWord = Prefix + "Common.FolderWord";
    }

    /// <summary>The culture dropdown.</summary>
    public static class Picker
    {
        /// <summary>Catalog key <c>Localize/Picker.Language</c>.</summary>
        public const string Language = Prefix + "Picker.Language";

        /// <summary>Catalog key <c>Localize/Picker.Region</c>.</summary>
        public const string Region = Prefix + "Picker.Region";

        /// <summary>Catalog key <c>Localize/Picker.AnyRegion</c>.</summary>
        public const string AnyRegion = Prefix + "Picker.AnyRegion";

        /// <summary>Catalog key <c>Localize/Picker.ChooseLanguage</c>.</summary>
        public const string ChooseLanguage = Prefix + "Picker.ChooseLanguage";
    }

    /// <summary>The languages page.</summary>
    public static class Languages
    {
        /// <summary>Catalog key <c>Localize/Languages.Description</c>.</summary>
        public const string Description = Prefix + "Languages.Description";

        /// <summary>Catalog key <c>Localize/Languages.DeniedTitle</c>.</summary>
        public const string DeniedTitle = Prefix + "Languages.DeniedTitle";

        /// <summary>Catalog key <c>Localize/Languages.DeniedBody</c>.</summary>
        public const string DeniedBody = Prefix + "Languages.DeniedBody";

        /// <summary>Catalog key <c>Localize/Languages.LoadFailed</c>.</summary>
        public const string LoadFailed = Prefix + "Languages.LoadFailed";

        /// <summary>Catalog key <c>Localize/Languages.Import</c>.</summary>
        public const string Import = Prefix + "Languages.Import";

        /// <summary>Catalog key <c>Localize/Languages.ImportPlaceholder</c>.</summary>
        public const string ImportPlaceholder = Prefix + "Languages.ImportPlaceholder";

        /// <summary>Catalog key <c>Localize/Languages.ImportHint</c>.</summary>
        public const string ImportHint = Prefix + "Languages.ImportHint";

        /// <summary>Catalog key <c>Localize/Languages.New</c>.</summary>
        public const string New = Prefix + "Languages.New";

        /// <summary>Catalog key <c>Localize/Languages.ResetStrings</c>.</summary>
        public const string ResetStrings = Prefix + "Languages.ResetStrings";

        /// <summary>Catalog key <c>Localize/Languages.NoneTitle</c>.</summary>
        public const string NoneTitle = Prefix + "Languages.NoneTitle";

        /// <summary>Catalog key <c>Localize/Languages.NoneBody</c>.</summary>
        public const string NoneBody = Prefix + "Languages.NoneBody";

        /// <summary>Catalog key <c>Localize/Languages.Culture</c>.</summary>
        public const string Culture = Prefix + "Languages.Culture";

        /// <summary>Catalog key <c>Localize/Languages.Order</c>.</summary>
        public const string Order = Prefix + "Languages.Order";

        /// <summary>Catalog key <c>Localize/Languages.Direction</c>.</summary>
        public const string Direction = Prefix + "Languages.Direction";

        /// <summary>Catalog key <c>Localize/Languages.State</c>.</summary>
        public const string State = Prefix + "Languages.State";

        /// <summary>Catalog key <c>Localize/Languages.RightToLeft</c>.</summary>
        public const string RightToLeft = Prefix + "Languages.RightToLeft";

        /// <summary>Catalog key <c>Localize/Languages.LeftToRight</c>.</summary>
        public const string LeftToRight = Prefix + "Languages.LeftToRight";

        /// <summary>Catalog key <c>Localize/Languages.Enabled</c>.</summary>
        public const string Enabled = Prefix + "Languages.Enabled";

        /// <summary>Catalog key <c>Localize/Languages.Off</c>.</summary>
        public const string Off = Prefix + "Languages.Off";

        /// <summary>Catalog key <c>Localize/Languages.AvailableTitle</c>.</summary>
        public const string AvailableTitle = Prefix + "Languages.AvailableTitle";

        /// <summary>Catalog key <c>Localize/Languages.AvailableHint</c>.</summary>
        public const string AvailableHint = Prefix + "Languages.AvailableHint";

        /// <summary>Catalog key <c>Localize/Languages.Libraries</c>.</summary>
        public const string Libraries = Prefix + "Languages.Libraries";

        /// <summary>Catalog key <c>Localize/Languages.Keys</c>.</summary>
        public const string Keys = Prefix + "Languages.Keys";

        /// <summary>Catalog key <c>Localize/Languages.Edit</c>.</summary>
        public const string Edit = Prefix + "Languages.Edit";

        /// <summary>Catalog key <c>Localize/Languages.CultureCode</c>.</summary>
        public const string CultureCode = Prefix + "Languages.CultureCode";

        /// <summary>Catalog key <c>Localize/Languages.CultureHint</c>.</summary>
        public const string CultureHint = Prefix + "Languages.CultureHint";

        /// <summary>Catalog key <c>Localize/Languages.NamePlaceholder</c>.</summary>
        public const string NamePlaceholder = Prefix + "Languages.NamePlaceholder";

        /// <summary>Catalog key <c>Localize/Languages.SortOrder</c>.</summary>
        public const string SortOrder = Prefix + "Languages.SortOrder";

        /// <summary>Catalog key <c>Localize/Languages.EnabledHint</c>.</summary>
        public const string EnabledHint = Prefix + "Languages.EnabledHint";

        /// <summary>Catalog key <c>Localize/Languages.Added</c>.</summary>
        public const string Added = Prefix + "Languages.Added";

        /// <summary>Catalog key <c>Localize/Languages.Saved</c>.</summary>
        public const string Saved = Prefix + "Languages.Saved";

        /// <summary>Catalog key <c>Localize/Languages.DeleteTitle</c>. The text has <c>{0}</c>.</summary>
        public const string DeleteTitle = Prefix + "Languages.DeleteTitle";

        /// <summary>Catalog key <c>Localize/Languages.DeleteBody</c>.</summary>
        public const string DeleteBody = Prefix + "Languages.DeleteBody";

        /// <summary>Catalog key <c>Localize/Languages.Deleted</c>. The text has <c>{0}</c>.</summary>
        public const string Deleted = Prefix + "Languages.Deleted";

        /// <summary>Catalog key <c>Localize/Languages.ResetTitle</c>.</summary>
        public const string ResetTitle = Prefix + "Languages.ResetTitle";

        /// <summary>Catalog key <c>Localize/Languages.ResetBody</c>.</summary>
        public const string ResetBody = Prefix + "Languages.ResetBody";

        /// <summary>Catalog key <c>Localize/Languages.Restored</c>. The text has <c>{0}</c>.</summary>
        public const string Restored = Prefix + "Languages.Restored";

        /// <summary>Catalog key <c>Localize/Languages.FileTooLarge</c>.</summary>
        public const string FileTooLarge = Prefix + "Languages.FileTooLarge";

        /// <summary>Catalog key <c>Localize/Languages.LanguageCreated</c>.</summary>
        public const string LanguageCreated = Prefix + "Languages.LanguageCreated";

        /// <summary>Catalog key <c>Localize/Languages.Imported</c>. The text has <c>{0}</c>, <c>{1}</c>, and <c>{2}</c>.</summary>
        public const string Imported = Prefix + "Languages.Imported";
    }

    /// <summary>The string editor.</summary>
    public static class Editor
    {
        /// <summary>Catalog key <c>Localize/Editor.DeniedTitle</c>.</summary>
        public const string DeniedTitle = Prefix + "Editor.DeniedTitle";

        /// <summary>Catalog key <c>Localize/Editor.DeniedBody</c>.</summary>
        public const string DeniedBody = Prefix + "Editor.DeniedBody";

        /// <summary>Catalog key <c>Localize/Editor.LoadFailed</c>.</summary>
        public const string LoadFailed = Prefix + "Editor.LoadFailed";

        /// <summary>Catalog key <c>Localize/Editor.Search</c>.</summary>
        public const string Search = Prefix + "Editor.Search";

        /// <summary>Catalog key <c>Localize/Editor.NoneTitle</c>.</summary>
        public const string NoneTitle = Prefix + "Editor.NoneTitle";

        /// <summary>Catalog key <c>Localize/Editor.NothingMatches</c>.</summary>
        public const string NothingMatches = Prefix + "Editor.NothingMatches";

        /// <summary>Catalog key <c>Localize/Editor.NoneBody</c>.</summary>
        public const string NoneBody = Prefix + "Editor.NoneBody";

        /// <summary>Catalog key <c>Localize/Editor.BackToLanguages</c>.</summary>
        public const string BackToLanguages = Prefix + "Editor.BackToLanguages";

        /// <summary>Catalog key <c>Localize/Editor.DefaultText</c>.</summary>
        public const string DefaultText = Prefix + "Editor.DefaultText";

        /// <summary>Catalog key <c>Localize/Editor.FallsBack</c>.</summary>
        public const string FallsBack = Prefix + "Editor.FallsBack";

        /// <summary>Catalog key <c>Localize/Editor.DefaultTitle</c>.</summary>
        public const string DefaultTitle = Prefix + "Editor.DefaultTitle";

        /// <summary>Catalog key <c>Localize/Editor.CultureTitle</c>. The text has <c>{0}</c>.</summary>
        public const string CultureTitle = Prefix + "Editor.CultureTitle";

        /// <summary>Catalog key <c>Localize/Editor.DefaultDescription</c>.</summary>
        public const string DefaultDescription = Prefix + "Editor.DefaultDescription";

        /// <summary>Catalog key <c>Localize/Editor.CultureDescription</c>.</summary>
        public const string CultureDescription = Prefix + "Editor.CultureDescription";

        /// <summary>Catalog key <c>Localize/Editor.EmptyHint</c>.</summary>
        public const string EmptyHint = Prefix + "Editor.EmptyHint";

        /// <summary>Catalog key <c>Localize/Editor.Saved</c>.</summary>
        public const string Saved = Prefix + "Editor.Saved";

        /// <summary>Catalog key <c>Localize/Editor.DeleteTitle</c>.</summary>
        public const string DeleteTitle = Prefix + "Editor.DeleteTitle";

        /// <summary>Catalog key <c>Localize/Editor.DeleteDefault</c>.</summary>
        public const string DeleteDefault = Prefix + "Editor.DeleteDefault";

        /// <summary>Catalog key <c>Localize/Editor.DeleteCulture</c>.</summary>
        public const string DeleteCulture = Prefix + "Editor.DeleteCulture";

        /// <summary>Catalog key <c>Localize/Editor.Deleted</c>.</summary>
        public const string Deleted = Prefix + "Editor.Deleted";
    }

    /// <summary>The external folder list.</summary>
    public static class External
    {
        /// <summary>Catalog key <c>Localize/External.Title</c>.</summary>
        public const string Title = Prefix + "External.Title";

        /// <summary>Catalog key <c>Localize/External.Description</c>.</summary>
        public const string Description = Prefix + "External.Description";

        /// <summary>Catalog key <c>Localize/External.DeniedTitle</c>.</summary>
        public const string DeniedTitle = Prefix + "External.DeniedTitle";

        /// <summary>Catalog key <c>Localize/External.DeniedBody</c>.</summary>
        public const string DeniedBody = Prefix + "External.DeniedBody";

        /// <summary>Catalog key <c>Localize/External.LoadFailed</c>.</summary>
        public const string LoadFailed = Prefix + "External.LoadFailed";

        /// <summary>Catalog key <c>Localize/External.AddFolder</c>.</summary>
        public const string AddFolder = Prefix + "External.AddFolder";

        /// <summary>Catalog key <c>Localize/External.PathPlaceholder</c>.</summary>
        public const string PathPlaceholder = Prefix + "External.PathPlaceholder";

        /// <summary>Catalog key <c>Localize/External.PathHint</c>.</summary>
        public const string PathHint = Prefix + "External.PathHint";

        /// <summary>Catalog key <c>Localize/External.NoneTitle</c>.</summary>
        public const string NoneTitle = Prefix + "External.NoneTitle";

        /// <summary>Catalog key <c>Localize/External.NoneBody</c>.</summary>
        public const string NoneBody = Prefix + "External.NoneBody";

        /// <summary>Catalog key <c>Localize/External.Folder</c>.</summary>
        public const string Folder = Prefix + "External.Folder";

        /// <summary>Catalog key <c>Localize/External.Added</c>. The text has <c>{0}</c>.</summary>
        public const string Added = Prefix + "External.Added";

        /// <summary>Catalog key <c>Localize/External.RemoveTitle</c>. The text has <c>{0}</c>.</summary>
        public const string RemoveTitle = Prefix + "External.RemoveTitle";

        /// <summary>Catalog key <c>Localize/External.RemoveBody</c>.</summary>
        public const string RemoveBody = Prefix + "External.RemoveBody";

        /// <summary>Catalog key <c>Localize/External.Removed</c>. The text has <c>{0}</c>.</summary>
        public const string Removed = Prefix + "External.Removed";

        /// <summary>Catalog key <c>Localize/External.EditTitle</c>.</summary>
        public const string EditTitle = Prefix + "External.EditTitle";

        /// <summary>Catalog key <c>Localize/External.NoFiles</c>.</summary>
        public const string NoFiles = Prefix + "External.NoFiles";

        /// <summary>Catalog key <c>Localize/External.DefaultLanguage</c>.</summary>
        public const string DefaultLanguage = Prefix + "External.DefaultLanguage";

        /// <summary>Catalog key <c>Localize/External.DefaultHint</c>. The text has <c>{0}</c>.</summary>
        public const string DefaultHint = Prefix + "External.DefaultHint";

        /// <summary>Catalog key <c>Localize/External.DefaultSaved</c>. The text has <c>{0}</c>.</summary>
        public const string DefaultSaved = Prefix + "External.DefaultSaved";
    }

    /// <summary>One external folder.</summary>
    public static class Folder
    {
        /// <summary>Catalog key <c>Localize/Folder.Title</c>.</summary>
        public const string Title = Prefix + "Folder.Title";

        /// <summary>Catalog key <c>Localize/Folder.Description</c>.</summary>
        public const string Description = Prefix + "Folder.Description";

        /// <summary>Catalog key <c>Localize/Folder.LoadFailed</c>.</summary>
        public const string LoadFailed = Prefix + "Folder.LoadFailed";

        /// <summary>Catalog key <c>Localize/Folder.NotOnDisk</c>.</summary>
        public const string NotOnDisk = Prefix + "Folder.NotOnDisk";

        /// <summary>Catalog key <c>Localize/Folder.NoneTitle</c>.</summary>
        public const string NoneTitle = Prefix + "Folder.NoneTitle";

        /// <summary>Catalog key <c>Localize/Folder.ResetToDefault</c>.</summary>
        public const string ResetToDefault = Prefix + "Folder.ResetToDefault";

        /// <summary>Catalog key <c>Localize/Folder.Language</c>.</summary>
        public const string Language = Prefix + "Folder.Language";

        /// <summary>Catalog key <c>Localize/Folder.Translated</c>.</summary>
        public const string Translated = Prefix + "Folder.Translated";

        /// <summary>Catalog key <c>Localize/Folder.ResetTitle</c>.</summary>
        public const string ResetTitle = Prefix + "Folder.ResetTitle";

        /// <summary>Catalog key <c>Localize/Folder.ResetBody</c>.</summary>
        public const string ResetBody = Prefix + "Folder.ResetBody";

        /// <summary>Catalog key <c>Localize/Folder.ResetDone</c>.</summary>
        public const string ResetDone = Prefix + "Folder.ResetDone";
    }

    /// <summary>Strings inside one external language file.</summary>
    public static class Files
    {
        /// <summary>Catalog key <c>Localize/Files.DeniedTitle</c>.</summary>
        public const string DeniedTitle = Prefix + "Files.DeniedTitle";

        /// <summary>Catalog key <c>Localize/Files.DeniedBody</c>.</summary>
        public const string DeniedBody = Prefix + "Files.DeniedBody";

        /// <summary>Catalog key <c>Localize/Files.Title</c>.</summary>
        public const string Title = Prefix + "Files.Title";

        /// <summary>Catalog key <c>Localize/Files.Heading</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string Heading = Prefix + "Files.Heading";

        /// <summary>Catalog key <c>Localize/Files.ReferenceDescription</c>.</summary>
        public const string ReferenceDescription = Prefix + "Files.ReferenceDescription";

        /// <summary>Catalog key <c>Localize/Files.OtherDescription</c>.</summary>
        public const string OtherDescription = Prefix + "Files.OtherDescription";

        /// <summary>Catalog key <c>Localize/Files.NothingMissing</c>.</summary>
        public const string NothingMissing = Prefix + "Files.NothingMissing";

        /// <summary>Catalog key <c>Localize/Files.UseOriginal</c>.</summary>
        public const string UseOriginal = Prefix + "Files.UseOriginal";

        /// <summary>Catalog key <c>Localize/Files.Hint</c>.</summary>
        public const string Hint = Prefix + "Files.Hint";
    }

    /// <summary>Sentences returned to the admin when a save or import cannot be completed.</summary>
    public static class Errors
    {
        /// <summary>Catalog key <c>Localize/Errors.AlreadyInList</c>. The text has <c>{0}</c>.</summary>
        public const string AlreadyInList = Prefix + "Errors.AlreadyInList";

        /// <summary>Catalog key <c>Localize/Errors.DefaultCultureUnknown</c>.</summary>
        public const string DefaultCultureUnknown = Prefix + "Errors.DefaultCultureUnknown";

        /// <summary>Catalog key <c>Localize/Errors.NotInList</c>.</summary>
        public const string NotInList = Prefix + "Errors.NotInList";

        /// <summary>Catalog key <c>Localize/Errors.ChooseCulture</c>.</summary>
        public const string ChooseCulture = Prefix + "Errors.ChooseCulture";

        /// <summary>Catalog key <c>Localize/Errors.UnknownCulture</c>.</summary>
        public const string UnknownCulture = Prefix + "Errors.UnknownCulture";

        /// <summary>Catalog key <c>Localize/Errors.CultureTooLong</c>.</summary>
        public const string CultureTooLong = Prefix + "Errors.CultureTooLong";

        /// <summary>Catalog key <c>Localize/Errors.NameRequired</c>.</summary>
        public const string NameRequired = Prefix + "Errors.NameRequired";

        /// <summary>Catalog key <c>Localize/Errors.NameTooLong</c>.</summary>
        public const string NameTooLong = Prefix + "Errors.NameTooLong";

        /// <summary>Catalog key <c>Localize/Errors.KeyRequired</c>.</summary>
        public const string KeyRequired = Prefix + "Errors.KeyRequired";

        /// <summary>Catalog key <c>Localize/Errors.KeyTooLong</c>.</summary>
        public const string KeyTooLong = Prefix + "Errors.KeyTooLong";

        /// <summary>Catalog key <c>Localize/Errors.DefaultEmpty</c>.</summary>
        public const string DefaultEmpty = Prefix + "Errors.DefaultEmpty";

        /// <summary>Catalog key <c>Localize/Errors.NotStored</c>.</summary>
        public const string NotStored = Prefix + "Errors.NotStored";

        /// <summary>Catalog key <c>Localize/Errors.FileUnreadable</c>.</summary>
        public const string FileUnreadable = Prefix + "Errors.FileUnreadable";

        /// <summary>Catalog key <c>Localize/Errors.EnterPath</c>.</summary>
        public const string EnterPath = Prefix + "Errors.EnterPath";

        /// <summary>Catalog key <c>Localize/Errors.PathInvalid</c>.</summary>
        public const string PathInvalid = Prefix + "Errors.PathInvalid";

        /// <summary>Catalog key <c>Localize/Errors.PathMissing</c>.</summary>
        public const string PathMissing = Prefix + "Errors.PathMissing";

        /// <summary>Catalog key <c>Localize/Errors.PathTooLong</c>.</summary>
        public const string PathTooLong = Prefix + "Errors.PathTooLong";

        /// <summary>Catalog key <c>Localize/Errors.AlreadyListed</c>.</summary>
        public const string AlreadyListed = Prefix + "Errors.AlreadyListed";

        /// <summary>Catalog key <c>Localize/Errors.FolderUnreadable</c>.</summary>
        public const string FolderUnreadable = Prefix + "Errors.FolderUnreadable";

        /// <summary>Catalog key <c>Localize/Errors.NoLanguageFiles</c>.</summary>
        public const string NoLanguageFiles = Prefix + "Errors.NoLanguageFiles";

        /// <summary>Catalog key <c>Localize/Errors.EntryPathTooLong</c>. The text has <c>{0}</c>.</summary>
        public const string EntryPathTooLong = Prefix + "Errors.EntryPathTooLong";

        /// <summary>Catalog key <c>Localize/Errors.EntryKeyTooLong</c>. The text has <c>{0}</c>.</summary>
        public const string EntryKeyTooLong = Prefix + "Errors.EntryKeyTooLong";

        /// <summary>Catalog key <c>Localize/Errors.OriginalsFailed</c>.</summary>
        public const string OriginalsFailed = Prefix + "Errors.OriginalsFailed";

        /// <summary>Catalog key <c>Localize/Errors.LanguageMissing</c>.</summary>
        public const string LanguageMissing = Prefix + "Errors.LanguageMissing";

        /// <summary>Catalog key <c>Localize/Errors.StringMissing</c>.</summary>
        public const string StringMissing = Prefix + "Errors.StringMissing";

        /// <summary>Catalog key <c>Localize/Errors.FolderMissing</c>.</summary>
        public const string FolderMissing = Prefix + "Errors.FolderMissing";
    }
}
