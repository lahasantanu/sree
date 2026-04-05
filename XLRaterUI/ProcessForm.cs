using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using XLRaterUI.Configs;
using Newtonsoft.Json;
using Excel = Microsoft.Office.Interop.Excel;

namespace XLRaterUI
{
    public static class ProcessForm
    {
        private static Process _process;
        private static ProcessConfig _config;
        private static List<ProcessConfig> _configs;
        private static string _activeFilePath;
        private static Excel.Application _excelApplication;

        public static string PopulateForm(Excel.Application app, string json, int rw, string filePath)
        {
            try
            {
                _excelApplication = app;
                _activeFilePath = filePath;
                _process = new Process();

                _configs = JsonConvert.DeserializeObject<List<ProcessConfig>>(json);

                if (_configs == null || _configs.Count <= 0)
                {
                    if (_configs == null) _configs = new List<ProcessConfig>();
                    _configs.Add(new ProcessConfig(1));
                }
                else
                {
                    var dataSheets = _configs.Select(x => x.DataSheetName).ToArray();
                    foreach (var dataSheet in dataSheets) _process.ComboBoxDataSheet.Items.Add(dataSheet);
                }

                try
                {
                    _config = _configs.FirstOrDefault(c => c.ErrorLogCellAddress.EndsWith($"${rw}")) ?? _configs.First();
                }
                catch
                {
                    _config = _configs.First();
                }

                RefreshUserForm(_config);
                _process.ShowDialog();

                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
            catch
            {
                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }

        }

        public static void RefreshUserForm()
        {
            string dataSheet = _process.ComboBoxDataSheet.Text;

            _config = _configs.First(c => c.DataSheetName.Equals(dataSheet));
            if (_config == null)
            {
                MessageBox.Show($"No configuration present for dataSheet {dataSheet}");
                return;
            }

            RefreshUserForm(_config);
        }

        private static void RefreshUserForm(ProcessConfig config)
        {
            try
            {
                ClearUserForm();

                _process.ComboBoxDataSheet.Text = config.DataSheetName;
                _process.TextBoxNewDataSheetName.Text = "";
                _process.TextBoxQuery.Text = config.Query;

                var refreshMethod = config.RefreshMethod.ToLower().Trim().Substring(0, 1);
                foreach (ComboBoxItem item in _process.ComboBoxRefreshMethod.Items)
                {
                    if (item.Content.ToString().ToLower().Contains(refreshMethod))
                    {
                        _process.ComboBoxRefreshMethod.Text = item.Content.ToString();
                        break;
                    }
                }

                var clearMethod = config.ClearMethod.ToLower().Trim().Substring(0, 1);
                foreach (ComboBoxItem item in _process.ComboBoxClearMethod.Items)
                {
                    if (item.Content.ToString().ToLower().Contains(clearMethod))
                        _process.ComboBoxClearMethod.Text = item.Content.ToString();
                }

                _process.TextBoxNumberOfRowsColumnsToBeRefreshed.Text = config.NumberOfRowsColumnsToBeRefreshed.ToString();
                _process.ButtonUpdate.IsEnabled = false;

                _process.TextBlockError.Text = string.Empty;
            }
            catch (Exception e)
            {
                _process.TextBlockError.Text = e.Message;
            }
        }

        public static void ClearUserForm()
        {
            try
            {
                _process.TextBoxNewDataSheetName.Text = "";
                _process.TextBoxQuery.Text = "";
                _process.TextBoxNumberOfRowsColumnsToBeRefreshed.Text = "";
                _process.TextBlockError.Text = "";

                _process.ComboBoxRefreshMethod.Text =
                    ((ComboBoxItem)_process.ComboBoxRefreshMethod.Items[0]).Content.ToString();
                _process.ComboBoxClearMethod.Text = ((ComboBoxItem)_process.ComboBoxClearMethod.Items[0]).Content.ToString();
            }
            catch
            {
                // ignored
            }
        }

        public static void AddNewConfiguration(string dataSheet)
        {
            var id = _configs.Select(c => c.Id).Max();

            var dataSheetName = _configs.Where(c => c.Id.Equals(1)).Select(d => d.DataSheetName).First();

            if (id == 1 && dataSheetName.Equals(string.Empty))
            {
                _config = _configs.First(c => c.Id.Equals(1));
                _config.DataSheetName = dataSheet;
            }
            else
            {
                id += 1;
                _config = new ProcessConfig(id) { DataSheetName = dataSheet };
                _configs.Add(_config);
            }

            _process.ComboBoxDataSheet.Items.Add(dataSheet);
            _process.ComboBoxDataSheet.Text = dataSheet;

            RefreshUserForm(_config);
            _process.ButtonUpdate.IsEnabled = false;
        }

        public static void UpdateConfiguration()
        {
            _process.ButtonUpdate.IsEnabled = true;
        }

        public static void UpdateConfigFromForm()
        {
            //_config.DataSheetName = _process.ComboBoxDataSheet.Text;
            _config.Query = _process.TextBoxQuery.Text;
            _config.RefreshMethod = _process.ComboBoxRefreshMethod.Text;

            int.TryParse(_process.TextBoxNumberOfRowsColumnsToBeRefreshed.Text, out var number);
            _config.NumberOfRowsColumnsToBeRefreshed = number;
            _config.ClearMethod = _process.ComboBoxClearMethod.Text;
        }

        public static string GetQueryFromQueryBuilder()
        {
            return QueryBuilderForm.PopulateForms(_excelApplication, _activeFilePath);
        }
    }
}

