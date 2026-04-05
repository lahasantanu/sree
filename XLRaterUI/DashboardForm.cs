using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using XLRaterUI.Configs;
using Excel = Microsoft.Office.Interop.Excel;

namespace XLRaterUI
{
    public static class DashboardForm
    {
        private static Dashboard _dashboard;
        private static DashboardConfig _config;
        private static List<DashboardConfig> _configs;

        private static Excel.Application _excelApplication;
        private static List<string> _sheets;

        private static string _activeFilePath;

        public static string PopulateForm(string json, string activeCellAddress, Excel.Application app, List<string> sheets, string activeFilePath)
        {
            _sheets = sheets;
            _excelApplication = app;
            _activeFilePath = activeFilePath;
            _dashboard = new Dashboard();
            _configs = JsonConvert.DeserializeObject<List<DashboardConfig>>(json);

            _config = _configs.FirstOrDefault(x => x.DestinationAddress.Equals(activeCellAddress));

            if (_config != null)
            {
                RefreshUserForm();
            }
            else
            {
                _config = new DashboardConfig();
                _config.Slicers = null;
                _configs.Add(_config);
                ClearUserForm();
                _dashboard.TextBoxDestinationAddress.Text = activeCellAddress;
                _config.DestinationAddress = _dashboard.TextBoxDestinationAddress.Text;

                _dashboard.ButtonUpdate.IsEnabled = false;
            }

            _dashboard.ShowDialog();
            return JsonConvert.SerializeObject(_configs, Formatting.Indented);
        }

        public static void UpdateDataRange()
        {
            var dataRangeAddress = _dashboard.TextBoxRefRange.Text;
            try
            {
                if (dataRangeAddress.ToLower().Contains("select"))
                {
                    PopulateQueryHeader(_activeFilePath, dataRangeAddress);
                }
                else
                {
                    //Excel.Range dataRange = _excelApplication.Range[dataRangeAddress];
                    //PopulateListBoxFields(dataRange);
                    PopulateListBoxFields(_activeFilePath, dataRangeAddress);
                }

            }
            catch
            {
                // ignored
            }
        }

        private static void PopulateQueryHeader(string fileName,string query)
        {
            var fields = new List<string>();
            _dashboard.ListBoxFields.Items.Clear();

            var sqlQuery = query.Replace("select", "select top 1 ");
            var data = Connection.GetDataFromExcelFile(fileName, sqlQuery);

            foreach (DataColumn col in data.Columns) _dashboard.ListBoxFields.Items.Add($"[{col}]"); ;
        }

        //private static void PopulateListBoxFields(Excel.Range dataRange)
        private static void PopulateListBoxFields(string fileName, string rangeAddress)
        {

            var fields = new List<string>();
            _dashboard.ListBoxFields.Items.Clear();

            var rangeAddressQuoted = ConvertToQuotedSheetName(rangeAddress);
            var sqlQuery = $"SELECT TOP 1 * FROM [{rangeAddressQuoted.Replace("'", "").Replace("!","$")}]";
            var data = Connection.GetDataFromExcelFile(fileName, sqlQuery);

            foreach (DataColumn col in data.Columns) _dashboard.ListBoxFields.Items.Add($"[{col}]"); ;

            //var fields = new List<string>();
            //_dashboard.ListBoxFields.Items.Clear();

            //for (int i = 1; i < dataRange.Columns.Count + 1; i++)
            //{
            //    var field = (string)(dataRange.Cells[1, i] as Excel.Range)?.Value2;
            //    if (!string.IsNullOrEmpty(field))
            //    {
            //        fields.Add(field);
            //    }
            //}

            //foreach (var field in fields)
            //    _dashboard.ListBoxFields.Items.Add($"[{field}]");
        }

        public static void GetRangeAddress()
        {
            _dashboard.Hide();
            _dashboard.TextBoxRefRange.Text = GetSelectedInputRange();
            _dashboard.ShowDialog();
        }

        public static string GetSelectedInputRange()
        {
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
            catch { }
            return "";
        }

        public static void UpdateConfig()
        {
            if (_config.RefRange == null)
            {
                _config.Fields = new List<string>();
                _config.SelectedColumns = new List<string>();
                _config.GroupBy = new List<string>();
                _config.OrderBy = new List<string>();
            }

            _config.DestinationAddress = _dashboard.TextBoxDestinationAddress.Text;
            _config.RefRange = _dashboard.TextBoxRefRange.Text;
            _config.Top = _dashboard.TextBoxFirst.Text;

            _config.Fields.Clear();
            foreach (var item in _dashboard.ListBoxFields.Items)
                _config.Fields.Add(item.ToString());

            _config.SelectedColumns.Clear();
            foreach (var item in _dashboard.ListBoxSelectedColumn.Items)
                _config.SelectedColumns.Add(item.ToString());

            _config.GroupBy.Clear();
            foreach (var item in _dashboard.ListBoxGroupBy.Items)
                _config.GroupBy.Add(item.ToString());

            _config.OrderBy.Clear();
            foreach (var item in _dashboard.ListBoxOrderBy.Items)
                _config.OrderBy.Add(item.ToString());

            _config.Where = _dashboard.TextBoxWhere.Text;
            if (_dashboard.CheckBoxTranspose.IsChecked != null)
                _config.Transpose = (bool)_dashboard.CheckBoxTranspose.IsChecked;

            _dashboard.ButtonUpdate.IsEnabled = false;
        }

