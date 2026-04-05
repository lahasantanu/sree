using System.Collections.Generic;
using DuckDB.NET.Data;
using XLRaterContracts.Models.Profiler;

namespace XLRaterCore.Profiling
{
    public class DuckDbWorkbookProfiler
    {
        private readonly DuckDBConnection _connection;

        public DuckDbWorkbookProfiler(DuckDBConnection connection)
        {
            _connection = connection;
        }

        public Dictionary<string, List<ColumnProfile>> ProfileTables(List<string> tables)
        {
            var result = new Dictionary<string, List<ColumnProfile>>();

            var tableProfiler = new DuckDbTableProfiler(_connection);

            foreach (var table in tables)
            {
                var profiles = tableProfiler.ProfileTable(table);
                result[table] = profiles;
            }

            return result;
        }
    }
}