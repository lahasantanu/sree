using System;
using System.Data;
using DuckDB.NET.Data;

namespace XLRaterCore.DuckDB
{
    /// <summary>
    /// Registers tables inside DuckDB so they can be queried.
    /// </summary>
    public static class DuckDbTableRegistry
    {
        /// <summary>
        /// Register a DataTable as a DuckDB table.
        /// </summary>
        public static void RegisterDataTable(string tableName, DataTable table)
        {
            if (string.IsNullOrEmpty(tableName))
                throw new ArgumentException("tableName cannot be null");

            if (table == null)
                throw new ArgumentNullException("table");

            DuckDBConnection conn = DuckDbConnectionManager.GetConnection();

            DropTableIfExists(tableName);

            CreateTableFromSchema(conn, tableName, table);

            InsertRows(conn, tableName, table);
        }

        /// <summary>
        /// Drop table if it already exists
        /// </summary>
        public static void DropTableIfExists(string tableName)
        {
            string sql = "DROP TABLE IF EXISTS \"" + tableName + "\"";
            DuckDbQueryExecutor.ExecuteNonQuery(sql);
        }

        private static void CreateTableFromSchema(
            DuckDBConnection conn,
            string tableName,
            DataTable table)
        {
            System.Text.StringBuilder sql =
                new System.Text.StringBuilder();

            sql.Append("CREATE TABLE \"");
            sql.Append(tableName);
            sql.Append("\" (");

            for (int i = 0; i < table.Columns.Count; i++)
            {
                DataColumn col = table.Columns[i];

                sql.Append("\"");
                sql.Append(col.ColumnName);
                sql.Append("\" ");
                sql.Append(GetDuckDbType(col.DataType));

                if (i < table.Columns.Count - 1)
                    sql.Append(",");
            }

            sql.Append(")");

            DuckDbQueryExecutor.ExecuteNonQuery(sql.ToString());
        }

        private static void InsertRows(
            DuckDBConnection conn,
            string tableName,
            DataTable table)
        {
            foreach (DataRow row in table.Rows)
            {
                System.Text.StringBuilder sql =
                    new System.Text.StringBuilder();

                sql.Append("INSERT INTO \"");
                sql.Append(tableName);
                sql.Append("\" VALUES (");

                for (int i = 0; i < table.Columns.Count; i++)
                {
                    object value = row[i];

                    if (value == DBNull.Value)
                        sql.Append("NULL");
                    else if (value is string)
                        sql.Append("'" + value.ToString().Replace("'", "''") + "'");
                    else
                        sql.Append(value.ToString());

                    if (i < table.Columns.Count - 1)
                        sql.Append(",");
                }

                sql.Append(")");

                DuckDbQueryExecutor.ExecuteNonQuery(sql.ToString());
            }
        }

        /// <summary>
        /// Maps .NET types to DuckDB types
        /// </summary>
        private static string GetDuckDbType(Type type)
        {
            if (type == typeof(int))
                return "INTEGER";

            if (type == typeof(long))
                return "BIGINT";

            if (type == typeof(double) || type == typeof(float))
                return "DOUBLE";

            if (type == typeof(decimal))
                return "DECIMAL";

            if (type == typeof(DateTime))
                return "TIMESTAMP";

            if (type == typeof(bool))
                return "BOOLEAN";

            return "VARCHAR";
        }
    }
}