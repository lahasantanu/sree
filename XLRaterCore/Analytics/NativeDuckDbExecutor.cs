using DuckDB.NET.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace XLRaterCore.Analytics
{
    public sealed class NativeDuckDbExecutor : IDisposable
    {
        [DllImport("kernel32", SetLastError = true)]
        private static extern IntPtr LoadLibrary(string lpFileName);

        private readonly DuckDBConnection _connection;

        // prevent reloading tables
        private readonly HashSet<string> _loadedTables =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // ==========================================
        // STATIC BOOTSTRAP
        // ==========================================

        static NativeDuckDbExecutor()
        {
            try
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var nativePath = Path.Combine(baseDir, "native", "duckdb.dll");

                if (File.Exists(nativePath))
                    LoadLibrary(nativePath);
            }
            catch
            {
                // ignored
            }
        }

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public NativeDuckDbExecutor()
        {
            var dbPath = Path.Combine(
                Path.GetTempPath(),
                "xlpp.duckdb");

            // ⚠️ Do NOT delete DB each time
            _connection = new DuckDBConnection(
                $"DataSource={dbPath}");

            _connection.Open();
        }

        public DuckDBConnection Connection => _connection;

        // ==========================================
        // MATERIALIZE TABLES
        // ==========================================

        public void MaterializeTables(DuckDbTableRegistry registry)
        {
            if (registry == null)
                throw new ArgumentNullException(nameof(registry));

            foreach (var table in registry.Tables)
            {
                if (_loadedTables.Contains(table.Name))
                    continue;

                switch (table.SourceType)
                {
                    case TableSourceType.Csv:
                        CreateCsvTable(table.Name, table.Source.ToString());
                        break;

                    case TableSourceType.Parquet:
                        CreateParquetTable(table.Name, table.Source.ToString());
                        break;

                    case TableSourceType.Excel:
                        CreateExcelTable(
                            table.Name,
                            table.Source as List<Dictionary<string, object>>);
                        break;

                    case TableSourceType.DuckDbTable:
                        break;

                    default:
                        throw new InvalidOperationException(
                            $"Unsupported source type: {table.SourceType}");
                }

                _loadedTables.Add(table.Name);
            }
        }

        public void InvalidateTable(string tableName)
        {
            _loadedTables.Remove(tableName);
        }

        // ==========================================
        // CSV LOADER
        // ==========================================

        private void CreateCsvTable(string name, string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException(path);

            ExecuteNonQuery($@"
                CREATE OR REPLACE TABLE {QuoteIdent(name)} AS
                SELECT *
                FROM read_csv_auto('{EscapePath(path)}');
            ");
        }

        // ==========================================
        // PARQUET LOADER
        // ==========================================

        private void CreateParquetTable(string name, string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException(path);

            ExecuteNonQuery($@"
                CREATE OR REPLACE TABLE {QuoteIdent(name)} AS
                SELECT * FROM read_parquet('{EscapePath(path)}');
            ");
        }

        // ==========================================
        // EXCEL TABLE LOADER
        // ==========================================

        private void CreateExcelTable(
             string name,
             List<Dictionary<string, object>> rows)
        {
            if (rows == null || rows.Count == 0)
                return;

            var columns = rows[0].Keys.ToList();

            var createSql =
                $"CREATE OR REPLACE TABLE \"{name}\" (" +
                string.Join(",", columns.Select(c =>
                    $"\"{c}\" VARCHAR")) +
                ");";

            ExecuteNonQuery(createSql);

            foreach (var row in rows)
            {
                var values = string.Join(",", columns.Select(c =>
                {
                    if (!row.ContainsKey(c) || row[c] == null)
                        return "NULL";

                    var val = row[c].ToString().Replace("'", "''");
                    return $"'{val}'";
                }));

                ExecuteNonQuery(
                    $"INSERT INTO \"{name}\" VALUES ({values});");
            }
        }

        // ==========================================
        // QUERY EXECUTION
        // ==========================================

        public DuckDbResult Execute(string sql)
        {
            try
            {
                using (var cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        var table = new DataTable();
                        table.Load(reader);

                        return DuckDbResult.Success(table);
                    }
                }
            }
            catch (Exception ex)
            {
                return DuckDbResult.Failure(ex.Message);
            }
        }

        public void ExecuteNonQuery(string sql)
        {
            using (var cmd = _connection.CreateCommand())
            {
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
        }

        public void ExecuteStreaming(
            string sql,
            Action<IDataReader> onRow)
        {
            using (var cmd = _connection.CreateCommand())
            {
                cmd.CommandText = sql;

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        onRow(reader);
                }
            }
        }

        // ==========================================
        // METADATA
        // ==========================================

        public List<string> GetDuckDbTables()
        {
            var tables = new List<string>();

            using (var cmd = _connection.CreateCommand())
            {
                cmd.CommandText =
                    @"SELECT table_name
                      FROM information_schema.tables
                      WHERE table_schema='main'";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        tables.Add(reader.GetString(0));
                }
            }

            return tables;
        }

        // ==========================================
        // HELPERS
        // ==========================================

        private static string QuoteIdent(string ident)
            => $"\"{ident.Replace("\"", "\"\"")}\"";

        private static string EscapePath(string path)
            => path.Replace("'", "''");

        public void Dispose()
        {
            _connection?.Dispose();
        }

        public void RegisterInMemoryTable(
     string tableName,
     List<Dictionary<string, object>> rows)
        {
            if (rows == null || rows.Count == 0)
                return;

            List<string> columns = new List<string>(rows[0].Keys);

            // ----------------------------------------
            // CREATE TABLE
            // ----------------------------------------

            string createSql =
                "CREATE OR REPLACE TABLE \"" + tableName + "\" (" +
                string.Join(",", columns.Select(c => "\"" + c + "\" VARCHAR")) +
                ")";

            IDbCommand cmd = Connection.CreateCommand();

            try
            {
                cmd.CommandText = createSql;
                cmd.ExecuteNonQuery();

                // ----------------------------------------
                // INSERT ROWS
                // ----------------------------------------

                string placeholders =
                    string.Join(",", columns.Select(c => "?"));

                foreach (var row in rows)
                {
                    cmd.Parameters.Clear();

                    cmd.CommandText =
                        "INSERT INTO \"" + tableName + "\" VALUES (" +
                        placeholders + ")";

                    foreach (string col in columns)
                    {
                        object val;

                        if (row.ContainsKey(col))
                            val = row[col];
                        else
                            val = DBNull.Value;

                        var p = cmd.CreateParameter();
                        p.Value = val ?? DBNull.Value;

                        cmd.Parameters.Add(p);
                    }

                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                cmd.Dispose();
            }
        }
    }
}