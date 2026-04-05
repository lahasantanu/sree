using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using XLRaterContracts.Models.Profiler;

namespace XLRaterCore.AI
{
    public static class SqlContextBuilder
    {
        // =====================================================
        // SINGLE TABLE (BACKWARD COMPATIBLE)
        // =====================================================
        public static string BuildTableContext(
            string tableName,
            IList<ColumnProfile> columns)
        {
            var dict = new Dictionary<string, IList<ColumnProfile>>
            {
                { tableName, columns }
            };

            return BuildMultiTableContext(dict);
        }

        // =====================================================
        // MULTI TABLE (PRIMARY)
        // =====================================================
        public static string BuildMultiTableContext(
            IDictionary<string, IList<ColumnProfile>> tables)
        {
            if (tables == null || tables.Count == 0)
                return string.Empty;

            var sb = new StringBuilder();

            sb.AppendLine("DATABASE SCHEMA");
            sb.AppendLine("--------------------------------");

            foreach (var kv in tables)
            {
                AppendTable(sb, kv.Key, kv.Value);
                sb.AppendLine();
            }

            AppendJoinHints(sb, tables);

            return sb.ToString();
        }

        // =====================================================
        // TABLE RENDER
        // =====================================================
        private static void AppendTable(
             StringBuilder sb,
             string tableName,
             IList<ColumnProfile> columns)
        {
            sb.AppendLine($"TABLE \"{tableName}\"");
            sb.AppendLine("COLUMNS:");

            if (columns == null || columns.Count == 0)
            {
                sb.AppendLine("- (no columns detected)");
                return;
            }

            foreach (var col in columns)
            {
                var mappedType = MapType(col.DType);
                var hint = BuildColumnHint(col);

                string examples = "";

                if (col.TopValues != null && col.TopValues.Count > 0)
                {
                    var sample = string.Join(", ",
                        col.TopValues.Take(3));

                    examples = $" [examples: {sample}]";
                }

                sb.AppendLine($"- \"{col.Name}\" ({mappedType}{hint}){examples}");
            }
        }

        // =====================================================
        // COLUMN INTELLIGENCE
        // =====================================================
        private static string BuildColumnHint(ColumnProfile col)
        {
            if (col == null)
                return "";

            var name = col.Name?.ToLowerInvariant() ?? "";
            var type = col.DType?.ToLowerInvariant() ?? "";

            // likely join keys
            if (name == "id" || name.EndsWith("_id") || name.Contains("key"))
                return ", join_key";

            // date columns
            if (type.Contains("date") || type.Contains("time") ||
                name.Contains("date") || name.Contains("time"))
                return ", date_column";

            // numeric metrics
            if (type.Contains("int") || type.Contains("double") ||
                type.Contains("float") || type.Contains("decimal"))
                return ", numeric_measure";

            return "";
        }

        // =====================================================
        // JOIN HINT DETECTOR
        // =====================================================
        private static void AppendJoinHints(
            StringBuilder sb,
            IDictionary<string, IList<ColumnProfile>> tables)
        {
            var joinCandidates = tables
                .SelectMany(t => t.Value.Select(c => c.Name))
                .GroupBy(n => n, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (joinCandidates.Count == 0)
                return;

            sb.AppendLine("POTENTIAL JOIN KEYS");
            sb.AppendLine("--------------------------------");

            foreach (var col in joinCandidates)
                sb.AppendLine($"- \"{col}\"");
        }

        // =====================================================
        // TYPE MAPPER
        // =====================================================
        private static string MapType(string dtype)
        {
            if (string.IsNullOrWhiteSpace(dtype))
                return "string";

            var d = dtype.ToLowerInvariant();

            if (d.Contains("int") ||
                d.Contains("double") ||
                d.Contains("float") ||
                d.Contains("decimal") ||
                d.Contains("number"))
                return "numeric";

            if (d.Contains("date") || d.Contains("time"))
                return "date";

            if (d.Contains("bool"))
                return "boolean";

            return "string";
        }
    }
}