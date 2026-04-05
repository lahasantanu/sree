using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterCore.Analytics
{
    public enum DuckDbExecutionMode
    {
        NativeOnly,        // No preprocessing needed
        NativeWithPython   // Python preprocessing required
    }


        public static class DuckDbExecutionRouter
        {
            public static DuckDbExecutionMode Resolve(
                DuckDbTableRegistry registry)
            {
                if (registry == null || registry.Tables.Count == 0)
                    return DuckDbExecutionMode.NativeOnly;

                // 🔑 RULE 1:
                // If ANY CSV is present → Python preprocessing required
                if (registry.Tables.Any(t =>
                    t.SourceType == TableSourceType.Csv))
                {
                    return DuckDbExecutionMode.NativeWithPython;
                }

                // 🔑 RULE 2:
                // External Excel (path-based) → Python preprocessing
                if (registry.Tables.Any(t =>
                    t.SourceType == TableSourceType.Excel &&
                    t.Source is string)) // external Excel path
                {
                    return DuckDbExecutionMode.NativeWithPython;
                }

                // 🔑 RULE 3:
                // Current workbook Excel ONLY → Native DuckDB
                return DuckDbExecutionMode.NativeOnly;
            }
        }
    }

