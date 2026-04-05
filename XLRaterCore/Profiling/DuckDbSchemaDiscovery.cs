using DuckDB.NET.Data;
using System;
using System.Collections.Generic;
using XLRaterContracts.Models.Profiler;

namespace XLRaterCore.Profiling
{
    public static class DuckDbSchemaDiscovery
    {
        public static IDictionary<string, IList<ColumnProfile>> Discover(
            DuckDBConnection connection)
        {
            var schema =
                new Dictionary<string, IList<ColumnProfile>>(
                    StringComparer.OrdinalIgnoreCase);

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT
                        table_name,
                        column_name,
                        data_type
                    FROM information_schema.columns
                    ORDER BY table_name, ordinal_position
                ";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var table = reader.GetString(0);
                        var column = reader.GetString(1);
                        var dtype = reader.GetString(2);

                        if (!schema.ContainsKey(table))
                            schema[table] = new List<ColumnProfile>();

                        schema[table].Add(
                            new ColumnProfile
                            {
                                Name = column,
                                DType = dtype
                            });
                    }
                }
            }

            return schema;
        }
    }
}