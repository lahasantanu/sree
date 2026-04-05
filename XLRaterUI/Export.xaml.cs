using System.Windows;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Export.xaml
    /// </summary>
    public partial class Export : Window
    {
        public Export()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            ComboBoxSheetName.DropDownClosed += ComboBoxSheetName_DropDownClosed;
            TextBoxSourceRange.TextChanged += TextBoxSourceRange_TextChanged;

            ComboBoxCreateNewFile.DropDownClosed += ComboBoxCreateNewFile_DropDownClosed;
            TextBoxDestinationFilePath.TextChanged += TextBoxDestinationFilePath_TextChanged;
            TextBoxDestinationSheetName.TextChanged += TextBoxDestinationSheetName_TextChanged;
            TextBoxDestinationRange.TextChanged += TextBoxDestinationRange_TextChanged;

            ButtonBrowse.Click += ButtonBrowse_Click;

            ButtonNext.Click += ButtonNext_Click;
            ButtonPrev.Click += ButtonPrev_Click;
            ButtonUpdate.Click += ButtonUpdate_Click;
        }

        private void ButtonBrowse_Click(object sender, RoutedEventArgs e)
        {
            var filePath = ImportForm.GetFileNameFromOpenFileDialog();
            TextBoxDestinationFilePath.Text = filePath.Equals(string.Empty)
                ? TextBoxDestinationFilePath.Text
                : filePath;
        }

        private void ComboBoxSheetName_DropDownClosed(object sender, System.EventArgs e)
        {
            ExportForm.UpdateConfiguration();
        }

        private void TextBoxSourceRange_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ExportForm.UpdateConfiguration();
        }

        private void ComboBoxCreateNewFile_DropDownClosed(object sender, System.EventArgs e)
        {
            ExportForm.UpdateConfiguration();
        }

        private void TextBoxDestinationFilePath_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ExportForm.UpdateConfiguration();
        }

        private void TextBoxDestinationSheetName_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ExportForm.UpdateConfiguration();
        }

        private void TextBoxDestinationRange_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ExportForm.UpdateConfiguration();
        }

        private void ButtonUpdate_Click(object sender, RoutedEventArgs e)
        {
            ExportForm.UpdateConfigFromForm();
            if (ExportForm.RequiredFieldsPresent())
            {
                ButtonUpdate.IsEnabled = false;
            }
        }

        private void ButtonNext_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            ExportForm.NextConfig();
        }

        private void ButtonPrev_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            ExportForm.PreviousConfig();
        }

        private void CheckIfConfigurationUpdated()
        {
            if (ButtonUpdate.IsEnabled)
            {
                var choice = MessageBox.Show("Update configuration?", "Configuration change not updated       ", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (choice == MessageBoxResult.Yes)
                {
                    ExportForm.UpdateConfigFromForm();
                    ButtonUpdate.IsEnabled = false;
                }
            }
        }
    }
}
