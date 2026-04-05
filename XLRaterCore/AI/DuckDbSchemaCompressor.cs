using DuckDB.NET.Data;
using System.Text;

namespace XLRaterCore.AI
{
    public static class DuckDbSchemaCompressor
    {
        public static string Build(DuckDBConnection connection)
        {
            var sb = new StringBuilder();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT table_name, column_name
                    FROM information_schema.columns
                    ORDER BY table_name, ordinal_position
                ";

                using (var reader = cmd.ExecuteReader())
                {
                    string currentTable = null;
                    bool first = true;

                    while (reader.Read())
                    {
                        var table = reader.GetString(0);
                        var column = reader.GetString(1);

                        if (table != currentTable)
                        {
                            if (currentTable != null)
                                sb.AppendLine(")");

                            sb.Append(table);
                            sb.Append("(");

                            currentTable = table;
                            first = true;
                        }

                        if (!first)
                            sb.Append(", ");

                        sb.Append(column.ToLower());

                        first = false;
                    }

                    if (currentTable != null)
                        sb.AppendLine(")");
                }
            }

            return sb.ToString();
        }
    }
}