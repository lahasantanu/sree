using System;
using System.Collections.Generic;
using System.Data;
using Apache.Arrow;
using Apache.Arrow.Arrays;
using Apache.Arrow.Types;

namespace XLRaterCore.Arrow
{
    public static class ExcelToArrowConverter
    {
        public static RecordBatch ToArrowRecordBatch(DataTable table)
        {
            if (table == null)
                throw new ArgumentNullException("table");

            List<Field> fields = new List<Field>();
            List<IArrowArray> arrays = new List<IArrowArray>();

            int rowCount = table.Rows.Count;

            foreach (DataColumn column in table.Columns)
            {
                Field field = new Field(
                    column.ColumnName,
                    GetArrowType(column.DataType),
                    true);

                fields.Add(field);

                IArrowArray array = BuildArray(column, table);

                arrays.Add(array);
            }

            Schema.Builder builder = new Schema.Builder();

            foreach (Field f in fields)
            {
                builder.Field(f);
            }

            Schema schema = builder.Build();

            return new RecordBatch(schema, arrays, rowCount);
        }

        private static IArrowArray BuildArray(DataColumn column, DataTable table)
        {
            Type type = column.DataType;

            if (type == typeof(int))
            {
                Int32Array.Builder builder = new Int32Array.Builder();

                foreach (DataRow row in table.Rows)
                {
                    if (row[column] == DBNull.Value)
                        builder.AppendNull();
                    else
                        builder.Append(System.Convert.ToInt32(row[column]));
                }

                return builder.Build();
            }

            if (type == typeof(double) || type == typeof(float))
            {
                DoubleArray.Builder builder = new DoubleArray.Builder();

                foreach (DataRow row in table.Rows)
                {
                    if (row[column] == DBNull.Value)
                        builder.AppendNull();
                    else
                        builder.Append(System.Convert.ToDouble(row[column]));
                }

                return builder.Build();
            }

            if (type == typeof(long))
            {
                Int64Array.Builder builder = new Int64Array.Builder();

                foreach (DataRow row in table.Rows)
                {
                    if (row[column] == DBNull.Value)
                        builder.AppendNull();
                    else
                        builder.Append(System.Convert.ToInt64(row[column]));
                }

                return builder.Build();
            }

            if (type == typeof(bool))
            {
                BooleanArray.Builder builder = new BooleanArray.Builder();

                foreach (DataRow row in table.Rows)
                {
                    if (row[column] == DBNull.Value)
                        builder.AppendNull();
                    else
                        builder.Append(System.Convert.ToBoolean(row[column]));
                }

                return builder.Build();
            }

            StringArray.Builder stringBuilder = new StringArray.Builder();

            foreach (DataRow row in table.Rows)
            {
                if (row[column] == DBNull.Value)
                    stringBuilder.AppendNull();
                else
                    stringBuilder.Append(row[column].ToString());
            }

            return stringBuilder.Build();
        }

        private static IArrowType GetArrowType(Type type)
        {
            if (type == typeof(int))
                return Int32Type.Default;

            if (type == typeof(long))
                return Int64Type.Default;

            if (type == typeof(double) || type == typeof(float))
                return DoubleType.Default;

            if (type == typeof(bool))
                return BooleanType.Default;

            return StringType.Default;
        }
    }
}