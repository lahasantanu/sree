using System.Windows;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Powerpoint.xaml
    /// </summary>
    public partial class Powerpoint : Window
    {
        public Powerpoint()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            TextBoxExcelFilePath.TextChanged += TextBoxExcelFilePath_TextChanged;
            TextBoxSheetName.TextChanged += TextBoxSheetName_TextChanged;
            CheckBoxIsChart.Click += CheckBoxIsChart_Click;
            TextBoxRange.TextChanged += TextBoxRange_TextChanged;

            TextBoxPowerPointFilePath.TextChanged += TextBoxPowerPointFilePath_TextChanged;
            TextBoxSlideNumber.TextChanged += TextBoxSlideNumber_TextChanged;

            TextBoxLeft.TextChanged += TextBoxLeft_TextChanged;
            TextBoxTop.TextChanged += TextBoxTop_TextChanged;
            TextBoxHeight.TextChanged += TextBoxHeight_TextChanged;
            TextBoxWidth.TextChanged += TextBoxWidth_TextChanged;

            ButtonBrowseExcelFile.Click += ButtonBrowseExcelFile_Click;
            ButtonBrowsePowerPointFile.Click += ButtonBrowsePowerPointFile_Click;

            ButtonUpdate.Click += ButtonUpdate_Click;
            ButtonPrev.Click += ButtonPrev_Click;
            ButtonNext.Click += ButtonNext_Click;
        }

        private void ButtonBrowseExcelFile_Click(object sender, RoutedEventArgs e)
        {
            var filePath = PowerpointForm.GetExcelFileNameFromOpenFileDialog();
             TextBoxExcelFilePath.Text = filePath.Equals(string.Empty)
                ? TextBoxExcelFilePath.Text
                : filePath;
        }

        private void ButtonBrowsePowerPointFile_Click(object sender, RoutedEventArgs e)
        {
            var filePath = PowerpointForm.GetPowerpointFileNameFromOpenFileDialog();
            TextBoxPowerPointFilePath.Text = filePath.Equals(string.Empty)
                ? TextBoxPowerPointFilePath.Text
                : filePath;
        }

        private void CheckBoxIsChart_Click(object sender, RoutedEventArgs e)
        {
            if (CheckBoxIsChart.IsChecked != null && (bool) CheckBoxIsChart.IsChecked)
                LabelRangeChartName.Content = "Chart Name";
            else
                LabelRangeChartName.Content = "Range";

            PowerpointForm.UpdateConfiguration();
        }

        private void TextBoxExcelFilePath_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            PowerpointForm.UpdateConfiguration();
        }

        private void TextBoxSheetName_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            PowerpointForm.UpdateConfiguration();
        }

        private void TextBoxRange_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            PowerpointForm.UpdateConfiguration();
        }

        private void TextBoxPowerPointFilePath_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            PowerpointForm.UpdateConfiguration();
        }

        private void TextBoxSlideNumber_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            PowerpointForm.UpdateConfiguration();
        }

        private void TextBoxLeft_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            PowerpointForm.UpdateConfiguration();
        }

        private void TextBoxTop_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            PowerpointForm.UpdateConfiguration();
        }

        private void TextBoxHeight_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            PowerpointForm.UpdateConfiguration();
        }

        private void TextBoxWidth_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            PowerpointForm.UpdateConfiguration();
        }

        private void ButtonUpdate_Click(object sender, RoutedEventArgs e)
        {
            PowerpointForm.UpdateConfigFromForm();
            if (PowerpointForm.RequiredFieldsPresent())
            {
                ButtonUpdate.IsEnabled = false;
            }
        }

        private void ButtonNext_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            PowerpointForm.NextConfig();
        }

        private void ButtonPrev_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            PowerpointForm.PreviousConfig();
        }

        private void CheckIfConfigurationUpdated()
        {
            if (ButtonUpdate.IsEnabled)
            {
                var choice = MessageBox.Show("Update configuration?", "Configuration change not updated       ", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (choice == MessageBoxResult.Yes)
                {
                    PowerpointForm.UpdateConfigFromForm();
                    ButtonUpdate.IsEnabled = false;
                }
            }
        }
    }
}
