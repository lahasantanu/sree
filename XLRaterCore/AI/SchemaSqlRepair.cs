using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace XLRaterCore.AI
{
    public static class SchemaSqlRepair
    {
        public static string Repair(string sql, Dictionary<string, List<string>> schema)
        {
            if (string.IsNullOrWhiteSpace(sql))
                return sql;

            sql = FixTableNames(sql, schema);
            sql = FixColumnNames(sql, schema);
            sql = FixAliasMismatches(sql);

            return sql;
        }

        // --------------------------------------------------
        // Fix table name hallucinations
        // --------------------------------------------------

        private static string FixTableNames(string sql, Dictionary<string, List<string>> schema)
        {
            var tables = schema.Keys.ToList();

            var matches = Regex.Matches(sql, @"FROM\s+""([^""]+)""", RegexOptions.IgnoreCase);

            foreach (Match m in matches)
            {
                string table = m.Groups[1].Value;

                if (tables.Contains(table, StringComparer.OrdinalIgnoreCase))
                    continue;

                string best = FindClosest(table, tables);

                if (!string.IsNullOrEmpty(best))
                {
                    sql = sql.Replace($"\"{table}\"", $"\"{best}\"");
                }
            }

            return sql;
        }

        // --------------------------------------------------
        // Fix column name hallucinations
        // --------------------------------------------------

        private static string FixColumnNames(string sql, Dictionary<string, List<string>> schema)
        {
            var allColumns = schema
                .SelectMany(s => s.Value)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var matches = Regex.Matches(sql, @"""([^""]+)""");

            foreach (Match m in matches)
            {
                string col = m.Groups[1].Value;

                if (allColumns.Contains(col, StringComparer.OrdinalIgnoreCase))
                    continue;

                string best = FindClosest(col, allColumns);

                if (!string.IsNullOrEmpty(best))
                {
                    sql = sql.Replace($"\"{col}\"", $"\"{best}\"");
                }
            }

            return sql;
        }

        // --------------------------------------------------
        // Fix alias mismatches
        // --------------------------------------------------

        private static string FixAliasMismatches(string sql)
        {
            var aliasMatches = Regex.Matches(
                sql,
                @"AS\s+(\w+)",
                RegexOptions.IgnoreCase);

            var aliases = aliasMatches
                .Cast<Match>()
                .Select(m => m.Groups[1].Value)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var alias in aliases)
            {
                var quoted = $"\"{alias}\"";

                if (sql.Contains(quoted))
                {
                    sql = sql.Replace(quoted, alias);
                }
            }

            return sql;
        }

        // --------------------------------------------------
        // String similarity (simple Levenshtein)
        // --------------------------------------------------

        private static string FindClosest(string input, List<string> candidates)
        {
            int bestScore = int.MaxValue;
            string best = null;

            foreach (var c in candidates)
            {
                int score = Levenshtein(input.ToLower(), c.ToLower());

                if (score < bestScore && score <= 3)
                {
                    bestScore = score;
                    best = c;
                }
            }

            return best;
        }

        private static int Levenshtein(string a, string b)
        {
            var dp = new int[a.Length + 1, b.Length + 1];

            for (int i = 0; i <= a.Length; i++) dp[i, 0] = i;
            for (int j = 0; j <= b.Length; j++) dp[0, j] = j;

            for (int i = 1; i <= a.Length; i++)
                for (int j = 1; j <= b.Length; j++)
                {
                    int cost = a[i - 1] == b[j - 1] ? 0 : 1;

                    dp[i, j] = Math.Min(
                        Math.Min(dp[i - 1, j] + 1, dp[i, j - 1] + 1),
                        dp[i - 1, j - 1] + cost);
                }

            return dp[a.Length, b.Length];
        }
    }
}