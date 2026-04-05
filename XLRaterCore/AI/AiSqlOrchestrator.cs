using DuckDB.NET.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace XLRaterCore.AI
{
    public class AiSqlOrchestrator
    {
        private AiSqlService _service = new AiSqlService();

        public void SetService(AiSqlService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        // =====================================================
        // MAIN ENTRY
        // =====================================================

        public async Task<string> GenerateSqlAsync(
            DuckDBConnection connection,
            string userQuestion)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            if (string.IsNullOrWhiteSpace(userQuestion))
                throw new ArgumentException("User question is empty.");

            //-------------------------------------------------
            // Build full schema
            //-------------------------------------------------

            var fullSchema = BuildSchema(connection);

            if (fullSchema.Count == 0)
                throw new Exception("No tables found in DuckDB.");

            //-------------------------------------------------
            // Extract table names from question
            //-------------------------------------------------

            var tables = ExtractTables(userQuestion);

            if (tables.Count == 0)
                throw new Exception("No table specified in the question.");

            //-------------------------------------------------
            // Filter schema to requested tables
            //-------------------------------------------------

            var filteredSchema = FilterSchema(fullSchema, tables);

            if (filteredSchema.Count == 0)
                throw new Exception("Specified table not found in database.");

            //-------------------------------------------------
            // Build schema context for prompt
            //-------------------------------------------------

            var schemaContext = BuildSchemaContext(filteredSchema);

            //-------------------------------------------------
            // Build AI prompt
            //-------------------------------------------------

            string prompt;

            if (_service.Mode == AiSqlService.AiMode.Offline)
                prompt = SqlPromptBuilderOffline.Build(schemaContext, userQuestion);
            else
                prompt = SqlPromptBuilderOnline.Build(schemaContext, userQuestion);

            //-------------------------------------------------
            // Call AI
            //-------------------------------------------------

            var sql = await _service.GenerateSqlAsync(prompt);

            if (string.IsNullOrWhiteSpace(sql))
                throw new Exception("AI returned empty SQL.");

            //-------------------------------------------------
            // SQL Hardening
            //-------------------------------------------------

            sql = ExcelSqlHardener.Rewrite(sql);
            sql = SqlAutoRepair.Repair(sql);
            sql = SchemaSqlRepair.Repair(sql, filteredSchema);

            //-------------------------------------------------
            // Validate SQL
            //-------------------------------------------------

            if (!DuckDbSqlValidator.IsSafe(sql))
                throw new Exception("AI generated unsafe SQL.");

            return sql.Trim();
        }

        // =====================================================
        // BUILD FULL SCHEMA
        // =====================================================

        private Dictionary<string, List<string>> BuildSchema(
            DuckDBConnection connection)
        {
            var schema = new Dictionary<string, List<string>>(
                StringComparer.OrdinalIgnoreCase);

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT table_name, column_name
                    FROM information_schema.columns
                    ORDER BY table_name, ordinal_position
                ";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var table = reader.GetString(0);
                        var column = reader.GetString(1);

                        if (!schema.TryGetValue(table, out var columns))
                        {
                            columns = new List<string>();
                            schema[table] = columns;
                        }

                        columns.Add(column);
                    }
                }
            }

            return schema;
        }

        // =====================================================
        // EXTRACT TABLES FROM QUESTION
        // =====================================================

        private List<string> ExtractTables(string question)
        {
            var tables = new List<string>();

            var matches = Regex.Matches(
                question,
                @"\bfrom\s+([a-zA-Z0-9_]+)",
                RegexOptions.IgnoreCase);

            foreach (Match m in matches)
            {
                tables.Add(m.Groups[1].Value);
            }

            return tables.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        // =====================================================
        // FILTER SCHEMA
        // =====================================================

        private Dictionary<string, List<string>> FilterSchema(
            Dictionary<string, List<string>> schema,
            List<string> tables)
        {
            var filtered = new Dictionary<string, List<string>>(
                StringComparer.OrdinalIgnoreCase);

            foreach (var table in tables)
            {
                if (schema.TryGetValue(table, out var columns))
                {
                    filtered[table] = columns;
                }
            }

            return filtered;
        }

        // =====================================================
        // FORMAT SCHEMA FOR PROMPT
        // =====================================================

        private string BuildSchemaContext(
            Dictionary<string, List<string>> schema)
        {
            var sb = new StringBuilder();

            sb.AppendLine("VALID TABLES AND COLUMNS");
            sb.AppendLine();

            foreach (var table in schema)
            {
                sb.AppendLine(table.Key);

                foreach (var column in table.Value)
                {
                    sb.AppendLine($"- \"{column}\"");
                }

                sb.AppendLine();
            }

            return sb.ToString();
        }
    }
}