using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace XLRaterCore.Serialization
{
    public static class DataTableJsonSerializer
    {
        public static string SerializeRows(DataTable table)
        {
            var rows = new List<Dictionary<string, object>>();

            foreach (DataRow row in table.Rows)
            {
                var dict = new Dictionary<string, object>();

                foreach (DataColumn col in table.Columns)
                {
                    var value = row[col];
                    object jsonValue;

                    if (value == null || value == DBNull.Value)
                        jsonValue = null;
                    else
                        jsonValue = value;

                    dict[col.ColumnName] = jsonValue;
                }

                rows.Add(dict);
            }

            return JsonConvert.SerializeObject(rows);
        }




        private static string ValueToJson(object value)
        {
            if (value == null || value == DBNull.Value)
                return "null";

            if (value is bool)
                return ((bool)value) ? "true" : "false";

            if (value is DateTime)
                return "\"" + ((DateTime)value)
                    .ToString("o", CultureInfo.InvariantCulture) + "\"";

            if (IsNumber(value))
                return Convert.ToString(value, CultureInfo.InvariantCulture);

            return "\"" + Escape(value.ToString()) + "\"";
        }

        private static bool IsNumber(object value)
        {
            return value is sbyte || value is byte ||
                   value is short || value is ushort ||
                   value is int || value is uint ||
                   value is long || value is ulong ||
                   value is float || value is double ||
                   value is decimal;
        }

        private static string Escape(string s)
        {
            return s.Replace("\\", "\\\\")
                    .Replace("\"", "\\\"")
                    .Replace("\r", "")
                    .Replace("\n", "");
        }
    }
}
