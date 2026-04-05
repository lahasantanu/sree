using System;
using System.Collections.Generic;
using DuckDB.NET.Data;
using XLRaterContracts.Models.Profiler;
using XLRaterCore.AI;

namespace XLRaterCore.Profiling
{
    public class DuckDbTableProfiler
    {
        private readonly DuckDBConnection _connection;

        public DuckDbTableProfiler(DuckDBConnection connection)
        {
            _connection = connection;
        }

        public List<ColumnProfile> ProfileTable(string table)
        {
            var profiles = new List<ColumnProfile>();

            var sql = "SUMMARIZE SELECT * FROM \"" + table + "\"";

            using (var cmd = _connection.CreateCommand())
            {
                cmd.CommandText = sql;

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var p = new ColumnProfile();

                        p.Name = reader["column_name"].ToString();
                        p.DType = reader["column_type"].ToString();

                        if (reader["count"] != DBNull.Value)
                            p.RowCount = Convert.ToInt32(reader["count"]);

                        if (reader["approx_unique"] != DBNull.Value)
                            p.DistinctCount = Convert.ToInt32(reader["approx_unique"]);

                        if (reader["avg"] != DBNull.Value)
                            p.Mean = Convert.ToDouble(reader["avg"]);

                        if (reader["stddev"] != DBNull.Value)
                            p.Std = Convert.ToDouble(reader["stddev"]);

                        if (reader["null_percentage"] != DBNull.Value)
                            p.MissingPct = Convert.ToDouble(reader["null_percentage"]);

                        if (reader["count"] != DBNull.Value &&
                            reader["null_percentage"] != DBNull.Value)
                        {
                            var total = Convert.ToInt32(reader["count"]);
                            var pct = Convert.ToDouble(reader["null_percentage"]);

                            p.Nulls = (int)(total * pct / 100.0);
                            p.NonNulls = total - p.Nulls;
                        }

                        // detect semantic role
                        p.Role = ColumnRoleDetector.DetectRole(p);

                        profiles.Add(p);
                    }
                }
            }

            // Optional: fetch example values
            LoadTopValues(table, profiles);

            return profiles;
        }

        private void LoadTopValues(string table, List<ColumnProfile> profiles)
        {
            foreach (var p in profiles)
            {
                var sql =
                    "SELECT \"" + p.Name + "\", COUNT(*) " +
                    "FROM \"" + table + "\" " +
                    "GROUP BY \"" + p.Name + "\" " +
                    "ORDER BY COUNT(*) DESC " +
                    "LIMIT 5";

                using (var cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader[0] != DBNull.Value)
                                p.TopValues.Add(reader[0].ToString());
                        }
                    }
                }
            }
        }
    }
}