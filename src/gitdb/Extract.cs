using System;
using System.Data;
using System.Data.SQLite;
using Dapper;

namespace GitDB
{
    static class Extract
    {
        class DatabaseVersion
        {
            public long Version { get; set; }

            public DateTime CreatedUtc { get; set; }
        }

        private const int _SupportedVersion = 1;

        public static IDbConnection Open(string fileName)
        {
            var connectionString = new SQLiteConnectionStringBuilder() {
                DataSource =    fileName,
                ReadOnly =      true,
                FailIfMissing = true,
            }.ConnectionString;

            var result = new SQLiteConnection(connectionString);
            result.Open();

            return result;
        }

        public static string FindReasonToReject(IDbConnection connection, int maxAgeHours)
        {
            string result = null;

            try {
                var databaseVersion = connection.QueryFirstOrDefault<DatabaseVersion>(@"
                    SELECT [Version]
                          ,[CreatedUtc]
                    FROM   [DatabaseVersion]
                ");

                if(databaseVersion == null) {
                    result = "it does not have a version number";
                } else if(databaseVersion.Version != _SupportedVersion) {
                    result = $"it is version {databaseVersion.Version}, only version {_SupportedVersion} is supported";
                } else if(DateTime.UtcNow - databaseVersion.CreatedUtc > TimeSpan.FromHours(maxAgeHours)) {
                    result = $"it was created at {databaseVersion.CreatedUtc:yyyy-MM-dd HH:mm:ss} UTC, which is more than {maxAgeHours} hours ago";
                }
            } catch(SQLiteException ex) {
                result = $"its version could not be read: {ex.Message}";
            }

            return result;
        }
    }
}
