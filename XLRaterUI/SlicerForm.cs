using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using XLRaterUI.Configs;

namespace XLRaterUI
{

    public static class SlicerForm
    {
        private static Slicer _slicer;

        private static List<SlicerTable> _slicerTables;
        private static List<SlicerTable> _selectedSlicerTables;

        private static DashboardConfig _config;
        private static List<DashboardConfig> _configs;

        private static string _activeFilePath;

        private static bool _reload;

        public static ReloadConfig PopulateForm(string json, string activeCellAddress, string activeFilePath)
        {
            _slicer = new Slicer();

            _activeFilePath = activeFilePath;
            _selectedSlicerTables = new List<SlicerTable>();
            _reload = false;

            _configs = JsonConvert.DeserializeObject<List<DashboardConfig>>(json);

            _config = _configs.FirstOrDefault(x => x.DestinationAddress.Equals(activeCellAddress));

            // Get the data for the _slicerTables from _config data maaking query
            _selectedSlicerTables = _config.Slicers != null ? JsonConvert.DeserializeObject<List<SlicerTable>>(_config.Slicers) : null;

            var dataTable = RunQuery();
            _slicerTables = new List<SlicerTable>();
            foreach (var columns in dataTable.Columns)
            {
                var columnName = columns.ToString();

                List<string> uniqueRecords = (from DataRow row in dataTable.Rows
                                              select Convert.ToString(row[columnName])).Distinct().ToList();


                var selectedColumn = _selectedSlicerTables?.FirstOrDefault(t => t.FieldName == columnName);

                var selectedList = new List<string>();
                if (selectedColumn != null)
                {
                    selectedList.AddRange(from fd in selectedColumn.FieldDetail
                                          where fd.IsSelected
                                          select fd.Content);
                }

                var list = new List<ListBoxCheckBoxDetail>();
                foreach (var record in uniqueRecords.Where(r => r != string.Empty))
                {
                    var isSelected = selectedList.Contains(record);
                    list.Add(new ListBoxCheckBoxDetail { Content = record, IsSelected = isSelected });
                }

                _slicerTables.Add(new SlicerTable
                {
                    FieldName = columnName,
                    DataType = dataTable.Columns[columnName].DataType.ToString(),
                    FieldDetail = list
                });
            }

            _slicer.ListBoxColumnName.Items.Clear();

            foreach (var table in _slicerTables)
            {
                _slicer.ListBoxColumnName.Items.Add(table.FieldName);
            }

            _slicer.GridTable1.Visibility = Visibility.Hidden;
            _slicer.GridTable2.Visibility = Visibility.Hidden;
            _slicer.GridTable3.Visibility = Visibility.Hidden;

            _slicer.ListBoxSelectedColumn1.Visibility = Visibility.Hidden;
            _slicer.ListBoxSelectedColumn2.Visibility = Visibility.Hidden;
            _slicer.ListBoxSelectedColumn3.Visibility = Visibility.Hidden;


            if (_selectedSlicerTables != null && _selectedSlicerTables.Count > 0)
            {
                foreach (var table in _selectedSlicerTables.ConvertAll(t => t.FieldName))
                {
                    RemoveSlicer(table);
                    var slicer = _slicerTables.FirstOrDefault(t => t.FieldName == table);
                    _selectedSlicerTables.Add(slicer);
                }
            }

            PopulateSlicer();
            _slicer.ShowDialog();

            _slicerTables.ForEach(table =>
                    table.FieldDetail = table.FieldDetail.Where(fd => fd.IsSelected).ToList());

            var filteredTables = _selectedSlicerTables.Where(table => table.FieldDetail?.Any() == true).ToList();
            _config.Slicers = JsonConvert.SerializeObject(filteredTables, Formatting.None);

            return new ReloadConfig { Reload = _reload, JsonConfig = JsonConvert.SerializeObject(_configs, Formatting.Indented) };
        }


