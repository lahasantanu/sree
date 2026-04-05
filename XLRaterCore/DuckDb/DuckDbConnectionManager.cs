using System;
using DuckDB.NET.Data;

namespace XLRaterCore.DuckDB
{
    /// <summary>
    /// Manages the DuckDB connection used by the add-in.
    /// A single in-memory database is shared across the session.
    /// </summary>
    public static class DuckDbConnectionManager
    {
        private static DuckDBConnection _connection;
        private static readonly object _lock = new object();

        /// <summary>
        /// Returns the active DuckDB connection.
        /// If none exists, a new in-memory database is created.
        /// </summary>
        public static DuckDBConnection GetConnection()
        {
            if (_connection != null)
                return _connection;

            lock (_lock)
            {
                if (_connection == null)
                {
                    _connection = new DuckDBConnection("DataSource=:memory:");
                    _connection.Open();
                }
            }

            return _connection;
        }

        /// <summary>
        /// Closes and disposes the database connection.
        /// </summary>
        public static void Shutdown()
        {
            lock (_lock)
            {
                if (_connection != null)
                {
                    _connection.Close();
                    _connection.Dispose();
                    _connection = null;
                }
            }
        }

        /// <summary>
        /// Executes a simple SQL command without returning results.
        /// Useful for CREATE / DROP / PRAGMA.
        /// </summary>
        public static void ExecuteNonQuery(string sql)
        {
            var conn = GetConnection();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
        }
    }
}