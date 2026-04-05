using System;
using System.Collections.Generic;
using System.Windows;

namespace XLRaterUI
{
    public static class RangeSelectorForm
    {
        private static RangeSelector _rangeSelector;
        private static string _updatedText;
        private static bool _requiredRangeAddress = true;

        public static string PopulateForm(List<string> sheetNames)
        {
            _rangeSelector = new RangeSelector();
            _updatedText = string.Empty;

            _rangeSelector.ComboBoxSheetName.ItemsSource = sheetNames;

            _rangeSelector.ShowDialog();

            return _updatedText;
        }

        public static void Update(bool formClosed = false)
        {
            if (_requiredRangeAddress)
            {
                if (_rangeSelector.ComboBoxSheetName.Text != string.Empty && _rangeSelector.TextBoxRangeAddress.Text != string.Empty)
                {
                    _updatedText = $"'{_rangeSelector.ComboBoxSheetName.Text}'!{_rangeSelector.TextBoxRangeAddress.Text}";
                }
            }
            else
            {
                if (_rangeSelector.ComboBoxSheetName.Text != string.Empty)
                {
                    _updatedText = $"'{_rangeSelector.ComboBoxSheetName.Text}'";
                }

                if (_rangeSelector.ComboBoxSheetName.Text != string.Empty && _rangeSelector.TextBoxRangeAddress.Text != string.Empty)
                {
                    _updatedText = $"'{_rangeSelector.ComboBoxSheetName.Text}'!{_rangeSelector.TextBoxRangeAddress.Text}";
                }
            }

            if (!formClosed)
            {
                Unload();
            }
        }

        public static void Unload()
        {
            _rangeSelector.Hide();
            _rangeSelector.Close();
        }

        public static string GetRangeName(List<string> sheetNames, string rangeName = "")
        {
            _rangeSelector = new RangeSelector();
            _updatedText = string.Empty;
            _requiredRangeAddress = false;

            _rangeSelector.ComboBoxSheetName.ItemsSource = sheetNames;

            if (rangeName != "")
            {
                var sheetName = GetWorksheetName(rangeName);

                foreach (var item in _rangeSelector.ComboBoxSheetName.Items)
                {
                    if (item.ToString().Equals(sheetName))
                    {
                        _rangeSelector.ComboBoxSheetName.SelectedItem = item;
                        break;
                    }
                }

                _rangeSelector.TextBoxRangeAddress.Text = GetRangeAddress(rangeName);
            }

            _rangeSelector.ShowDialog();

            return _updatedText;
        }

        public static string GetWorksheetName(string rangeName)
        {
            var text = rangeName.Contains("!") ? rangeName.Split('!')[0] : rangeName;
            return text.Substring(1, text.Length - 2);
        }

        private static string GetRangeAddress(string rangeName)
        {
            return rangeName.Contains("!") ? rangeName.Split('!')[1] : string.Empty;
        }
    }
}
