using System;
using System.Windows;
using MessageBox = System.Windows.MessageBox;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for DatabaseImport.xaml
    /// </summary>
    public partial class DatabaseImport : Window
    {
        public DatabaseImport()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            GridHeader.Visibility = Visibility.Hidden;
            GridText.Visibility = Visibility.Hidden;

            ComboBoxDatabase.DropDownClosed += ComboBoxDatabase_DropDownClosed;
            TextBoxDestinationSheet.TextChanged += TextBoxDestinationSheet_TextChanged;
            ComboBoxHeader.DropDownClosed += ComboBoxHeader_DropDownClosed;
            TextBoxDelimiter.TextChanged += TextBoxDelimiter_TextChanged;
            CheckBoxImportAsText.Click += CheckBoxImportAsText_Click;
            TextBoxDataSource.TextChanged += TextBoxDataSource_TextChanged;
            TextBoxQuery.TextChanged += TextBoxQuery_TextChanged;

            ButtonBrowse.Click += ButtonBrowse_Click;
            ButtonAddCredential.Click += ButtonAddCredential_Click;
            ButtonQueryBuilder.Click += ButtonQueryBuilder_Click;
            
            ButtonNext.Click += ButtonNext_Click;
            ButtonPrev.Click += ButtonPrev_Click;
            ButtonUpdate.Click += ButtonUpdate_Click;
        }

        private void ButtonQueryBuilder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var query = DatabaseImportForm.GetQueryFromQueryBuilder();

                if (query.Equals(string.Empty))
                    return;

                TextBoxQuery.Text = query;
            }
            catch (Exception exception)
            {
                TextBlockError.Text = exception.Message;
            }
        }

        private void ButtonAddCredential_Click(object sender, RoutedEventArgs e)
        {
            DatabaseImportForm.AddCredential();
        }

        private void TextBoxQuery_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            DatabaseImportForm.UpdateConfiguration();
        }

        private void TextBoxDataSource_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            DatabaseImportForm.UpdateConfiguration();
        }

        private void CheckBoxImportAsText_Click(object sender, RoutedEventArgs e)
        {
            DatabaseImportForm.UpdateConfiguration();
        }

        private void TextBoxDelimiter_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            DatabaseImportForm.UpdateConfiguration();
        }

        private void ComboBoxHeader_DropDownClosed(object sender, EventArgs e)
        {
            DatabaseImportForm.UpdateConfiguration();
        }

        private void TextBoxDestinationSheet_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            DatabaseImportForm.UpdateConfiguration();
        }

        private void ButtonBrowse_Click(object sender, RoutedEventArgs e)
        {
            var filePath = ImportForm.GetFileNameFromOpenFileDialog();
            TextBoxDataSource.Text = filePath.Equals(string.Empty)
                ? TextBoxDataSource.Text
                : filePath;

            filePath = TextBoxDataSource.Text;

            try
            {
                var fileExtension = System.IO.Path.GetExtension(filePath);
                switch (fileExtension)
                {
                    case ".xls":
                    case ".xlsx":
                    case ".xlsm":
                    case ".xlsb":
                        ComboBoxDatabase.Text = "Excel";
                        break;
                    case ".txt":
                        ComboBoxDatabase.Text = "Text";
                        break;
                    case ".csv":
                        ComboBoxDatabase.Text = "CSV";
                        break;
                    case ".xml":
                        ComboBoxDatabase.Text = "XML";
                        break;
                    case ".accdb":
                    case ".accde":
                    case ".mdb":
                    case ".mde":
                        ComboBoxDatabase.Text = "Access";
                        break;
                    default:
                        break;
                }
                DatabaseImportForm.DatabaseSelectionChanged();
                DatabaseImportForm.UpdateConfiguration();
            }
            catch
            {
                // ignored
            }
        }

        private void ButtonUpdate_Click(object sender, RoutedEventArgs e)
        {
            DatabaseImportForm.UpdateConfigFromForm();
            if (DatabaseImportForm.RequiredFieldsPresent())
            {
                ButtonUpdate.IsEnabled = false;
            }
        }

        private void ButtonPrev_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            DatabaseImportForm.PreviousConfig();
        }

        private void ButtonNext_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            DatabaseImportForm.NextConfig();
        }

        private void CheckIfConfigurationUpdated()
        {
            if (ButtonUpdate.IsEnabled)
            {
                var choice = MessageBox.Show("Update configuration?", "Configuration change not updated       ", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (choice == MessageBoxResult.Yes)
                {
                    DatabaseImportForm.UpdateConfigFromForm();
                    ButtonUpdate.IsEnabled = false;
                }
            }
        }

        private void ComboBoxDatabase_DropDownClosed(object sender, EventArgs e)
        {
            DatabaseImportForm.DatabaseSelectionChanged();
            DatabaseImportForm.UpdateConfiguration();
        }

    }
}