        public static void AddSlicer()
        {

            if (_selectedSlicerTables?.Count >= 3)
            {
                return;
            }

            var slicerName = _slicer.ListBoxColumnName.SelectedItem as string;

            if (_selectedSlicerTables != null && _selectedSlicerTables.Contains(_slicerTables.FirstOrDefault(t => t.FieldName == slicerName)))
                return;

            var slicer = _slicerTables.FirstOrDefault(t => t.FieldName == slicerName);

            if (slicer != null)
            {
                if (_selectedSlicerTables == null)
                {
                    _selectedSlicerTables = new List<SlicerTable> { slicer };
                }
                else
                {
                    _selectedSlicerTables.Add(slicer);
                }
            }

            PopulateSlicer();
        }

        public static void RemoveSlicer(object content)
        {
            var slicerName = content as string;
            var slicer = _selectedSlicerTables.FirstOrDefault(x => x.FieldName == slicerName);

            _selectedSlicerTables.Remove(slicer);
            PopulateSlicer();
        }

        public static void ReloadForm()
        {
            _slicer.Close();
            _reload = true;
        }

        public static void PopulateSlicer()
        {
            ResetSlicer();
            if (_selectedSlicerTables == null || _selectedSlicerTables.Count == 0) return;

            var index = 0;
            foreach (var slicer in _selectedSlicerTables)
            {
                index++;

                if (index == 1)
                {
                    _slicer.LabelSelectedColumn1.Content = slicer.FieldName;
                    _slicer.GridTable1.Visibility = Visibility.Visible;
                    _slicer.GridSearch1.Visibility = Visibility.Visible;
                    _slicer.ListBoxSelectedColumn1.Visibility = Visibility.Visible;
                    _slicer.TextBoxSearch1.Visibility = Visibility.Collapsed;

                    _slicer.ListBoxSelectedColumn1.ItemsSource = slicer.FieldDetail;
                }
                if (index == 2)
                {
                    _slicer.LabelSelectedColumn2.Content = slicer.FieldName;
                    _slicer.GridTable2.Visibility = Visibility.Visible;
                    _slicer.GridSearch2.Visibility = Visibility.Visible;
                    _slicer.ListBoxSelectedColumn2.Visibility = Visibility.Visible;
                    _slicer.TextBoxSearch2.Visibility = Visibility.Collapsed;

                    _slicer.ListBoxSelectedColumn2.ItemsSource = slicer.FieldDetail;
                }
                if (index == 3)
                {
                    _slicer.LabelSelectedColumn3.Content = slicer.FieldName;
                    _slicer.GridTable3.Visibility = Visibility.Visible;
                    _slicer.GridSearch3.Visibility = Visibility.Visible;
                    _slicer.ListBoxSelectedColumn3.Visibility = Visibility.Visible;
                    _slicer.TextBoxSearch3.Visibility = Visibility.Collapsed;

                    _slicer.ListBoxSelectedColumn3.ItemsSource = slicer.FieldDetail;
                }
            }
        }

        private static void FilterList(int slicerIndex, string filterText, System.Windows.Controls.ListBox listBox)
        {
            if (_selectedSlicerTables.Count > slicerIndex)
            {
                var slicer = _selectedSlicerTables[slicerIndex];
                var items = slicer.FieldDetail;

                // Numeric filter: >=, <=, >, <
                string[] operators = { ">=", "<=", ">", "<" };
                string op = operators.FirstOrDefault(o => filterText.StartsWith(o));
                double threshold = 0;

                if (op != null && double.TryParse(filterText.Substring(op.Length).Trim(), out threshold))
                {
                    var filtered = items.Where(fd =>
                    {
                        if (double.TryParse(fd.Content, out double value))
                        {
                            switch (op)
                            {
                                case ">=": return value >= threshold;
                                case "<=": return value <= threshold;
                                case ">": return value > threshold;
                                case "<": return value < threshold;
                            }
                        }
                        return false;
                    }).ToList();

                    listBox.ItemsSource = filtered;
                    return;
                }

                // Default: contains (case-insensitive)
                if (string.IsNullOrEmpty(filterText))
                {
                    listBox.ItemsSource = items;
                }
                else
                {
                    var filtered = items
                        .Where(fd => fd.Content != null &&
                                     fd.Content.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0)
                        .ToList();
                    listBox.ItemsSource = filtered;
                }
            }
        }

