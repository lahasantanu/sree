using System;
using System.Collections.Generic;
using System.Data;

namespace XLRaterUI.Common
{


    public static class DuckDbResultAdapter
    {
        public static DataTable ToDataTable(
            List<Dictionary<string, object>> rows)
        {
            var table = new DataTable();

            if (rows == null || rows.Count == 0)
                return table;

            // Create columns
            foreach (var key in rows[0].Keys)
                table.Columns.Add(key);

            // Add rows
            foreach (var row in rows)
            {
                var dr = table.NewRow();
                foreach (var kv in row)
                    dr[kv.Key] = kv.Value ?? DBNull.Value;

                table.Rows.Add(dr);
            }

            return table;
        }
    }

}
