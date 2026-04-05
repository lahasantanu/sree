using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Sftp.xaml
    /// </summary>
    public partial class Sftp : Window
    {
        public Sftp()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            TextBoxLocalFilePath.TextChanged += TextBoxLocalFilePath_TextChanged;
            TextBoxServerFolderPath.TextChanged += TextBoxServerFolderPath_TextChanged;
            TextBoxHost.TextChanged += TextBoxHost_TextChanged;
            TextBoxPort.TextChanged += TextBoxPort_TextChanged;
            TextBoxUserName.TextChanged += TextBoxUserName_TextChanged;
            TextBoxPublicKeyPath.TextChanged += TextBoxPublicKeyPath_TextChanged;

            ButtonBrowseLocalFilePath.Click += ButtonBrowseLocalFilePath_Click;
            ButtonBrowsePublicKeyPath.Click += ButtonBrowsePublicKeyPath_Click;
            ButtonUpdate.Click += ButtonUpdate_Click;
            ButtonPrev.Click += ButtonPrev_Click;
            ButtonNext.Click += ButtonNext_Click;
        }

        private void TextBoxLocalFilePath_TextChanged(object sender, TextChangedEventArgs e)
        {
            SftpForm.UpdateConfiguration();
        }

        private void TextBoxServerFolderPath_TextChanged(object sender, TextChangedEventArgs e)
        {
            SftpForm.UpdateConfiguration();
        }

        private void TextBoxHost_TextChanged(object sender, TextChangedEventArgs e)
        {
            SftpForm.UpdateConfiguration();
        }

        private void TextBoxPort_TextChanged(object sender, TextChangedEventArgs e)
        {
            SftpForm.UpdateConfiguration();
        }

        private void TextBoxUserName_TextChanged(object sender, TextChangedEventArgs e)
        {
            SftpForm.UpdateConfiguration();
        }

        private void TextBoxPublicKeyPath_TextChanged(object sender, TextChangedEventArgs e)
        {
            SftpForm.UpdateConfiguration();
        }

        private void ButtonBrowseLocalFilePath_Click(object sender, RoutedEventArgs e)
        {
            var filePath = SftpForm.GetFileNameFromOpenFileDialog();
            TextBoxLocalFilePath.Text = filePath.Equals(string.Empty)
                ? TextBoxLocalFilePath.Text
                : filePath;
        }

        private void ButtonBrowsePublicKeyPath_Click(object sender, RoutedEventArgs e)
        {
            var filePath = SftpForm.GetFileNameFromOpenFileDialog();
            TextBoxPublicKeyPath.Text = filePath.Equals(string.Empty)
                ? TextBoxPublicKeyPath.Text
                : filePath;
        }

        private void ButtonUpdate_Click(object sender, RoutedEventArgs e)
        {
            SftpForm.UpdateConfigFromForm();
            if (SftpForm.RequiredFieldsPresent())
            {
                ButtonUpdate.IsEnabled = false;
            }
        }

        private void ButtonPrev_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            SftpForm.PreviousConfig();
        }

        private void ButtonNext_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            SftpForm.NextConfig();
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
