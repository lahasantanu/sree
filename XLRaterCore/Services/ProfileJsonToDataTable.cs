using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Web.Script.Serialization;

namespace XLRaterCore.Services
    {
    public static class ProfileJsonToDataTable
    {
        public static DataTable Convert(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new Exception("Profile JSON is empty.");

            var serializer = new JavaScriptSerializer();
            var root = serializer.Deserialize<Dictionary<string, object>>(json);

            if (root == null || !root.ContainsKey("profile") || root["profile"] == null)
                throw new Exception("Profile JSON missing 'profile'.");

            var profileList = root["profile"] as System.Collections.ArrayList;
            if (profileList == null)
                throw new Exception("Profile is not an array.");

            var table = new DataTable("Profile");

            table.Columns.Add("Column");
            table.Columns.Add("Type");
            table.Columns.Add("Nulls", typeof(int));
            table.Columns.Add("MissingPct", typeof(double));
            table.Columns.Add("NonNulls", typeof(int));
            table.Columns.Add("Unique", typeof(int));
            table.Columns.Add("Min", typeof(double));
            table.Columns.Add("Max", typeof(double));
            table.Columns.Add("Mean", typeof(double));
            table.Columns.Add("StdDev", typeof(double));
            table.Columns.Add("CV", typeof(double));
            table.Columns.Add("Skew", typeof(double));
            table.Columns.Add("Kurtosis", typeof(double));
            table.Columns.Add("Outliers_IQR", typeof(int));
            table.Columns.Add("Outliers_Z", typeof(int));
            table.Columns.Add("TopValues");

            foreach (var item in profileList)
            {
                var col = item as Dictionary<string, object>;
                if (col == null)
                    continue;

                table.Rows.Add(
                    col.ContainsKey("column") ? col["column"] : null,
                    col.ContainsKey("dtype") ? col["dtype"] : null,
                    ToInt(col, "nulls"),
                    ToDouble(col, "missing_pct"),
                    ToInt(col, "non_nulls"),
                    ToInt(col, "unique"),
                    ToDouble(col, "min"),
                    ToDouble(col, "max"),
                    ToDouble(col, "mean"),
                    ToDouble(col, "std"),
                    ToDouble(col, "cv"),
                    ToDouble(col, "skew"),
                    ToDouble(col, "kurtosis"),
                    ToInt(col, "outliers_iqr"),
                    ToInt(col, "outliers_z"),
                    col.ContainsKey("top_values")
                        ? serializer.Serialize(col["top_values"])
                        : null
                );
            }

            return table;
        }


        private static int? ToInt(Dictionary<string, object> d, string key)
        {
            if (!d.ContainsKey(key) || d[key] == null)
                return null;

            var v = d[key];

            if (v is int) return (int)v;
            if (v is long) return System.Convert.ToInt32(v);
            if (v is double) return System.Convert.ToInt32((double)v);
            if (v is decimal) return System.Convert.ToInt32((decimal)v);

            int parsed;
            return int.TryParse(v.ToString(), out parsed)
                ? parsed
                : (int?)null;
        }

        private static double? ToDouble(Dictionary<string, object> d, string key)
        {
            if (!d.ContainsKey(key) || d[key] == null)
                return null;

            var v = d[key];

            if (v is double) return (double)v;
            if (v is float) return System.Convert.ToDouble(v);
            if (v is decimal) return System.Convert.ToDouble(v);
            if (v is int) return System.Convert.ToDouble(v);
            if (v is long) return System.Convert.ToDouble(v);

            double parsed;
            return double.TryParse(v.ToString(), out parsed)
                ? parsed
                : (double?)null;
        }
    }
}

