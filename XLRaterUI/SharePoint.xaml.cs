using System.Windows;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for SharePoint.xaml
    /// </summary>
    public partial class SharePoint : Window
    {
        public SharePoint()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            ButtonBrowse.Click += ButtonBrowse_Click;
            ButtonNext.Click += ButtonNext_Click;
            ButtonPrev.Click += ButtonPrev_Click;
            ButtonUpdate.Click += ButtonUpdate_Click;

            TextBoxFilePath.TextChanged += TextBoxFilePath_TextChanged;
            TextBoxSharePointUrl.TextChanged += TextBoxSharePointUrl_TextChanged;
            TextBoxLibraryPath.TextChanged += TextBoxLibraryPath_TextChanged;
        }

        private void TextBoxLibraryPath_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            SharePointForm.UpdateConfiguration();
        }

        private void TextBoxSharePointUrl_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            SharePointForm.UpdateConfiguration();
        }

        private void TextBoxFilePath_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            SharePointForm.UpdateConfiguration();
        }

        private void ButtonUpdate_Click(object sender, RoutedEventArgs e)
        {
            SharePointForm.UpdateConfigFromForm();
            if (SharePointForm.RequiredFieldsPresent())
            {
                ButtonUpdate.IsEnabled = false;
            }
        }

        private void ButtonPrev_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            SharePointForm.PreviousConfig();
        }

        private void ButtonNext_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            SharePointForm.NextConfig();
        }

        private void ButtonBrowse_Click(object sender, RoutedEventArgs e)
        {
            var filePath = SharePointForm.GetFileNameFromOpenFileDialog();
            TextBoxFilePath.Text = filePath.Equals(string.Empty)
                ? TextBoxFilePath.Text
                : filePath;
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
