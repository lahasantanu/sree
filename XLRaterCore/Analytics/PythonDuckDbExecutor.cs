using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using XLRaterCore.Python;

namespace XLRaterCore.Analytics
{
    public sealed class PythonDuckDbExecutor
    {
        private readonly IPythonRunner _python;

        // name of the python script inside scriptsRoot
        private const string ScriptName = "duckdb_query.py";

        public PythonDuckDbExecutor(IPythonRunner python)
        {
            _python = python
                ?? throw new ArgumentNullException(nameof(python));
        }

        public DuckDbResult Execute(
            DuckDbTableRegistry registry,
            string sql)
        {
            // 🔐 Enforce Excel safety limit
            sql = SqlSafety.EnsureLimit(sql, 1_000_000);

            var payload = BuildPayload(registry, sql);

            string jsonInput =
                JsonConvert.SerializeObject(payload);

            string jsonOutput =
                _python.Execute(ScriptName, jsonInput);

            return JsonConvert.DeserializeObject<DuckDbResult>(
                jsonOutput);
        }

        // =====================================
        // Payload builder
        // =====================================
        private static object BuildPayload(
          DuckDbTableRegistry registry,
          string sql)
        {
            var tables = new List<object>();

            foreach (var t in registry.Tables)
            {
                switch (t.SourceType)
                {
                    case TableSourceType.Excel:
                        tables.Add(new
                        {
                            name = t.Name,
                            type = "excel",
                            rows = t.Source
                        });
                        break;

                    case TableSourceType.Csv:
                        tables.Add(new
                        {
                            name = t.Name,
                            type = "csv",
                            path = t.Source.ToString()
                        });
                        break;

                    case TableSourceType.Parquet:
                        tables.Add(new
                        {
                            name = t.Name,
                            type = "parquet",
                            path = t.Source.ToString()
                        });
                        break;
                }
            }

            return new { sql, tables };
        }

        public static class SqlSafety
        {
            public static string EnsureLimit(
                string sql,
                int maxRows)
            {
                if (sql.IndexOf("limit",
                    StringComparison.OrdinalIgnoreCase) >= 0)
                    return sql;

                return $"{sql.Trim().TrimEnd(';')} LIMIT {maxRows}";
            }
        }

    }
}
