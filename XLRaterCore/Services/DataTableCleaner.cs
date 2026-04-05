using System;
using System.Data;
using System.Linq;

namespace XLRaterCore.Services
{
    public static class DataTableCleaner
    {
        // ----------------------------------------------------
        // 1. Remove columns that are completely empty
        // ----------------------------------------------------
        public static DataTable TrimEmptyColumns(DataTable table)
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            var keepColumns = table.Columns
                .Cast<DataColumn>()
                .Where(col =>
                    table.AsEnumerable()
                        .Any(row =>
                            row[col] != DBNull.Value &&
                            !string.IsNullOrWhiteSpace(row[col].ToString())))
                .ToList();

            var cleaned = new DataTable();

            foreach (var col in keepColumns)
                cleaned.Columns.Add(col.ColumnName);

            foreach (DataRow row in table.Rows)
            {
                var newRow = cleaned.NewRow();
                for (int i = 0; i < keepColumns.Count; i++)
                    newRow[i] = row[keepColumns[i]];
                cleaned.Rows.Add(newRow);
            }

            return cleaned;
        }

        // ----------------------------------------------------
        // 2. Promote first row to column headers
        // ----------------------------------------------------
        public static DataTable PromoteFirstRowToHeader(DataTable table)
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            if (table.Rows.Count == 0)
                return table;

            var result = new DataTable();

            // Create columns from first row
            foreach (var value in table.Rows[0].ItemArray)
            {
                string name = value?.ToString()?.Trim();
                if (string.IsNullOrWhiteSpace(name))
                    name = "Column";

                result.Columns.Add(name);
            }

            // Copy remaining rows
            for (int r = 1; r < table.Rows.Count; r++)
            {
                result.Rows.Add(table.Rows[r].ItemArray);
            }

            return result;
        }
    }
}
