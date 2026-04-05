using System.Text.RegularExpressions;

namespace XLRaterCore.AI
{
    public static class ExcelSqlHardener
    {
        // Detect TRY_CAST("SomeColumn" AS DATE)
        private static readonly Regex DateCastRegex =
            new Regex(
                @"TRY_CAST\s*\(\s*""(?<col>[^""]+)""\s+AS\s+DATE\s*\)",
                RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static string Rewrite(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
                return sql;

            // -----------------------------------------------------
            // 🔒 Prevent double-hardening
            // -----------------------------------------------------
            if (sql.IndexOf("STRPTIME(", System.StringComparison.OrdinalIgnoreCase) >= 0 &&
                sql.IndexOf("COALESCE(", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return sql;
            }

            // -----------------------------------------------------
            // 🔥 Replace naive TRY_CAST(date) with robust parser
            // -----------------------------------------------------
            sql = Regex.Replace(sql,
               @"TRY_CAST\(""Date""\s+AS\s+DATE\)",
               @"COALESCE(
                TRY_CAST(""Date"" AS DATE),
                TRY_CAST(STRPTIME(""Date"", '%m/%d/%Y') AS DATE),
                TRY_CAST(STRPTIME(""Date"", '%d/%m/%Y') AS DATE),
                TRY_CAST(STRPTIME(""Date"", '%m/%Y') AS DATE),
                TRY_CAST(STRPTIME(""Date"", '%Y') AS DATE)
             )",
              RegexOptions.IgnoreCase);

            return sql;
        }
    }
}