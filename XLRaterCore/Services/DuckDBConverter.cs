//using System;
//using System.Data;
//using XLRaterCore.Analytics;

//namespace XLRaterCore.Services
//{
//    public static class DuckDbResultConverter
//    {
//        public static object[,] ToMatrix(DuckDbResult result)
//        {
//            if (result == null)
//                throw new ArgumentNullException(nameof(result));

//            if (!result.IsSuccess)
//                throw new InvalidOperationException(result.Error);

//            if (result.Table == null)
//                throw new InvalidOperationException("DuckDbResult.Table is null.");

//            DataTable table = result.Table;

//            int rowCount = table.Rows.Count;
//            int colCount = table.Columns.Count;

//            // +1 for header row
//            var matrix = new object[rowCount + 1, colCount];

//            // ============================
//            // Header row
//            // ============================
//            for (int c = 0; c < colCount; c++)
//                matrix[0, c] = table.Columns[c].ColumnName;

//            // ============================
//            // Data rows
//            // ============================
//            for (int r = 0; r < rowCount; r++)
//            {
//                DataRow row = table.Rows[r];

//                for (int c = 0; c < colCount; c++)
//                    matrix[r + 1, c] = row[c];
//            }

//            return matrix;
//        }
//    }
//}
