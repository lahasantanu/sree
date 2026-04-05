using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterCore.Services
{
    public class PythonInterface
    {
        public static DataTable Normalize(DataTable table)
        {
            bool hasHeader = HeaderDetector.HasHeader(table);

            if (!hasHeader)
                return table;

            var normalized = table.Clone();

            for (int i = 0; i < table.Columns.Count; i++)
                normalized.Columns[i].ColumnName = table.Rows[0][i].ToString();

            for (int r = 1; r < table.Rows.Count; r++)
                normalized.ImportRow(table.Rows[r]);

            return normalized;
        }
    }
}
