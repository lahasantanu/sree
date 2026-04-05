using XLRaterContracts.Models.Profiler;

namespace XLRaterCore.AI
{
    public static class ColumnRoleDetector
    {
        public static string DetectRole(ColumnProfile col)
        {
            var name = col.Name != null ? col.Name.ToLowerInvariant() : "";
            var type = col.DType != null ? col.DType.ToLowerInvariant() : "";

            // date detection
            if (name.Contains("date") || name.Contains("time") || type.Contains("date"))
                return "date";

            // cardinality based key detection
            if (col.RowCount > 0)
            {
                double ratio = (double)col.DistinctCount / col.RowCount;

                if (ratio > 0.9)
                    return "key";
            }

            // numeric → measure
            if (type.Contains("int") ||
                type.Contains("double") ||
                type.Contains("decimal") ||
                type.Contains("float"))
                return "measure";

            return "dimension";
        }
    }
}