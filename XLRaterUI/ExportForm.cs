using System.Collections.Generic;
using System.Linq;
using XLRaterUI.Configs;
using Newtonsoft.Json;

namespace XLRaterUI
{
    public static class ExportForm
    {
        private static Export _export;
        private static ExcelConfig _config;
        private static List<ExcelConfig> _configs;

        public static string PopulateForms(string json, int rw, string fileName)
        {
            try
            {
                _export = new Export();
                GetSheetName(fileName);

                _configs = JsonConvert.DeserializeObject<List<ExcelConfig>>(json);
                if (_configs == null || _configs.Count <= 0)
                {
                    if (_configs == null) _configs = new List<ExcelConfig>();
                    //_configs.Add(new ExcelConfig(1));
                }

                _config = _configs.FirstOrDefault(c => c.ErrorLogCellAddress.EndsWith($"${rw}"));

                if (_config == null)
                {
                    var max = _configs.Count == 0 ? 0 : _configs.Select(x => x.Id).Max();
                    if (rw > max)
                    {
                        _config = new ExcelConfig(max + 1);
                        _configs.Add(_config);
                    }
                    else
                        _config = _configs.First(c => c.Id.Equals(1));
                }

                RefreshUserForm(_config);

                _export.ShowDialog();

                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
            catch
            {
                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
        }

        public static void RefreshUserForm(ExcelConfig config)
        {
            try
            {
                ClearUserForm();
                _export.Title = $"[{config.Id}] - Export";

                _export.ComboBoxSheetName.Text = _config.SourceSheetName;
                _export.TextBoxSourceRange.Text = _config.SourceRangeName;

                _export.ComboBoxCreateNewFile.Text = _config.CreateFile ? "Yes" : "No";

                _export.TextBoxDestinationFilePath.Text = _config.OutputFullFileName;
                _export.TextBoxDestinationSheetName.Text = _config.OutputSheetName;
                _export.TextBoxDestinationRange.Text = _config.OutputRangeName;

                _export.ButtonUpdate.IsEnabled = false;
            }
            catch
            {
                // ignored
            }
        }

        public static void ClearUserForm()
        {
            try
            {
                _export.ButtonUpdate.IsEnabled = false;
                _export.TextBlockError.Text = "";

                _export.ComboBoxSheetName.Text = "";
                _export.TextBoxSourceRange.Text = "";

                _export.TextBoxDestinationFilePath.Text = "";
                _export.TextBoxDestinationSheetName.Text = "";
                _export.TextBoxDestinationRange.Text = "";
            }
            catch
            {
                // ignored
            }
        }

        private static void GetSheetName(string fileName)
        {
            var sheetNames = Connection.GetExcelSheetNames(fileName);

            try
            {
                sheetNames = sheetNames.Where(c => !(c.Equals("'-+lock+-$'") || c.StartsWith("XL_")) || c.EndsWith("_XLDataSheet")).ToArray();
                sheetNames = sheetNames.Where(c => c.Contains("$")).ToArray();
                sheetNames = sheetNames.Select(c => c.Substring(0, c.Length - 1)).ToArray();
            }
            catch
            {
                // ignored
            }

            _export.ComboBoxSheetName.Items.Clear();
            _export.ComboBoxSheetName.ItemsSource = sheetNames;
        }

        public static void NextConfig()
        {
            if (!RequiredFieldsPresent())
                return;

            var configId = _config.Id + 1;
            _config = _configs.FirstOrDefault(c => c.Id.Equals(configId));

            if (_config != null)
            {
                RefreshUserForm(_config);
            }
            else
            {
                _config = new ExcelConfig(configId);
                _configs.Add(_config);
                RefreshUserForm(_config);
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
            if (string.IsNullOrWhiteSpace(_config.SourceSheetName) || string.IsNullOrWhiteSpace(_config.OutputFullFileName))
            {
                var requiredFields =
                    (string.IsNullOrWhiteSpace(_config.SourceSheetName) ? "\r - Source Sheet Name" : "")
                    + (string.IsNullOrWhiteSpace(_config.OutputFullFileName) ? "\r - Destination File Path" : "");

                _export.TextBlockError.Text = $"Please fill the required fields {requiredFields}";
                return false;
            }
            
            _export.TextBlockError.Text = "";
            return true;
        }

        public static void UpdateConfiguration()
        {
            _export.ButtonUpdate.IsEnabled = true;
        }

        public static void UpdateConfigFromForm()
        {
            _config.SourceSheetName = _export.ComboBoxSheetName.Text;
            _config.SourceRangeName = _export.TextBoxSourceRange.Text;

            _config.CreateFile = _export.ComboBoxCreateNewFile.Text.ToLower().StartsWith("y");
            _config.OutputFullFileName = _export.TextBoxDestinationFilePath.Text;
            _config.OutputSheetName = _export.TextBoxDestinationSheetName.Text;
            _config.OutputRangeName = _export.TextBoxDestinationRange.Text;
        }
    }
}
