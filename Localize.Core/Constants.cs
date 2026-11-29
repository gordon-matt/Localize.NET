namespace Localize;

/// <summary>Table names, column lengths, and provider keys shared by every database package.</summary>
public static class Constants
{
    /// <summary>Database schema for providers that support one (SQL Server and PostgreSQL).</summary>
    public const string Schema = "localize";

    /// <summary>
    /// Prepended to every table name on providers without schemas. In MySQL a schema is a database,
    /// and SQLite has none, so the tables stay unqualified and are prefixed instead.
    /// </summary>
    public const string TablePrefix = "Localize_";

    /// <summary>Kept apart from the host's migrations history so both can share a database.</summary>
    public const string MigrationsHistoryTable = "__LocalizeMigrationsHistory";

    /// <summary>Table names before a provider prefix or schema is applied.</summary>
    public static class Tables
    {
        /// <summary>The language table. The value is <c>Languages</c>.</summary>
        public const string Languages = "Languages";

        /// <summary>The UI string table. The value is <c>LocalizableStrings</c>.</summary>
        public const string LocalizableStrings = "LocalizableStrings";

        /// <summary>The entity-field table. The value is <c>LocalizableProperties</c>.</summary>
        public const string LocalizableProperties = "LocalizableProperties";

        /// <summary>Folders the external editor writes. The value is <c>ExternalFolders</c>.</summary>
        public const string ExternalFolders = "ExternalFolders";

        /// <summary>The original text of an external folder, taken when the folder was added. The value is <c>ExternalStrings</c>.</summary>
        public const string ExternalStrings = "ExternalStrings";
    }

    /// <summary>Column lengths used by the entity maps.</summary>
    public static class MaxLengths
    {
        /// <summary>The longest scope id. The value is 64.</summary>
        public const int ScopeId = 64;

        /// <summary>The longest culture code. The value is 32.</summary>
        public const int CultureCode = 32;

        /// <summary>The longest language name. The value is 255.</summary>
        public const int Name = 255;

        /// <summary>
        /// Stays inside SQL Server's index key limit once the scope and culture columns are included.
        /// </summary>
        public const int TextKey = 400;

        /// <summary>The longest entity type name. The value is 256.</summary>
        public const int EntityType = 256;

        /// <summary>The longest entity id. The value is 64.</summary>
        public const int EntityId = 64;

        /// <summary>The longest property name. The value is 128.</summary>
        public const int Property = 128;

        /// <summary>The longest external folder path. The value is 1024.</summary>
        public const int Path = 1024;

        /// <summary>The longest path of a file inside an external folder. The value is 500.</summary>
        public const int RelativePath = 500;

        /// <summary>The longest JSON path of an external key. The value is 2000.</summary>
        public const int KeyPath = 2000;

        /// <summary>The length of a lowercase SHA-256 hex fingerprint. The value is 64.</summary>
        public const int Fingerprint = 64;
    }

    /// <summary>The provider names a context factory reports. Each value matches the constant below.</summary>
    public static class DatabaseProviders
    {
        /// <summary>The MySQL provider name. The value is <c>MySql</c>.</summary>
        public const string MySql = "MySql";

        /// <summary>The PostgreSQL provider name. The value is <c>Npgsql</c>.</summary>
        public const string Npgsql = "Npgsql";

        /// <summary>The SQLite provider name. The value is <c>Sqlite</c>.</summary>
        public const string Sqlite = "Sqlite";

        /// <summary>The SQL Server provider name. The value is <c>SqlServer</c>.</summary>
        public const string SqlServer = "SqlServer";
    }
}