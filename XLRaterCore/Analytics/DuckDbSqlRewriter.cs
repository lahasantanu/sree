using System.Text.RegularExpressions;

namespace XLRaterCore.Analytics
{
    public static class DuckDbSqlRewriter
    {
        // Matches: table.column * 10   OR   column * 10
        // Does NOT touch already-cast expressions
        private static readonly Regex NumericBinaryOp =
            new Regex(
                @"(?<!TRY_CAST\()(\b[\w]+\.[\w]+\b|\b[\w]+\b)\s*([\*\+\/\-])\s*(\d+(\.\d+)?)",
                RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// Automatically casts VARCHAR columns used in numeric expressions.
        /// </summary>
        public static string AutoCastNumerics(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
                return sql;

            return NumericBinaryOp.Replace(
                sql,
                m =>
                {
                    string column = m.Groups[1].Value;
                    string op = m.Groups[2].Value;
                    string number = m.Groups[3].Value;

                    return $"TRY_CAST({column} AS DOUBLE) {op} {number}";
                });
        }
    }
}
