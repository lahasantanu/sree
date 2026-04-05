using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace XLRaterCore.AI
{
    public static class DuckDbSqlValidator
    {
        private static readonly string[] Forbidden =
        {
            "DROP ",
            "DELETE ",
            "UPDATE ",
            "INSERT ",
            "ALTER ",
            "TRUNCATE "
        };

        public static bool IsSafe(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
                return false;

            var cleaned = Normalize(sql);

            // ✅ Allow safe commands
            if (!Regex.IsMatch(cleaned, @"^(SELECT|WITH|DESCRIBE|PRAGMA|CREATE|SHOW\s+TABLE)\b"))
                return false;

            // ❌ Block destructive operations
            if (Forbidden.Any(f => cleaned.Contains(f)))
                return false;

            return true;
        }

        private static string Normalize(string sql)
        {
            sql = Regex.Replace(sql, @"--.*?$", "", RegexOptions.Multiline);
            sql = Regex.Replace(sql, @"/\*.*?\*/", "", RegexOptions.Singleline);

            sql = sql.Trim().TrimEnd(';');

            return sql.ToUpperInvariant();
        }
    }
}