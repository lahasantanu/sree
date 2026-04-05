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
    public static class SftpForm
    {
        private static Sftp _sftp;
        private static SftpConfig _config;
        private static List<SftpConfig> _configs;

        public static string PopulateForm(string json, int rw)
        {
            try
            {
                _sftp = new Sftp();

                _configs = JsonConvert.DeserializeObject<List<SftpConfig>>(json);
                if (_configs == null || _configs.Count <= 0)
                {
                    if (_configs == null) _configs = new List<SftpConfig>();
                }

                _config = _configs.FirstOrDefault(c => c.ErrorLogCellAddress.EndsWith($"${rw}"));

                if (_config == null)
                {
                    var max = _configs.Count == 0 ? 0 : _configs.Select(x => x.Id).Max();
                    if (rw > max)
                    {
                        _config = new SftpConfig(max + 1);
                        _configs.Add(_config);
                    }
                    else
                        _config = _configs.First(c => c.Id.Equals(1));
                }

                RefreshUserForm(_config);

                _sftp.ShowDialog();

                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
            catch
            {
                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
        }

        public static void RefreshUserForm(SftpConfig config)
        {
            try
            {
                ClearUserForm();
                _sftp.Title = $"[{config.Id}] - SFTP";

                _sftp.TextBoxLocalFilePath.Text = config.LocalFilePath;
                _sftp.TextBoxServerFolderPath.Text = config.ServerFolderPath;
                _sftp.TextBoxHost.Text = config.Host;
                _sftp.TextBoxPort.Text = config.Port;
                _sftp.TextBoxUserName.Text = config.UserName;
                _sftp.TextBoxPublicKeyPath.Text = config.PublicKeyPath;

                _sftp.ButtonUpdate.IsEnabled = false;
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
                _sftp.ButtonUpdate.IsEnabled = false;

                _sftp.Title = "SFTP";
                _sftp.TextBoxLocalFilePath.Text = string.Empty;
                _sftp.TextBoxServerFolderPath.Text = string.Empty;
                _sftp.TextBoxHost.Text = string.Empty;
                _sftp.TextBoxPort.Text = string.Empty;
                _sftp.TextBoxUserName.Text = string.Empty;
                _sftp.TextBoxPublicKeyPath.Text = string.Empty;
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
                _config = new SftpConfig(configId);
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
            if (string.IsNullOrWhiteSpace(_config.LocalFilePath)
                || string.IsNullOrWhiteSpace(_config.ServerFolderPath)
                || string.IsNullOrWhiteSpace(_config.Host)
                || string.IsNullOrWhiteSpace(_config.Port)
                || string.IsNullOrWhiteSpace(_config.UserName)
                || string.IsNullOrWhiteSpace(_config.PublicKeyPath))
            {
                var requiredFields =
                    (string.IsNullOrWhiteSpace(_config.LocalFilePath) ? "\r - Local File Path" : "")
                    + (string.IsNullOrWhiteSpace(_config.ServerFolderPath) ? " - Server Folder Path" : "")
                    + (string.IsNullOrWhiteSpace(_config.Host) ? " - Host" : "")
                    + (string.IsNullOrWhiteSpace(_config.Port) ? " - Port" : "")
                    + (string.IsNullOrWhiteSpace(_config.UserName) ? " - UserName" : "")
                    + (string.IsNullOrWhiteSpace(_config.PublicKeyPath) ? " - Public Key Path" : "");


                _sftp.TextBlockError.Text = $"Please fill the required fields {requiredFields}";
                return false;
            }

            _sftp.TextBlockError.Text = "";
            return true;
        }

        public static void UpdateConfiguration()
        {
            _sftp.ButtonUpdate.IsEnabled = true;
        }

        public static void UpdateConfigFromForm()
        {
            _config.LocalFilePath = _sftp.TextBoxLocalFilePath.Text;
            _config.ServerFolderPath = _sftp.TextBoxServerFolderPath.Text;
            _config.Host = _sftp.TextBoxHost.Text;
            _config.Port = _sftp.TextBoxPort.Text;
            _config.UserName = _sftp.TextBoxUserName.Text;
            _config.PublicKeyPath = _sftp.TextBoxPublicKeyPath.Text;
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
