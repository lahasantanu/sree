using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using Excel = Microsoft.Office.Interop.Excel;

namespace XLRaterUI
{
    public static class QueryBuilderForm
    {
        private static QueryBuilder _queryBuilder;
        private static Excel.Application _excelApplication;
        private static string _filePath;
        private static TableDetails[] _tableDetails;
        private static string _database;
        private static string _query;
        private static string _header;
        private static string _delimiter;

        public static void Show()
        {
            _queryBuilder = new QueryBuilder();
            _queryBuilder.ShowDialog();
        }

        public static void Unload()
        {
            _queryBuilder.Hide();
            _queryBuilder.Close();
        }

        public static string PopulateForms(Excel.Application app, string filePath, string database = "Excel", string header = "Yes", string delimiter = "")
        {
            try
            {
                _excelApplication = app;
                _query = string.Empty;
                _tableDetails = new TableDetails[3];
                _database = database.ToLower();
                _header = header;
                _delimiter = delimiter;

                _filePath = filePath;
                _queryBuilder = new QueryBuilder();

                string[] tableNames = new string[] { };

                switch (_database)
                {
                    case "excel":
                        tableNames = GetExcelSheetNames(filePath);
                        break;
                    case "text":
                        tableNames = new[] { Path.GetFileName(_filePath) };
                        break;
                    case "csv":
                        tableNames = GetFilesFromFolder(filePath);
                        break;
                    case "xml":
                        tableNames = new[] {Path.GetFileName(_filePath)};
                        break;
                    case "access":
                        tableNames = GetAccessTableNames(filePath);
                        break;
                    case "oracle":
                        break;
                }

                _queryBuilder.ListBoxWorksheets.ItemsSource = tableNames;

                _queryBuilder.ShowDialog();
                return _query;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string[] GetFilesFromFolder(string fullFileName)
        {
            var targetDirectory = Path.GetDirectoryName(fullFileName);
            var fileExtension = Path.GetExtension(fullFileName);

            string[] fileEntries = Directory.GetFiles(targetDirectory?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), $"*{fileExtension}");
            string[] fileNames = fileEntries.Select(Path.GetFileName).ToArray();

            return fileNames;
        }

        private static string[] GetExcelSheetNames(string filePath)
        {
            var tableNames = Connection.GetExcelSheetNames(filePath);

            try
            {
                tableNames = tableNames.Where(c => !(c.Equals("'-+lock+-$'") || c.StartsWith("XL_"))).ToArray();
                tableNames = tableNames.Where(c => c.Contains("$") || c.EndsWith("_XLDataSheet")).ToArray();
                tableNames = tableNames.Distinct().ToArray();
            }
            catch
            {
                // ignored
            }

            return tableNames;
        }

        private static string[] GetAccessTableNames(string filePath)
        {
            var tableNames = Connection.GetAccessTableNames(filePath);
            try
            {
                tableNames = tableNames.Where(c => !c.ToLower().StartsWith("msys")).ToArray();
            }
            catch
            {
                // ignored
            }

            return tableNames;
        }

        public static void UpdateTextBoxQuery()
        {
            try
            {
                var columns = "*";
                if (_queryBuilder.ListBoxSelectedFields.Items.Count != 0)
                {
                    var fields = _queryBuilder.ListBoxSelectedFields.Items.OfType<string>().Select(c => c.ToString());
                    columns = string.Join(",", fields);
                }
                _queryBuilder.TextBoxQuery.Text = $"SELECT {columns} {GetFormClause()}";
            }
            catch
            {
                // ignored
            }
        }

        public static string GetFormClause()
        {
            if (_queryBuilder.TextBlockJoin2.IsVisible)
            {
                if (_queryBuilder.TextBlockJoin2.Text != "configure join" && _queryBuilder.TextBlockJoin1.Text != "configure join")
                {
                    return $" FROM ({_queryBuilder.TextBlockJoin1.Text}) {_queryBuilder.TextBlockJoin2.Text}";
                }
            }

            if (_queryBuilder.TextBlockJoin1.IsVisible)
            {
                if (_queryBuilder.TextBlockJoin1.Text != "configure join")
                {
                    return $" FROM ({_queryBuilder.TextBlockJoin1.Text})";
                }
            }

            if (_queryBuilder.TextBlockT1.IsVisible)
            {
                return $" FROM [{_queryBuilder.TextBlockT1.Text}] AS t1";
            }

            return string.Empty;
        }

        public static void UpdateListBoxT1()
        {
            var tableName = _queryBuilder.TextBlockT1.Text.Replace("!", "$");
            var fields = GetColumnNames(_filePath, tableName);
            _queryBuilder.ListBoxT1.ItemsSource = fields;
            UpdateTableDetails(1, tableName, fields);
        }

        public static void UpdateListBoxT2()
        {
            var tableName = _queryBuilder.TextBlockT2.Text.Replace("!", "$");
            var fields = GetColumnNames(_filePath, tableName);
            _queryBuilder.ListBoxT2.ItemsSource = fields;
            UpdateTableDetails(2, tableName, fields);
        }

        public static void UpdateListBoxT3()
        {
            var tableName = _queryBuilder.TextBlockT3.Text.Replace("!", "$");
            var fields = GetColumnNames(_filePath, tableName);
            _queryBuilder.ListBoxT3.ItemsSource = fields;
            UpdateTableDetails(1, tableName, fields);
        }

        public static void InsertTableInListBox(string selectedTable)
        {
            if (!_queryBuilder.ListBoxT1.IsVisible)
            {
                _queryBuilder.GridTable1.Visibility = Visibility.Visible;
                _queryBuilder.TextBlockT1.Visibility = Visibility.Visible;
                _queryBuilder.ListBoxT1.Visibility = Visibility.Visible;

                _tableDetails[0] = new TableDetails {
                    Id = 1,
                    Name = selectedTable,
                    Fields = GetColumnNames(_filePath, selectedTable)
                };

                _queryBuilder.TextBlockT1.Text = selectedTable;
                _queryBuilder.ListBoxT1.ItemsSource = _tableDetails[0].Fields;

                return;
            }

            if (!_queryBuilder.ListBoxT2.IsVisible)
            {
                _queryBuilder.GridTable2.Visibility = Visibility.Visible;
                _queryBuilder.TextBlockT2.Visibility = Visibility.Visible;
                _queryBuilder.ListBoxT2.Visibility = Visibility.Visible;

                _tableDetails[1] = new TableDetails
                {
                    Id = 2,
                    Name = selectedTable,
                    Fields = GetColumnNames(_filePath, selectedTable)
                };

                _queryBuilder.TextBlockT2.Text = selectedTable;
                _queryBuilder.ListBoxT2.ItemsSource = _tableDetails[1].Fields;

                _queryBuilder.TextBlockJoin1.Visibility = Visibility.Visible;

                return;
            }

            if (!_queryBuilder.ListBoxT3.IsVisible)
            {
                _queryBuilder.GridTable3.Visibility = Visibility.Visible;
                _queryBuilder.TextBlockT3.Visibility = Visibility.Visible;
                _queryBuilder.ListBoxT3.Visibility = Visibility.Visible;

                _tableDetails[2] = new TableDetails
                {
                    Id = 3,
                    Name = selectedTable,
                    Fields = GetColumnNames(_filePath, selectedTable)
                };

                _queryBuilder.TextBlockT3.Text = selectedTable;
                _queryBuilder.ListBoxT3.ItemsSource = _tableDetails[2].Fields;

                _queryBuilder.TextBlockJoin2.Visibility = Visibility.Visible;

                return;
            }
        }

        public static List<string> GetColumnNames(string filePath, string tableName="", string range = "",
            string delimiter = "", bool importAsText = false)
        {
            var columnNames = new List<string>();

            var fileType = Path.GetExtension(filePath);

            if (fileType == null)
                return columnNames;

            string query;
            DataTable dt = new DataTable();

            if (fileType.Contains("xls"))
            {
                var table = tableName + range;
                query = $"SELECT TOP 1 * FROM [{table}]";
                dt = Connection.GetDataFromExcelFile(filePath, query, _header.ToLower().Contains("y"));
            }
            else if (fileType.Contains("txt") || fileType.Contains("csv"))
            {
                query = $"SELECT TOP 1 * FROM [{tableName}]";
                dt = Connection.GetDataFromTextFile(filePath, query, _delimiter, importAsText, 0, _header.ToLower().Contains("y"));
            }
            else if (fileType.Contains("xml"))
            {
                query = $"SELECT TOP 1 * FROM [{tableName}]";
                dt = Connection.GetDataFromXmlFile(filePath, query);
            }
            else if (fileType.Contains("mdb") || fileType.Contains("accdb"))
            {
                query = $"SELECT TOP 1 * FROM [{tableName}]";
                dt = Connection.GetDataFromAccess(filePath, query);
            }
            columnNames.AddRange(dt.Columns.Cast<DataColumn>().Select(col => col.ColumnName));

            return columnNames;
        }

        public static string GetJoinQuery(int joinIndex)
        {
            return ConfigureJoinForm.GetJoinQuery(joinIndex, _tableDetails, _database);
        }

        public static void ClearTableDetails(int tableIndex)
        {
            try
            {
                _tableDetails[tableIndex].Id = 0;
                _tableDetails[tableIndex].Name = string.Empty;
                _tableDetails[tableIndex].Fields = null;
            }
            catch
            {
                // ignored
            }
        }

        public static void UpdateTableDetails(int tableIndex, string tableName, List<string> fields)
        {
            try
            {
                _tableDetails[tableIndex - 1].Id = tableIndex;
                _tableDetails[tableIndex - 1].Name = tableName;
                _tableDetails[tableIndex - 1].Fields = fields;
            }
            catch
            {
                // ignored
            }
        }



        public static void AddToListBoxSelectedFields(string table, string item)
        {
            var fieldName = GetFieldName($"{table}.[{item}]");
            _queryBuilder.ListBoxSelectedFields.Items.Add(fieldName);
        }

        private static string GetFieldName(string fieldName)
        {
            var i = 1;
            var newFieldName = fieldName;
            while (_queryBuilder.ListBoxSelectedFields.Items.Contains(newFieldName))
            {
                newFieldName = $"{fieldName} AS " +
                               $"[{fieldName.Replace("[","").Replace("]","").Substring(fieldName.IndexOf(".", StringComparison.Ordinal) + 1)}_{i}]";
                i++;
            }
            return newFieldName;
        }

        public static void RemoveFieldsOfTable(string table)
        {
            try
            {
                for (var index = _queryBuilder.ListBoxSelectedFields.Items.Count -1 ; index >= 0 ; index--)
                {
                    var item = _queryBuilder.ListBoxSelectedFields.Items[index];
                    if (item.ToString().StartsWith(table))
                    {
                        _queryBuilder.ListBoxSelectedFields.Items.Remove(item);
                    }
                }
            }
            catch
            {
                // ignored
            }
        }

        public static void UpdateQuery()
        {
            _query = _queryBuilder.TextBoxQuery.Text;
            _queryBuilder.Hide();
            _queryBuilder.Close();
        }

        public static string GetRangeAddress()
        {
            var address = GetSelectedInputRange();
            return address;
            
        }

        public static string GetSelectedInputRange()
        {
            //_queryBuilder.Hide();
            try
            {
                Excel.Range range = null;
                range = _excelApplication.InputBox("", Title: "Select Range", Type: 8) as Microsoft.Office.Interop.Excel.Range;

                if (range != null)
                {
                    var sheet = range.Worksheet;
                    var sheetName = sheet.Name;
                    return sheetName + "!" + range.AddressLocal[null, null, Microsoft.Office.Interop.Excel.XlReferenceStyle.xlA1, null, null];
                }

            }
            catch { 
                    //skip
                    }
            //_queryBuilder.ShowDialog();
            return "";
        }
    }

    public class TableDetails
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<string> Fields { get; set; }
    }
}