        private static void RefreshUserForm()
        {
            ClearUserForm();

            _dashboard.TextBoxRefRange.Text = _config.RefRange;
            _dashboard.TextBoxDestinationAddress.Text = _config.DestinationAddress;
            _dashboard.TextBoxFirst.Text = _config.Top;

            //foreach (var field in _config.Fields) _dashboard.ListBoxFields.Items.Add(field);
            if (_config.SelectedColumns != null)
            {
                foreach (var field in _config.SelectedColumns)
                    _dashboard.ListBoxSelectedColumn.Items.Add(field);
            }

            if (_config.GroupBy != null)
            {
                foreach (var field in _config.GroupBy)
                    _dashboard.ListBoxGroupBy.Items.Add(field);
            }

            if (_config.OrderBy != null)
            {
                foreach (var field in _config.OrderBy)
                    _dashboard.ListBoxOrderBy.Items.Add(field);
            }

            _dashboard.TextBoxWhere.Text = _config.Where;
            _dashboard.CheckBoxTranspose.IsChecked = _config.Transpose;
            _dashboard.ButtonUpdate.IsEnabled = false;
        }

        private static void ClearUserForm()
        {
            _dashboard.TextBoxRefRange.Text = string.Empty;
            _dashboard.TextBoxDestinationAddress.Text = string.Empty;
            _dashboard.TextBoxFirst.Text = string.Empty;

            _dashboard.ListBoxFields.Items.Clear();
            _dashboard.ListBoxSelectedColumn.Items.Clear();
            _dashboard.ListBoxGroupBy.Items.Clear();
            _dashboard.ListBoxOrderBy.Items.Clear();


            _dashboard.TextBoxWhere.Text = string.Empty;
            _dashboard.CheckBoxTranspose.IsChecked = false;
        }

        public static void NextConfig()
        {
            var currentConfigIndex = _configs.IndexOf(_config);

            if (currentConfigIndex.Equals(_configs.Count - 1))
                return;

            _config = _configs[currentConfigIndex + 1];

            RefreshUserForm();
        }

        public static void PreviousConfig()
        {
            var currentConfigIndex = _configs.IndexOf(_config);

            if (currentConfigIndex.Equals(0))
                return;

            _config = _configs[currentConfigIndex - 1];

            RefreshUserForm();
        }

        public static void OnClosing()
        {
            _config = _configs.LastOrDefault();
            if (_config != null && _config.RefRange == null)
            {
                _configs.Remove(_config);
            }
        }

        public static void DeleteConfig()
        {
            if (_config == null) return;

            var currentConfigIndex = _configs.IndexOf(_config);
            _configs.Remove(_config);

            if (_configs.Count == currentConfigIndex)
                currentConfigIndex--;

            if (currentConfigIndex < 0)
            {
                _dashboard.Close();
                MessageBox.Show("All configs of dashboard are deleted");
                return;
            }

            _config = _configs[currentConfigIndex];
            RefreshUserForm();
        }

        public static string GetQueryFromQueryBuilder()
        {
            return QueryBuilderForm.PopulateForms(_excelApplication, _activeFilePath);
        }

        public static string ConvertToQuotedSheetName(string rangeReference)
        {
            if (string.IsNullOrEmpty(rangeReference))
                return rangeReference;

            // Pattern to match sheet name followed by exclamation mark and range
            // Handles sheet names with and without quotes, and with spaces
            string pattern = @"^(?:'?(.*?)'?!)?(.*)$";

            Match match = Regex.Match(rangeReference, pattern);

            if (match.Success)
            {
                string sheetName = match.Groups[1].Value;
                string range = match.Groups[2].Value;

                // If sheet name exists and contains spaces or special characters, ensure it's quoted
                if (!string.IsNullOrEmpty(sheetName))
                {
                    // Check if sheet name contains spaces, special characters, or is already quoted
                    if (sheetName.Contains(" ") || sheetName.Contains("'") ||
                        sheetName.Contains("-") || sheetName.Contains("&") ||
                        !Regex.IsMatch(sheetName, @"^[a-zA-Z0-9_]+$"))
                    {
                        // Ensure sheet name is properly quoted (escape single quotes if they exist)
                        sheetName = "'" + sheetName.Replace("'", "''") + "'";
                    }

                    return $"{sheetName}!{range}";
                }
                else
                {
                    // No sheet name provided, return as is
                    return rangeReference;
                }
            }

            return rangeReference;
        }
    }
}
