using System.Collections.Generic;
using Excel = Microsoft.Office.Interop.Excel;

namespace XLRaterCore.Analytics
{
    public static class ExcelAutoRegistrar
    {
        public static void RegisterWorkbook(
            Excel.Application excelApp,
            DuckDbTableRegistry registry)
        {
            var wb = excelApp.ActiveWorkbook;

            if (wb == null)
                return;

            foreach (Excel.Worksheet sheet in wb.Worksheets)
            {
                RegisterSheetTables(sheet, registry);
            }
        }

        private static void RegisterSheetTables(
            Excel.Worksheet sheet,
            DuckDbTableRegistry registry)
        {
            var detectedTables = ExcelTableDetector.DetectTables(sheet);

            int index = 1;

            foreach (var tableArea in detectedTables)
            {
                // 🔹 Rebuild Excel.Range from coordinates
                Excel.Range tableRange = sheet.Range[
                    sheet.Cells[tableArea.Top, tableArea.Left],
                    sheet.Cells[tableArea.Bottom, tableArea.Right]
                ];

                var rows = ExcelRangeConverter.ToRows(tableRange);

                if (rows == null || rows.Count == 0)
                    continue;

                string tableName =
                    Sanitize(sheet.Name) + "_table_" + index++;

                registry.RegisterExcel(tableName, rows);
            }
        }

        private static string Sanitize(string name)
        {
            return name
                .Replace(" ", "_")
                .Replace("-", "_")
                .Replace(".", "_");
        }
    }
}