using System.Collections.Generic;
using System.Data;
using System.Text;
using XLRaterCore.Analytics;

namespace XLRaterCore.AI
{
    public static class SchemaProfiler
    {
        public static string BuildSchemaContext(
            NativeDuckDbExecutor executor,
            DuckDbTableRegistry registry)
        {
            var sb = new StringBuilder();

            foreach (var table in registry.Tables)
            {
                sb.AppendLine($"Table \"{table.Name}\"");

                var columns = GetColumns(executor, table.Name);

                foreach (var col in columns)
                {
                    string role = Classify(col.Name, col.Type);

                    sb.AppendLine($"- \"{col.Name}\" ({role})");
                }

                sb.AppendLine();
            }

            return sb.ToString();
        }

        private static List<ColumnInfo> GetColumns(
            NativeDuckDbExecutor executor,
            string table)
        {
            var result = new List<ColumnInfo>();

            executor.ExecuteStreaming(
                $"DESCRIBE \"{table}\"",
                reader =>
                {
                    result.Add(new ColumnInfo
                    {
                        Name = reader["column_name"].ToString(),
                        Type = reader["column_type"].ToString()
                    });
                });

            return result;
        }

        private static string Classify(string name, string type)
        {
            var n = name.ToLowerInvariant();
            var t = type.ToLowerInvariant();

            // keys
            if (n == "id" || n.EndsWith("_id") || n.Contains("key"))
                return "key";

            // dates
            if (t.Contains("date") || t.Contains("timestamp") ||
                n.Contains("date") || n.Contains("time"))
                return "date";

            // numeric measures
            if (t.Contains("int") || t.Contains("double") ||
                t.Contains("decimal") || t.Contains("float"))
                return "measure";

            // categorical text
            if (t.Contains("varchar") || t.Contains("text"))
                return "dimension";

            return "attribute";
        }

        private class ColumnInfo
        {
            public string Name;
            public string Type;
        }
    }
}