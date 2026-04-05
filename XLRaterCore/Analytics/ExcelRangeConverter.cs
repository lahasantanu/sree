using System.Collections.Generic;
using Excel = Microsoft.Office.Interop.Excel;

namespace XLRaterCore.Analytics
{
    public static class ExcelRangeConverter
    {
        public static List<Dictionary<string, object>> ToRows(Excel.Range range)
        {
            var rows = new List<Dictionary<string, object>>();

            object[,] values = range.Value2;

            int rowCount = values.GetLength(0);
            int colCount = values.GetLength(1);

            var headers = new string[colCount];

            for (int c = 1; c <= colCount; c++)
                headers[c - 1] = values[1, c]?.ToString() ?? $"col_{c}";

            for (int r = 2; r <= rowCount; r++)
            {
                var row = new Dictionary<string, object>();

                for (int c = 1; c <= colCount; c++)
                    row[headers[c - 1]] = values[r, c];

                rows.Add(row);
            }

            return rows;
        }
    }
}