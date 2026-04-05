using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using Microsoft.Office.Interop.Excel;
using System.IO;
using Window = System.Windows.Window;
using System.ComponentModel;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for ChartCustom.xaml
    /// </summary>
    public partial class ChartCustom : Window
    {
        public ChartCustom()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            TextBoxDestinationAddress.IsEnabled = false;
            ListBoxSheetName.SelectionChanged += ListBoxSheetName_SelectionChanged;
            ButtonInsertChart.Click += ButtonInsertChart_Click;
        }

        private void ButtonInsertChart_Click(object sender, RoutedEventArgs e)
        {
            ChartCustomForm.InsertChart();
        }

        private void ChartCustom_OnClosing(object sender, CancelEventArgs e)
        {
            ChartCustomForm.InsertChart();
        }

        private void ListBoxSheetName_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            var sheetName = ListBoxSheetName.SelectedValue;
            var chartPath = Path.Combine(Path.GetTempPath(), sheetName + ".bmp");
            ImageChart.Source = LoadImageFromFile(new Uri(chartPath));
        }

        public static ImageSource LoadImageFromFile(Uri path)
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = path;
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            bitmap.EndInit();
            bitmap.Freeze(); //This is the magic line that releases/unlocks the file.
            return bitmap;
        }
    }
}
