using System;
using System.Collections.Generic;
using System.Linq;
using XLRaterUI.Configs;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace XLRaterUI
{
    public static class EmailForm
    {
        private static Email _email;
        private static MailConfig _config;
        private static List<MailConfig> _configs;
        private static List<string> _sheets;

        public static string PopulateForms(string json, int rw, List<string> sheets)
        {
            try
            {
                _email = new Email();
                _sheets = sheets;

                _configs = JsonConvert.DeserializeObject<List<MailConfig>>(json);
                if (_configs == null || _configs.Count <= 0)
                {
                    if (_configs == null) _configs = new List<MailConfig>();
                    //_configs.Add(new MailConfig(1));
                }

                _config = _configs.FirstOrDefault(c => c.ErrorLogCellAddress.EndsWith($"${rw}"));

                if (_config == null)
                {
                    var max = _configs.Count == 0 ? 0 : _configs.Select(x => x.Id).Max();
                    if (rw > max)
                    {
                        _config = new MailConfig(max + 1);
                        _configs.Add(_config);
                    }
                    else
                        _config = _configs.First(c => c.Id.Equals(1));
                }


                RefreshUserForm(_config);

                _email.ShowDialog();

                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
            catch
            {
                return JsonConvert.SerializeObject(_configs, Formatting.Indented);
            }
        }

        public static void RefreshUserForm(MailConfig config)
        {
            try
            {
                ClearUserForm();
                _email.Title = $"[{config.Id}] - Email";
                _email.TextBoxTo.Text = _config.To;
                _email.TextBoxCc.Text = _config.Cc;
                _email.TextBoxBcc.Text = _config.Bcc;

                _email.TextBoxSubject.Text = _config.Subject;
                _email.TextBoxBody.Text = _config.Body;
                _email.TextBoxRange.Text = _config.RangeNames;
                _email.TextBoxAttachments.Text = _config.Attachments;

                _email.CheckBoxSendMail.IsChecked = _config.SendMail;
                _email.CheckBoxSendIndividually.IsChecked = _config.SendIndividualMail;

                _email.ButtonUpdate.IsEnabled = false;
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
                _email.ButtonUpdate.IsEnabled = false;

                _email.Title = "Email";
                _email.TextBoxTo.Text = string.Empty;
                _email.TextBoxCc.Text = string.Empty;
                _email.TextBoxBcc.Text = string.Empty;

                _email.TextBoxSubject.Text = string.Empty;
                _email.TextBoxBody.Text = string.Empty;
                _email.TextBoxRange.Text = string.Empty;
                _email.TextBoxAttachments.Text = string.Empty;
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
                _config = new MailConfig(configId);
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
            if (string.IsNullOrWhiteSpace(_config.To)
                || string.IsNullOrWhiteSpace(_config.Subject))
            {
                var requiredFields =
                    (string.IsNullOrWhiteSpace(_config.To) ? "\r - To" : "")
                    + (string.IsNullOrWhiteSpace(_config.Subject) ? " - Subject" : "");


                _email.TextBlockError.Text = $"Please fill the required fields {requiredFields}";
                return false;
            }

            _email.TextBlockError.Text = "";
            return true;
        }

        public static void UpdateConfiguration()
        {
            _email.ButtonUpdate.IsEnabled = true;
        }

        public static void UpdateConfigFromForm()
        {
            _config.To = _email.TextBoxTo.Text;
            _config.Cc = _email.TextBoxCc.Text;
            _config.Bcc = _email.TextBoxBcc.Text;
            _config.Subject = _email.TextBoxSubject.Text;
            _config.Body = _email.TextBoxBody.Text;
            _config.RangeNames = _email.TextBoxRange.Text;
            _config.Attachments = _email.TextBoxAttachments.Text;
            _config.SendMail = _email.CheckBoxSendMail.IsChecked ?? false;
            _config.SendIndividualMail = _email.CheckBoxSendIndividually.IsChecked ?? false;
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

        public static void GetRangeAddress()
        {
            var rangeAddress = RangeSelectorForm.PopulateForm(_sheets);

            if (rangeAddress.Trim().Equals(string.Empty))
                return;

            var text = _email.TextBoxRange.Text.Trim();

            _email.TextBoxRange.Text = string.IsNullOrEmpty(text)
                ? $"{rangeAddress.Trim()}"
                : $"{_email.TextBoxRange.Text};{rangeAddress.Trim()}";
        }
    }
}
