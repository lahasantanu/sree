using System;
using XLRaterContracts.Models.Profiler;

namespace XLRaterContracts.Extensions
{
    public static class ColumnProfileExtensions
    {
        public static bool IsNumeric(this ColumnProfile p)
        {
            if (p?.DType == null)
                return false;

            switch (p.DType.ToLowerInvariant())
            {
                case "int":
                case "int64":
                case "float":
                case "float64":
                case "double":
                case "decimal":
                case "numeric":
                    return true;
                default:
                    return false;
            }
        }

        public static bool IsCategorical(this ColumnProfile p)
        {
            if (p?.DType == null)
                return false;

            switch (p.DType.ToLowerInvariant())
            {
                case "object":
                case "string":
                case "category":
                    return true;
                default:
                    return false;
            }
        }

        public static bool IsDate(this ColumnProfile p)
        {
            if (p?.DType == null)
                return false;

            return p.DType.ToLowerInvariant().Contains("date");
        }
    }
}
