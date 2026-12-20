using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace AyfaCare.Web.Infrastructure
{
    /// <summary>
    /// Single place that knows how to reach the database. Every query in the app goes through
    /// parameterised SqlCommands created here, so user input is never concatenated into SQL.
    /// </summary>
    public static class Db
    {
        private const string ConnectionName = "AyfaCare";

        // Optional per-machine override, set in the git-ignored Web.secrets.config,
        // e.g. to use SQL Server Express instead of the LocalDB default in Web.config.
        private const string OverrideKey = "ConnectionStrings:AyfaCare";

        private static string ConnectionString
        {
            get
            {
                string overrideValue = ConfigurationManager.AppSettings[OverrideKey];
                if (!string.IsNullOrWhiteSpace(overrideValue))
                    return overrideValue;

                var setting = ConfigurationManager.ConnectionStrings[ConnectionName];
                if (setting == null)
                    throw new ConfigurationErrorsException(
                        $"Connection string '{ConnectionName}' is missing. See README.md > Getting started.");
                return setting.ConnectionString;
            }
        }

        public static SqlConnection OpenConnection()
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        public static SqlCommand Command(SqlConnection connection, string sql, SqlTransaction transaction = null)
        {
            return new SqlCommand(sql, connection, transaction) { CommandType = CommandType.Text };
        }

        public static SqlCommand With(this SqlCommand command, string name, object value)
        {
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
            return command;
        }

        public static string GetStringOrNull(this IDataRecord record, string column)
        {
            object value = record[column];
            return value == DBNull.Value ? null : (string)value;
        }

        public static DateTime? GetDateOrNull(this IDataRecord record, string column)
        {
            object value = record[column];
            return value == DBNull.Value ? (DateTime?)null : (DateTime)value;
        }
    }
}
