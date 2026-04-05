using System;
using System.Windows.Controls;

namespace XLRaterUI
{
    public partial class DataProfilePanel : UserControl
    {
        // Sync range selection
        public Func<string> RequestRangeSelection { get; set; }

        // 🔑 FULLY QUALIFIED TASK (NO COLLISION)
        public Func<string, System.Threading.Tasks.Task> RunProfileRequested { get; set; }

        private string _selectedRange;

        public DataProfilePanel()
        {
            InitializeComponent();
        }

        private void SelectRange_Click(
            object sender,
            System.Windows.RoutedEventArgs e)
        {
            _selectedRange = RequestRangeSelection?.Invoke();

            if (!string.IsNullOrWhiteSpace(_selectedRange))
                RangeText.Text = $"Selected: {_selectedRange}";
        }

        private async void RunProfile_Click(
            object sender,
            System.Windows.RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_selectedRange))
            {
                StatusText.Text = "Please select a range first.";
                return;
            }

            try
            {
                StatusText.Text = "Running profile…";

                if (RunProfileRequested != null)
                    await RunProfileRequested(_selectedRange); // ✅ NOW AWAITS CORRECT TASK

                StatusText.Text = "Profile complete ✔";
            }
            catch (Exception ex)
            {
                StatusText.Text = "Profile failed ❌";
                System.Windows.MessageBox.Show(
                    ex.ToString(),
                    "XL++ Data Profiler");
            }
        }
    }
}
