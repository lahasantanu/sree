using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace XLRaterCore.AI
{
    public static class SqlAutoRepair
    {
        public static string Repair(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
                return sql;

            // Never modify normalized CTE queries
            if (Regex.IsMatch(sql, @"WITH\s+\w+\s+AS\s*\(",
                RegexOptions.IgnoreCase))
                return sql;

            sql = NormalizeWhitespace(sql);

            sql = RemoveDuplicateTry(sql);
            sql = FixNumericCasts(sql);
            sql = FixStrptime(sql);
            sql = FixDuplicateAliases(sql);
            sql = FixDuplicateSelectColumns(sql);
            sql = FixGroupBy(sql);
            sql = FixJoinKeys(sql);
            sql = FixOrderByAlias(sql);
            sql = FixNormalizedDateGrouping(sql);
            sql = FixSelfReferencingAlias(sql);
            sql = EnsureSafeLimit(sql);

            return sql.Trim();
        }

        // --------------------------------------------------
        // Clean whitespace
        // --------------------------------------------------

        private static string NormalizeWhitespace(string sql)
        {
            return Regex.Replace(sql, @"\s+", " ");
        }

        // --------------------------------------------------
        // Prevent TRY_TRY_CAST
        // --------------------------------------------------

        private static string RemoveDuplicateTry(string sql)
        {
            return Regex.Replace(
                sql,
                @"TRY_TRY_CAST",
                "TRY_CAST",
                RegexOptions.IgnoreCase);
        }

        // --------------------------------------------------
        // Convert unsafe CAST → TRY_CAST
        // --------------------------------------------------

        private static string FixNumericCasts(string sql)
        {
            var pattern =
                @"(?<!TRY_)CAST\s*\(\s*(""[^""]+"")\s+AS\s+(DOUBLE|INTEGER|BIGINT|DECIMAL|FLOAT)\s*\)";

            return Regex.Replace(
                sql,
                pattern,
                "TRY_CAST($1 AS $2)",
                RegexOptions.IgnoreCase);
        }

        // --------------------------------------------------
        // Fix STRPTIME errors
        // --------------------------------------------------

        private static string FixStrptime(string sql)
        {
            var pattern = @"STRPTIME\s*\(\s*(""[^""]+"")\s*,";

            return Regex.Replace(
                sql,
                pattern,
                "STRPTIME(CAST($1 AS VARCHAR),",
                RegexOptions.IgnoreCase);
        }

        // --------------------------------------------------
        // Fix duplicate aliases
        // --------------------------------------------------

        private static string FixDuplicateAliases(string sql)
        {
            return Regex.Replace(
                sql,
                @"AS\s+(\w+)\s*,\s*AS\s+\1",
                "AS $1,",
                RegexOptions.IgnoreCase);
        }

        // --------------------------------------------------
        // Remove duplicate SELECT columns
        // --------------------------------------------------

        private static string FixDuplicateSelectColumns(string sql)
        {
            var match = Regex.Match(
                sql,
                @"SELECT\s+(.*?)\s+FROM",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);

            if (!match.Success)
                return sql;

            var cols = match.Groups[1].Value
                .Split(',')
                .Select(c => c.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var newSelect = "SELECT " + string.Join(", ", cols) + " FROM";

            return Regex.Replace(
                sql,
                @"SELECT\s+(.*?)\s+FROM",
                newSelect,
                RegexOptions.IgnoreCase | RegexOptions.Singleline);
        }

        // --------------------------------------------------
        // Safe GROUP BY repair
        // --------------------------------------------------

        private static string FixGroupBy(string sql)
        {
            if (!Regex.IsMatch(sql, @"GROUP\s+BY", RegexOptions.IgnoreCase))
                return sql;

            if (!Regex.IsMatch(sql, @"SUM\(|COUNT\(|AVG\(|MIN\(|MAX\(",
                RegexOptions.IgnoreCase))
                return sql;

            var selectMatch = Regex.Match(
                sql,
                @"SELECT\s+(.*?)\s+FROM",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);

            if (!selectMatch.Success)
                return sql;

            var selectSection = selectMatch.Groups[1].Value;

            var cols = Regex.Matches(selectSection, @"""([^""]+)""")
                .Cast<Match>()
                .Select(m => m.Groups[1].Value)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (cols.Count == 0)
                return sql;

            string newGroup =
                "GROUP BY " +
                string.Join(", ", cols.Select(c => $"\"{c}\""));

            sql = Regex.Replace(
                sql,
                @"GROUP\s+BY\s+.*?(ORDER\s+BY|LIMIT|$)",
                newGroup + " $1",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);

            return sql;
        }

        // --------------------------------------------------
        // Normalize join keys
        // --------------------------------------------------

        private static string FixJoinKeys(string sql)
        {
            var joinPattern =
                @"JOIN\s+""([^""]+)""\s+(\w+)\s+ON\s+(.+?)=(.+?)(\s|$)";

            return Regex.Replace(sql, joinPattern, match =>
            {
                string table = match.Groups[1].Value;
                string alias = match.Groups[2].Value;

                string left = match.Groups[3].Value.Trim();
                string right = match.Groups[4].Value.Trim();

                left = $"CAST({left} AS VARCHAR)";
                right = $"CAST({right} AS VARCHAR)";

                return $"JOIN \"{table}\" {alias} ON {left} = {right} ";
            },
            RegexOptions.IgnoreCase | RegexOptions.Singleline);
        }

        // --------------------------------------------------
        // Fix ORDER BY alias issues
        // --------------------------------------------------

        private static string FixOrderByAlias(string sql)
        {
            var orderMatch = Regex.Match(
                sql,
                @"ORDER\s+BY\s+""([^""]+)""",
                RegexOptions.IgnoreCase);

            if (!orderMatch.Success)
                return sql;

            var alias = orderMatch.Groups[1].Value;

            return sql.Replace($"\"{alias}\"", alias);
        }

        // --------------------------------------------------
        // Fix normalized date grouping
        // --------------------------------------------------

        private static string FixNormalizedDateGrouping(string sql)
        {
            if (sql.Contains("normalized_order_date") && sql.Contains("\"order date\""))
            {
                sql = sql.Replace("\"order date\"", "normalized_order_date");
            }

            return sql;
        }

        // --------------------------------------------------
        // Fix alias self reference
        // --------------------------------------------------

        private static string FixSelfReferencingAlias(string sql)
        {
            if (sql.Contains("AS normalized_order_date") &&
                sql.Contains("TRY_CAST(normalized_order_date"))
            {
                sql = sql.Replace("normalized_order_date", "\"order date\"");
            }

            return sql;
        }

        // --------------------------------------------------
        // Prevent huge result sets
        // --------------------------------------------------

        private static string EnsureSafeLimit(string sql)
        {
            if (Regex.IsMatch(sql, @"LIMIT\s+\d+", RegexOptions.IgnoreCase))
                return sql;

            if (!Regex.IsMatch(sql, @"GROUP\s+BY", RegexOptions.IgnoreCase))
            {
                sql += " LIMIT 1000";
            }

            return sql;
        }
    }
}