using System;
using System.Data;
using DuckDB.NET.Data;

namespace XLRaterCore.DuckDB
{
    /// <summary>
    /// Executes SQL queries against DuckDB.
    /// </summary>
    public static class DuckDbQueryExecutor
    {
        /// <summary>
        /// Execute a query and return results as DataTable
        /// </summary>
        public static DataTable ExecuteQuery(string sql)
        {
            DuckDBConnection conn = DuckDbConnectionManager.GetConnection();

            DuckDBCommand cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            DuckDBDataReader reader = cmd.ExecuteReader();

            DataTable table = new DataTable();
            table.Load(reader);

            reader.Close();
            cmd.Dispose();

            return table;
        }

        /// <summary>
        /// Execute query returning a single value
        /// </summary>
        public static object ExecuteScalar(string sql)
        {
            DuckDBConnection conn = DuckDbConnectionManager.GetConnection();

            DuckDBCommand cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            object result = cmd.ExecuteScalar();

            cmd.Dispose();

            return result;
        }

        /// <summary>
        /// Execute SQL without returning data
        /// </summary>
        public static void ExecuteNonQuery(string sql)
        {
            DuckDBConnection conn = DuckDbConnectionManager.GetConnection();

            DuckDBCommand cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            cmd.ExecuteNonQuery();

            cmd.Dispose();
        }

        /// <summary>
        /// Get schema information for a query
        /// </summary>
        public static DataTable GetSchema(string sql)
        {
            DuckDBConnection conn = DuckDbConnectionManager.GetConnection();

            DuckDBCommand cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            DuckDBDataReader reader = cmd.ExecuteReader(CommandBehavior.SchemaOnly);

            DataTable schema = reader.GetSchemaTable();

            reader.Close();
            cmd.Dispose();

            return schema;
        }
    }
}