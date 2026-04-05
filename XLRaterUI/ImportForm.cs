using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using XLRaterUI.Configs;
using Newtonsoft.Json;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;

namespace XLRaterUI
{
    public static class ImportForm
    {
        private static Import _import;
        private static InputConfig _config;
        private static List<InputConfig> _configs;
        private static bool _enableEvent = false;

        public static string PopulateForms(string json, int rw)
        {
            try
            {
                _import = new Import();

                _configs = JsonConvert.DeserializeObject<List<InputConfig>>(json);
                if (_configs == null || _configs.Count <= 0)
                {
                    if (_configs == null) _configs = new List<InputConfig>();
                    //_configs.Add(new InputConfig(1));
                }

                _config = _configs.FirstOrDefault(c => c.ErrorLogCellAddress.EndsWith($"${rw}"));

                if (_config == null)
                {
                    var max = _configs.Count == 0 ? 0 : _configs.Select(x => x.Id).Max();
                    if (rw > max)
                    {
                        _config = new InputConfig(max + 1);
                        _configs.Add(_config);
                    }
                    else
                        _config = _configs.First(c => c.Id.Equals(1));
                }


                RefreshUserForm(_config);

                _import.ShowDialog();

                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
            catch 
            {
                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
        }

        public static void NextConfig()
        {
            if (!RequiredFieldsPresent())
                return;

            var hasFilePath = !(_config.FilePath.Equals(string.Empty) || _config.FilePath.Trim().Equals(""));

            var configId = _config.Id + 1;
            _config = _configs.FirstOrDefault(c => c.Id.Equals(configId));

            if (_config != null)
            {
                RefreshUserForm(_config);
            }
            else
            {
                if (hasFilePath)
                {
                    //_config = new InputConfig { Id = configId };
                    _config = new InputConfig(configId);
                    _configs.Add(_config);
                    RefreshUserForm(_config);
                    _enableEvent = true;
                }
                else
                {
                    _config = _configs.LastOrDefault();
                    RefreshUserForm(_config);
                }
            }
        }

        public static void PreviousConfig()
        {
            var configId = _config.Id - 1;

            if (configId == 0)
            {
                return;
            }

            _config = _configs.FirstOrDefault(c => c.Id.Equals(configId));

            if (_config != null)
            {
                RefreshUserForm(_config);
            }
        }

        public static bool RequiredFieldsPresent()
        {
            if (string.IsNullOrEmpty(_config.FilePath) || string.IsNullOrEmpty(_config.OutputSheet))
            {
                var requiredFields = (_config.FilePath == "" ? " - Database/File Type " : "")
                                     + (_config.OutputSheet == "" ? " - Destination sheet" : "");

                _import.TextBlockError.Text = $"Please fill the required fields {requiredFields}";
                return false;
            }

            _import.TextBlockError.Text = "";
            return true;
        }

        public static void ClearUserForm()
        {
            try
            {
                _enableEvent = false;
                _import.ButtonUpdate.IsEnabled = false;

                _import.TextBoxFilePath.Text = "";
                _import.GridExcel.Visibility = Visibility.Hidden;
                _import.GridText.Visibility = Visibility.Collapsed;

                _import.ComboBoxSheetName.Items.Clear();
                _import.TextBoxRange.Text = "";
                _import.TextBoxDelimiter.Text = "";
                _import.CheckBoxImportAsText.IsChecked = false;

                _import.TextBoxDestinationSheet.Text = "";

                _import.ListViewAvailableColumn.ItemsSource = null;
                _import.ListBoxSelectedColumn.Items.Clear();
                _import.ListBoxGroupBy.Items.Clear();
                _import.TextBoxUniqueKey.Text = "";

                _import.TextBoxCondition.Text = "";
                _import.TextBlockError.Text = "";
                _enableEvent = true;
            }
            catch 
            {
                _import.TextBlockError.Text = "";
                _enableEvent = true;
            }
        }


        public static void RefreshUserForm(InputConfig config)
        {
            try
            {
                ClearUserForm();

                _enableEvent = false;

                _import.Title = $"[{config.Id}] - Import";

                if (config.FilePath != null)
                {
                    EnableGridBasedOnFileType(config.FilePath);

                    _import.TextBoxFilePath.Text = config.FilePath;

                    var fileType = System.IO.Path.GetExtension(config.FilePath);
                    if (fileType.Contains("xls"))
                    {
                        GetAllExcelSheetName(config.FilePath);
                        _import.ComboBoxSheetName.Text = config.SheetName;
                    }

                    _import.TextBoxRange.Text = config.Range;

                    _import.TextBoxDelimiter.Text = config.SheetName;
                    _import.CheckBoxImportAsText.IsChecked = config.ImportAsText;

                    _import.ComboBoxHasHeader.Text = config.Header;
                    _import.TextBoxDestinationSheet.Text = config.OutputSheet;

                    GetSelectedColumnName(config.Columns);

                    foreach (var item in config.GroupBy) _import.ListBoxGroupBy.Items.Add(item);

                    _import.TextBoxUniqueKey.Text = config.UniqueKey;

                    _import.TextBoxCondition.Text = config.GroupBy.Any() ? config.Where : config.Conditions;

                    GetAvailableColumnName(config.FilePath, config.SheetName, config.Range, config.SheetName, true, config.Header?? "Yes");

                    _import.ButtonUpdate.IsEnabled = false;
                }

                _enableEvent = true;
                _import.TextBlockError.Text = string.Empty;
            }
            catch (Exception e)
            {
                _import.TextBlockError.Text = e.Message;
                _enableEvent = true;
            }
        }

        private static void GetAllExcelSheetName(string filePath)
        {
            var fileExtension = System.IO.Path.GetExtension(filePath);
            if (fileExtension != null && fileExtension.Contains("xls"))
            {
                var sheetNames = Connection.GetExcelSheetNames(filePath);
                var selectedSheetName = _import.ComboBoxSheetName.Text;

                _import.ComboBoxSheetName.Items.Clear();
                foreach (var sheetName in sheetNames)
                {
                    if (sheetName != null)
                    {
                        var newSheetName = GetSheetName(sheetName);
                        if (newSheetName.Substring(newSheetName.Length - 1, 1) == "$")
                        {
                            newSheetName = newSheetName.Substring(0 , newSheetName.Length - 1);
                            _import.ComboBoxSheetName.Items.Add(newSheetName);
                        }
                    }
                }

                _import.ComboBoxSheetName.Text = _import.ComboBoxSheetName.Items.Contains(selectedSheetName) 
                                                    ? selectedSheetName 
                                                    : _import.ComboBoxSheetName.Items[0].ToString();
            }
        }

        public static string GetSheetName(string sheetName)
        {
            var startChar = sheetName.Substring(0, 1);
            var endChar = sheetName.Substring(sheetName.Length-1, 1);

            if (startChar == "'" && endChar =="'")
            {
                return sheetName.Substring(1, sheetName.Length - 2);
            }

            return sheetName;
        }

        public static void Unload()
        {
            _import.Hide();
            _import.Close();
        }

        public static void EnableGridBasedOnFileType(string filePath)
        {
            _import.GridExcel.Visibility = Visibility.Collapsed;
            _import.GridText.Visibility = Visibility.Collapsed;

            var fileType = System.IO.Path.GetExtension(filePath);
            if (fileType != null && fileType.Contains("xls"))
                _import.GridExcel.Visibility = Visibility.Visible;
            else if (fileType != null && (fileType.Contains("txt") || fileType.Contains("csv")))
                _import.GridText.Visibility = Visibility.Visible;
        }

        public static void GetSelectedColumnName(string columns)
        {
            _import.ListBoxSelectedColumn.Items.Clear();

            if (string.IsNullOrWhiteSpace(columns) || columns == "*")
                return;

            var openBracketCount = 0;
            var closedBracketCount = 0;
            var columnName = string.Empty;

            foreach (var text in columns.Split(','))
            {
                openBracketCount += text.ToCharArray().Count(x => x.ToString().Equals("("));
                closedBracketCount += text.ToCharArray().Count(x => x.ToString().Equals(")"));

                columnName = columnName.Equals(string.Empty)
                    ? text.Trim()
                    : $"{columnName} , {text.Trim()}";

                if (openBracketCount.Equals(closedBracketCount))
                {
                    _import.ListBoxSelectedColumn.Items.Add(columnName);
                    openBracketCount = 0;
                    closedBracketCount = 0;
                    columnName = string.Empty;
                }
            }
        }

        public static string GetFileNameFromOpenFileDialog()
        {
            var fileDialog = new OpenFileDialog
            {
                Multiselect = false,
                Filter = "All Files|*.*|Excel Files|*.xls*|Text Files|*.txt|Csv Files|*.csv",
                DefaultExt = "*.*"
            };
            Nullable<bool> dialogOk = fileDialog.ShowDialog();

            if (dialogOk == true)
            {
                return fileDialog.FileNames.FirstOrDefault();
            }
            return string.Empty;
        }

        public static void GetAvailableColumnName(string filePath, string sheetName, string range,
            string delimiter, bool importAsText, string hasHeader)
        {
            var fileType = Path.GetExtension(filePath);
            _import.ListViewAvailableColumn.ItemsSource = null;

            if (fileType == null)
                return;

            string query;
            DataTable dt = new DataTable();

            if (fileType.Contains("xls"))
            {
                var table = sheetName + "$" + range;
                query = $"SELECT TOP 1 * FROM [{table}]";
                dt = Connection.GetDataFromExcelFile(filePath, query, hasHeader.ToLower().Contains("y"));
            }
            else if (fileType.Contains("txt") || fileType.Contains("csv"))
            {
                var fileName = System.IO.Path.GetFileName(filePath);
                query = $"SELECT TOP 1 * FROM [{fileName}]";
                dt = Connection.GetDataFromTextFile(filePath, query, delimiter, importAsText, 0,hasHeader.ToLower().Contains("y"));
            }

            var columnDetails = new List<ColumnDetail>();

            foreach (DataColumn col in dt.Columns)
            {
                //_import.ListViewAvailableColumn.Items.Add($"{col.ColumnName} {col.DataType.ToString().Replace(col.DataType.Namespace+".",string.Empty)}" );
                var columnDetail = new ColumnDetail
                    {
                        ColumnName = col.ColumnName,
                        DataType = col.DataType.ToString().Replace(col.DataType.Namespace + ".", string.Empty)
                };
                columnDetails.Add(columnDetail);
            }
            _import.ListViewAvailableColumn.ItemsSource = columnDetails;
        }

        public static void PopulateAvailableColumnListView(bool filePathChanged = false)
        {
            if (!_enableEvent) return;

            _import.TextBlockError.Text = "";

            var filePath = _import.TextBoxFilePath.Text;
            if (filePathChanged)
            {
                EnableGridBasedOnFileType(filePath);

                var fileType = System.IO.Path.GetExtension(filePath);
                if (fileType.Contains("xls"))
                {
                    _enableEvent = false;
                    GetAllExcelSheetName(filePath);
                    _enableEvent = true;
                } 
            }

            var selectedHasHeader = (ComboBoxItem)_import.ComboBoxHasHeader.SelectedItem;
            var hasHeader = selectedHasHeader.Content.ToString();

            string sheetName = string.Empty;
            var fileExtension = System.IO.Path.GetExtension(filePath);
            if (fileExtension.Contains("xls"))
            {
                sheetName = _import.ComboBoxSheetName.SelectedItem.ToString();
            }

            GetAvailableColumnName(filePath,
                sheetName,
                _import.TextBoxRange.Text,
                _import.TextBoxDelimiter.Text,
                _import.CheckBoxImportAsText.IsChecked ?? false,
                hasHeader);

            UpdateConfiguration();
        }

        public static void UpdateConfiguration()
        {
            _import.ButtonUpdate.IsEnabled = true;
        }

        public static void UpdateConfigFromForm()
        {
            _config.FilePath = _import.TextBoxFilePath.Text;

            if (_config.FilePath.ToLower().Contains("xls"))
            {
                _config.SheetName = _import.ComboBoxSheetName.Text;
                _config.Range = _import.TextBoxRange.Text;
            }
            else
            {
                _config.SheetName = _import.TextBoxDelimiter.Text;
                _config.ImportAsText = _import.CheckBoxImportAsText.IsChecked ?? false;
            }

            _config.Header = _import.ComboBoxHasHeader.Text;
            _config.OutputSheet = _import.TextBoxDestinationSheet.Text;

            _config.Columns = string.Join(" , ", (_import.ListBoxSelectedColumn.Items.Cast<object>().Select(item => item.ToString())).ToList());
            _config.GroupBy = (_import.ListBoxGroupBy.Items.Cast<object>().Select(item => item.ToString())).ToList();
            _config.UniqueKey = _import.TextBoxUniqueKey.Text;

            if (_config.GroupBy.Count > 0 )
            {
                _config.Where = _import.TextBoxCondition.Text;
                _config.Conditions = string.Empty;
            }
            else
            {
                _config.Where = string.Empty;
                _config.Conditions = _import.TextBoxCondition.Text;
            }
        }

    }
}
