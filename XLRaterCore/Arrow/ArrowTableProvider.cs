using System;
using Apache.Arrow;
using DuckDB.NET.Data;
using XLRaterCore.DuckDB;

namespace XLRaterCore.Arrow
{
    public static class ArrowTableProvider
    {
        public static void RegisterArrowTable(string tableName, RecordBatch batch)
        {
            if (string.IsNullOrEmpty(tableName))
                throw new ArgumentException("tableName");

            if (batch == null)
                throw new ArgumentNullException("batch");

            DuckDBConnection conn = DuckDbConnectionManager.GetConnection();

            // DuckDB can scan Arrow directly
            conn.RegisterArrow(tableName, batch);
        }
    }
}