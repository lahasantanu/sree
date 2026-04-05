using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using XLRaterUI.Configs;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace XLRaterUI
{
    public static class PowerpointForm
    {
        private static Powerpoint _powerpoint;
        private static PowerpointConfig _config;
        private static List<PowerpointConfig> _configs;

        public static string PopulateForms(string json, int rw, string fileName)
        {
            try
            {
                _powerpoint = new Powerpoint();

                _configs = JsonConvert.DeserializeObject<List<PowerpointConfig>>(json);
                if (_configs == null || _configs.Count <= 0)
                {
                    if (_configs == null) _configs = new List<PowerpointConfig>();
                    //_configs.Add(new PowerpointConfig(1));
                }

                _config = _configs.FirstOrDefault(c => c.ErrorLogCellAddress.EndsWith($"${rw}"));

                if (_config == null)
                {
                    var max = _configs.Count == 0 ? 0 : _configs.Select(x => x.Id).Max();
                    if (rw > max)
                    {
                        _config = new PowerpointConfig(max + 1);
                        _configs.Add(_config);
                    }
                    else
                        _config = _configs.First(c => c.Id.Equals(1));
                }

                RefreshUserForm(_config);
                _powerpoint.ShowDialog();

                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
            catch
            {
                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
        }


        public static void RefreshUserForm(PowerpointConfig config)
        {
            try
            {
                ClearUserForm();
                _powerpoint.Title = $"[{config.Id}] - Powerpoint";

                _powerpoint.TextBoxExcelFilePath.Text = _config.ExcelFullFileName;
                _powerpoint.TextBoxSheetName.Text = _config.SheetName;
                _powerpoint.CheckBoxIsChart.IsChecked = _config.IsChart;
                _powerpoint.TextBoxRange.Text = _config.IsChart ? _config.ChartName : _config.RangeName;

                _powerpoint.TextBoxPowerPointFilePath.Text = _config.PptFullFileName;
                _powerpoint.TextBoxSlideNumber.Text = _config.SlideNumber.ToString();
                _powerpoint.TextBoxLeft.Text = _config.Left.ToString(CultureInfo.InvariantCulture);
                _powerpoint.TextBoxTop.Text = _config.Top.ToString(CultureInfo.InvariantCulture);
                _powerpoint.TextBoxHeight.Text = _config.Height.ToString(CultureInfo.InvariantCulture);
                _powerpoint.TextBoxWidth.Text = _config.Width.ToString(CultureInfo.InvariantCulture);

                _powerpoint.ButtonUpdate.IsEnabled = false;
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
                _powerpoint.ButtonUpdate.IsEnabled = false;
                _powerpoint.TextBlockError.Text = "";

                _powerpoint.TextBoxExcelFilePath.Text = string.Empty;
                _powerpoint.TextBoxSheetName.Text = string.Empty;
                _powerpoint.TextBoxRange.Text = string.Empty;
                _powerpoint.CheckBoxIsChart.IsChecked = false;

                _powerpoint.TextBoxPowerPointFilePath.Text = string.Empty;
                _powerpoint.TextBoxSlideNumber.Text = string.Empty;
                _powerpoint.TextBoxLeft.Text = string.Empty;
                _powerpoint.TextBoxTop.Text = string.Empty;
                _powerpoint.TextBoxHeight.Text = string.Empty;
                _powerpoint.TextBoxWidth.Text = string.Empty;
            }
            catch
            {
                // ignored
            }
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
                _config = new PowerpointConfig(configId);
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
            var rangeChartFields = _config.IsChart ? string.IsNullOrWhiteSpace(_config.ChartName) ? " - Chart Name" : ""
                : string.IsNullOrWhiteSpace(_config.RangeName) ? " - Source Range" : "";

            if (string.IsNullOrWhiteSpace(_config.ExcelFullFileName) 
                || string.IsNullOrWhiteSpace(_config.SheetName) || rangeChartFields != ""
                || string.IsNullOrWhiteSpace(_config.PptFullFileName) || _config.SlideNumber <= 0)
            {
                var requiredFields =
                    (string.IsNullOrWhiteSpace(_config.ExcelFullFileName) ? "\r - Excel file path" : "")
                    + (string.IsNullOrWhiteSpace(_config.SheetName) ? " - Sheet Name" : "")
                    + rangeChartFields
                    + (string.IsNullOrWhiteSpace(_config.PptFullFileName) ? "\r - Powerpoint file path" : "")
                    + (_config.SlideNumber <= 0 ? "\r - Slide Number should be greater than zero" : "");

                _powerpoint.TextBlockError.Text = $"" +
                                                  $"Please" +
                                                  $" fill the required fields {requiredFields}";
                return false;
            }

            _powerpoint.TextBlockError.Text = "";
            return true;
        }

        public static void UpdateConfiguration()
        {
            _powerpoint.ButtonUpdate.IsEnabled = true;
        }

        public static void UpdateConfigFromForm()
        {
            _config.ExcelFullFileName = _powerpoint.TextBoxExcelFilePath.Text;
            _config.SheetName = _powerpoint.TextBoxSheetName.Text;
            _config.IsChart = _powerpoint.CheckBoxIsChart.IsChecked ?? false;

            if (_config.IsChart)
            {
                _config.ChartName = _powerpoint.TextBoxRange.Text;
            }
            else
            {
                _config.RangeName = _powerpoint.TextBoxRange.Text;
            }

            _config.PptFullFileName = _powerpoint.TextBoxPowerPointFilePath.Text;
            _config.SlideNumber = PowerpointConfig.CInt(_powerpoint.TextBoxSlideNumber.Text);

            _config.Left = PowerpointConfig.CFloat(_powerpoint.TextBoxLeft.Text);
            _config.Top = PowerpointConfig.CFloat(_powerpoint.TextBoxTop.Text);
            _config.Height = PowerpointConfig.CFloat(_powerpoint.TextBoxHeight.Text);
            _config.Width = PowerpointConfig.CFloat(_powerpoint.TextBoxWidth.Text);
        }

        public static string GetExcelFileNameFromOpenFileDialog()
        {
            var fileDialog = new OpenFileDialog
            {
                Multiselect = false,
                Filter = "Excel Files|*.xls*|Text Files|*.txt|Csv Files|*.csv|All Files|*.*",
                DefaultExt = "*.xls*"
            };
            Nullable<bool> dialogOk = fileDialog.ShowDialog();

            if (dialogOk == true)
            {
                return fileDialog.FileNames.FirstOrDefault();
            }
            return string.Empty;
        }

        public static string GetPowerpointFileNameFromOpenFileDialog()
        {
            var fileDialog = new OpenFileDialog
            {
                Multiselect = false,
                Filter = "Powerpoint Files|*.ppt*|All Files|*.*",
                DefaultExt = "*.ppt*"
            };
            Nullable<bool> dialogOk = fileDialog.ShowDialog();

            if (dialogOk == true)
            {
                return fileDialog.FileNames.FirstOrDefault();
            }
            return string.Empty;
        }
    }
}
