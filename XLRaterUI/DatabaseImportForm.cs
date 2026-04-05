using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using XLRaterUI.Configs;
using Newtonsoft.Json;
using MessageBox = System.Windows.MessageBox;
using Excel = Microsoft.Office.Interop.Excel;

namespace XLRaterUI
{
    public static class DatabaseImportForm
    {
        private static DatabaseImport _databaseImport;
        private static DatabaseImportConfig _config;
        private static List<DatabaseImportConfig> _configs;
        private static Excel.Application _excelApplication;

        public static string PopulateForms(Excel.Application app, string json, int rw)
        {
            try
            {
                _databaseImport = new DatabaseImport();
                _excelApplication = app;

                _configs = JsonConvert.DeserializeObject<List<DatabaseImportConfig>>(json);
                if (_configs == null || _configs.Count <= 0)
                {
                    if (_configs == null) _configs = new List<DatabaseImportConfig>();
                    //_configs.Add(new DatabaseImportConfig(1));
                }

                _config = _configs.FirstOrDefault(c => c.ErrorLogCellAddress.EndsWith($"${rw}"));

                if (_config == null)
                {
                    var max = _configs.Count == 0 ? 0 : _configs.Select(x => x.Id).Max();
                    if (rw > max)
                    {
                        _config = new DatabaseImportConfig(max + 1);
                        _configs.Add(_config);
                    }
                    else
                        _config = _configs.First(c => c.Id.Equals(1));
                }

                RefreshUserForm(_config);

                _databaseImport.ShowDialog();

                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
            catch
            {
                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
        }

        public static void ClearUserForm()
        {
            try
            {
                _databaseImport.ButtonUpdate.IsEnabled = false;

                _databaseImport.ComboBoxDatabase.Text = "";
                _databaseImport.TextBoxDestinationSheet.Text = "";
                _databaseImport.TextBoxDataSource.Text = "";
                _databaseImport.TextBoxQuery.Text = "";

            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }


        public static void RefreshUserForm(DatabaseImportConfig config)
        {
            try
            {
                ClearUserForm();

                _databaseImport.Title = $"[{config.Id}] - Import";

                _databaseImport.ComboBoxDatabase.Text = _config.DataBase;

                DatabaseSelectionChanged();

                var database = _config.DataBase.ToLower();

                if (database.Equals("excel") || database.Equals("text") || database.Equals("csv"))
                {
                    var header = _config.Header.Trim().ToLower().Substring(0, 1);
                    foreach (ComboBoxItem item in _databaseImport.ComboBoxHeader.Items)
                    {
                        if (item.Content.ToString().ToLower().StartsWith(header))
                        {
                            _databaseImport.ComboBoxHeader.Text = item.Content.ToString();
                            break;
                        }
                        _databaseImport.ComboBoxHeader.Text = "Yes";
                    }
                }

                if (database.Equals("text") || database.Equals("csv"))
                {
                    _databaseImport.TextBoxDelimiter.Text = _config.Delimiter;
                    _databaseImport.CheckBoxImportAsText.IsChecked = _config.ImportAsText; 
                }

                _databaseImport.TextBoxDestinationSheet.Text = _config.OutputSheet;
                _databaseImport.TextBoxDataSource.Text = _config.DataSource;
                _databaseImport.TextBoxQuery.Text = _config.Query;

                _databaseImport.TextBlockError.Text = string.Empty;
                _databaseImport.ButtonUpdate.IsEnabled = false;
            }
            catch (Exception e)
            {
                _databaseImport.TextBlockError.Text = e.Message;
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
                _config = new DatabaseImportConfig(configId);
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
            if (string.IsNullOrWhiteSpace(_config.DataBase) || string.IsNullOrWhiteSpace(_config.OutputSheet)
                || string.IsNullOrWhiteSpace(_config.DataSource) || string.IsNullOrWhiteSpace(_config.Query))
            {
                var requiredFields = (string.IsNullOrWhiteSpace(_config.DataBase) ? "\r - File Path " : "")
                                     + (string.IsNullOrWhiteSpace(_config.OutputSheet) ? "\r - Destination sheet" : "")
                                     + (string.IsNullOrWhiteSpace(_config.DataSource) ? "\r - Data source" : "")
                                     + (string.IsNullOrWhiteSpace(_config.Query) ? "\r - Query" : "");

                _databaseImport.TextBlockError.Text = $"Please fill the required fields {requiredFields}";
                return false;
            }

            _databaseImport.TextBlockError.Text = "";
            return true;
        }

        public static void UpdateConfiguration()
        {
            _databaseImport.ButtonUpdate.IsEnabled = true;
        }

        public static void DatabaseSelectionChanged()
        {
            _databaseImport.GridHeader.Visibility = Visibility.Hidden;
            _databaseImport.GridText.Visibility = Visibility.Hidden;
            _databaseImport.ButtonAddCredential.IsEnabled = false;
            _databaseImport.ButtonBrowse.IsEnabled = false;
            _databaseImport.ButtonQueryBuilder.IsEnabled = true;

            var database = _databaseImport.ComboBoxDatabase.Text.ToLower();

            switch (database)
            {
                case "excel":
                    _databaseImport.GridHeader.Visibility = Visibility.Visible;
                    _databaseImport.ButtonBrowse.IsEnabled = true;
                    break;
                case "text":
                case "csv":
                    _databaseImport.GridHeader.Visibility = Visibility.Visible;
                    _databaseImport.GridText.Visibility = Visibility.Visible;
                    _databaseImport.ButtonBrowse.IsEnabled = true;
                    break;
                case "xml":
                    _databaseImport.ButtonBrowse.IsEnabled = true;
                    break;
                case "access":
                    _databaseImport.ButtonBrowse.IsEnabled = true;
                    break;
                case "oracle":
                    _databaseImport.ButtonQueryBuilder.IsEnabled = false;
                    _databaseImport.ButtonAddCredential.IsEnabled = true;
                    break;
            }
        }

        public static void UpdateConfigFromForm()
        {
            _config.DataBase = _databaseImport.ComboBoxDatabase.Text;
            _config.OutputSheet = _databaseImport.TextBoxDestinationSheet.Text;

            if (_config.DataBase.ToLower().Equals("oracle") || _config.DataBase.ToLower().Equals("access") || _config.DataBase.ToLower().Equals("xml"))
            {
                _config.Header = null;
                _config.Delimiter = null;
                _config.ImportAsText = false;
            }
            else
            {
                _config.Header = _databaseImport.ComboBoxHeader.Text;
                _config.Delimiter = _databaseImport.TextBoxDelimiter.Text;
                _config.ImportAsText = _databaseImport.CheckBoxImportAsText.IsChecked ?? false;
            }

            _config.DataSource = _databaseImport.TextBoxDataSource.Text;
            _config.Query = _databaseImport.TextBoxQuery.Text;

        }

        public static void AddCredential()
        {
            var credentials = CredentialForm.AddCredential(_config.UserId, _config.Password);
            _config.UserId = credentials[0];
            _config.Password = credentials[1];
        }

        public static string GetQueryFromQueryBuilder()
        {
            return QueryBuilderForm.PopulateForms(_excelApplication, _databaseImport.TextBoxDataSource.Text, _databaseImport.ComboBoxDatabase.Text,
                _databaseImport.ComboBoxHeader.Text, _databaseImport.TextBoxDelimiter.Text);
        }
    }
}
