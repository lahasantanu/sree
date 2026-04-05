using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XLRaterUI.Configs;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace XLRaterUI
{
    public static class SharePointForm
    {
        private static SharePoint _sharePoint;
        private static SharePointConfig _config;
        private static List<SharePointConfig> _configs;

        public static string PopulateForm(string json, int rw)
        {
            try
            {
                _sharePoint = new SharePoint();

                _configs = JsonConvert.DeserializeObject<List<SharePointConfig>>(json);
                if (_configs == null || _configs.Count <= 0)
                {
                    if (_configs == null) _configs = new List<SharePointConfig>();
                }

                _config = _configs.FirstOrDefault(c => c.ErrorLogCellAddress.EndsWith($"${rw}"));

                if (_config == null)
                {
                    var max = _configs.Count == 0 ? 0 : _configs.Select(x => x.Id).Max();
                    if (rw > max)
                    {
                        _config = new SharePointConfig(max + 1);
                        _configs.Add(_config);
                    }
                    else
                        _config = _configs.First(c => c.Id.Equals(1));
                }

                RefreshUserForm(_config);

                _sharePoint.ShowDialog();

                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
            catch
            {
                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }

        }

        public static void RefreshUserForm(SharePointConfig config)
        {
            try
            {
                ClearUserForm();
                _sharePoint.Title = $"[{config.Id}] - Upload to SharePoint";
                _sharePoint.TextBoxFilePath.Text = config.FilePath;
                _sharePoint.TextBoxSharePointUrl.Text = config.URL;
                _sharePoint.TextBoxLibraryPath.Text = config.LibraryPath;

                _sharePoint.ButtonUpdate.IsEnabled = false;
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
                _sharePoint.ButtonUpdate.IsEnabled = false;

                _sharePoint.Title = "Upload to SharePoint";
                _sharePoint.TextBoxFilePath.Text = string.Empty;
                _sharePoint.TextBoxSharePointUrl.Text = string.Empty;
                _sharePoint.TextBoxLibraryPath.Text = string.Empty;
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
                _config = new SharePointConfig(configId);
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
            if (string.IsNullOrWhiteSpace(_config.FilePath)
                || string.IsNullOrWhiteSpace(_config.URL)
                || string.IsNullOrWhiteSpace(_config.LibraryPath))
            {
                var requiredFields =
                    (string.IsNullOrWhiteSpace(_config.FilePath) ? "\r - FilePath of the file to be uploaded" : "")
                    + (string.IsNullOrWhiteSpace(_config.URL) ? " - SharePoint URL" : "")
                    + (string.IsNullOrWhiteSpace(_config.LibraryPath) ? " - Library Path" : "");


                _sharePoint.TextBlockError.Text = $"Please fill the required fields {requiredFields}";
                return false;
            }

            _sharePoint.TextBlockError.Text = "";
            return true;
        }

        public static void UpdateConfiguration()
        {
            _sharePoint.ButtonUpdate.IsEnabled = true;
        }

        public static void UpdateConfigFromForm()
        {
            _config.FilePath = _sharePoint.TextBoxFilePath.Text;
            _config.URL = _sharePoint.TextBoxSharePointUrl.Text;
            _config.LibraryPath = _sharePoint.TextBoxLibraryPath.Text;
        }

        public static string GetFileNameFromOpenFileDialog()
        {
            var fileDialog = new OpenFileDialog
            {
                Multiselect = false,
                Filter = "All Files|*.*",
                DefaultExt = "*.*"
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
