using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterCore.Services
{
    public class HeaderDetector
    {
        public static bool HasHeader(DataTable table)
        {
            if (table.Rows.Count < 2)
                return false;

            var first = table.Rows[0].ItemArray;
            var second = table.Rows[1].ItemArray;

            var firstNonEmpty = first.Where(v => v != null && v != DBNull.Value).ToArray();
            var secondNonEmpty = second.Where(v => v != null && v != DBNull.Value).ToArray();

            if (firstNonEmpty.Length == 0)
                return false;

            int textCount = firstNonEmpty.Count(IsText);
            int uniqueCount = firstNonEmpty.Select(v => v.ToString()).Distinct().Count();
            int numericNext = secondNonEmpty.Count(IsNumericOrDate);

            int score = 0;

            if (textCount >= firstNonEmpty.Length * 0.6) score++;
            if (uniqueCount == firstNonEmpty.Length) score++;
            if (numericNext >= secondNonEmpty.Length * 0.4) score++;

            return score >= 2;
        }

        private static bool IsText(object v)
        {
            if (v == null || v == DBNull.Value) return false;
            return !double.TryParse(v.ToString(), out _) &&
                   !DateTime.TryParse(v.ToString(), out _);
        }

        private static bool IsNumericOrDate(object v)
        {
            if (v == null || v == DBNull.Value) return false;
            return double.TryParse(v.ToString(), out _) ||
                   DateTime.TryParse(v.ToString(), out _);
        }

    }
}
