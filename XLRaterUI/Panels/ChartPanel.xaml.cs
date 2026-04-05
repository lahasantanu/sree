using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace XLRaterUI.Panels
{
    public partial class ChartPanel : UserControl
    {
        public ChartPanel()
        {
            InitializeComponent();
            Loaded += ChartPanel_Loaded;
        }

        private async void ChartPanel_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // ✅ REQUIRED FOR VSTO
                string userDataDir =
                    Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "XLPP",
                        "WebView2");

                Directory.CreateDirectory(userDataDir);

                var env = await CoreWebView2Environment.CreateAsync(
                    null,
                    userDataDir);

                await Browser.EnsureCoreWebView2Async(env);

                Browser.CoreWebView2.WebMessageReceived += OnMessage;

                // ✅ Load Chart.js HTML
                Browser.NavigateToString(Html);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "WebView2 Init Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OnMessage(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string msg = e.TryGetWebMessageAsString();
            // Drill-down messages will arrive here
        }

        public void RenderChart(string json)
        {
            Browser.CoreWebView2.PostWebMessageAsString(json);
        }

        private string Html =>
            File.ReadAllText(
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "chart.html"));
    }
}
