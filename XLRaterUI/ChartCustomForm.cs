using XLRaterUI.Configs;
using Newtonsoft.Json;
using Excel = Microsoft.Office.Interop.Excel;
using System.Collections.Generic;
using System.Windows;
using System;
using Microsoft.Office.Interop.Excel;
using Microsoft.Office.Tools.Excel;
using System.IO;
using System.Linq;

namespace XLRaterUI
{
    public static class ChartCustomForm
    {
        private static ChartCustom _chartCustom;
        private static List<ChartCustomConfig> _configs;
        private static ChartCustomConfig _selectedChartConfig;

        public static string PopulateForm(string json, string destinationAddress)
        {
            try
            {
                _selectedChartConfig = null;
                _chartCustom = new ChartCustom();
                _configs = JsonConvert.DeserializeObject<List<ChartCustomConfig>>(json);

                foreach (ChartCustomConfig config in _configs)
                {
                    _chartCustom.ListBoxSheetName.Items.Add(config.SheetName);
                }
                _chartCustom.TextBoxDestinationAddress.Text = destinationAddress;

                _chartCustom.ShowDialog();
                return JsonConvert.SerializeObject(_selectedChartConfig, Formatting.Indented);
                
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                return string.Empty;
            }
        }

        public static void GetChartFromTemplate(string sheetName)
        {
            _selectedChartConfig = _configs.FirstOrDefault(c => c.SheetName == sheetName);
        }

        public static void Unload()
        {
            _chartCustom.Hide();
            _chartCustom.Close();
        }

        internal static void InsertChart()
        {
            if (_chartCustom.ListBoxSheetName.SelectedIndex != -1)
            {
                GetChartFromTemplate(_chartCustom.ListBoxSheetName.SelectedValue.ToString());
                Unload();
            }
        }
    }
}