        public static void FilterList1()
        {
            var filter1 = _slicer.TextBoxSearch1.Text?.Trim() ?? string.Empty;
            FilterList(0, filter1, _slicer.ListBoxSelectedColumn1);
        }

        public static void FilterList2()
        {
            var filter2 = _slicer.TextBoxSearch2.Text?.Trim() ?? string.Empty;
            FilterList(1, filter2, _slicer.ListBoxSelectedColumn2);
        }

        public static void FilterList3()
        {
            var filter3 = _slicer.TextBoxSearch3.Text?.Trim() ?? string.Empty;
            FilterList(2, filter3, _slicer.ListBoxSelectedColumn3);
        }

        public static void ResetSlicer()
        {

            _slicer.LabelSelectedColumn1.Content = "";
            _slicer.GridTable1.Visibility = Visibility.Hidden;
            _slicer.GridSearch1.Visibility = Visibility.Hidden;           
            _slicer.TextBoxSearch1.Visibility = Visibility.Hidden;
            _slicer.ListBoxSelectedColumn1.Visibility = Visibility.Hidden;

            _slicer.LabelSelectedColumn2.Content = "";
            _slicer.GridTable2.Visibility = Visibility.Hidden;
            _slicer.GridSearch2.Visibility = Visibility.Hidden;
            _slicer.TextBoxSearch2.Visibility = Visibility.Hidden;
            _slicer.ListBoxSelectedColumn2.Visibility = Visibility.Hidden;

            _slicer.LabelSelectedColumn3.Content = "";
            _slicer.GridTable3.Visibility = Visibility.Hidden;
            _slicer.GridSearch3.Visibility = Visibility.Hidden;
            _slicer.TextBoxSearch3.Visibility = Visibility.Hidden;
            _slicer.ListBoxSelectedColumn3.Visibility = Visibility.Hidden;

        }

        private static System.Data.DataTable RunQuery()
        {
            var selectedColumn = string.Join(",", _config.SelectedColumns);
            var groupBy = string.Join(",", _config.GroupBy);
            var orderBy = ConvertToOrderByFormat(_config.OrderBy);
            var where = string.IsNullOrWhiteSpace(_config.Where) ? "" : $" WHERE {_config.Where}";

            var top = string.IsNullOrWhiteSpace(_config.Top) ? "" : $"TOP {_config.Top}";
            var fields = string.IsNullOrWhiteSpace(selectedColumn) ? "*" : selectedColumn;
            var groupByQuery = string.IsNullOrWhiteSpace(groupBy) ? "" : $"GROUP BY {groupBy}";
            var orderByQuery = string.IsNullOrWhiteSpace(orderBy) ? "" : $"ORDER BY {orderBy}";

            var isQuery = _config.RefRange.IndexOf("select", StringComparison.OrdinalIgnoreCase) >= 0;

            var table = isQuery ? _config.RefRange : _config.RefRange.Replace("$", "").Replace("!", "$").Replace("'", "");

            var query = $"SELECT {fields} FROM " + (isQuery ? $"({table})" : $"[{table}]") +
                    $" {where}" +
                    $" {groupByQuery}" +
                    $" {orderByQuery}";

            query = top.Equals("") ? query : $"SELECT {top} * FROM ({query})";

            var data = Connection.GetDataFromExcelFile(_activeFilePath, query);

            return data;
        }

        private static string ConvertToOrderByFormat(IEnumerable<string> orderByList)
        {
            var convertedList = new List<string>();

            foreach (var orderBy in orderByList)
            {
                if (orderBy.Contains("<asc>"))
                    convertedList.Add($"{orderBy.Replace("<asc> ", "")} ASC");
                if (orderBy.Contains("<desc>"))
                    convertedList.Add($"{orderBy.Replace("<desc> ", "")} DESC");
            }

            return string.Join(",", convertedList);
        }
    }
}
