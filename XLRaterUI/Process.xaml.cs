using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Process.xaml
    /// </summary>
    public partial class Process : Window
    {
        public Process()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            ComboBoxDataSheet.DropDownClosed += ComboBoxDataSheet_DropDownClosed;

            ButtonInsertNewDataSheet.Click += ButtonInsertNewDataSheet_Click;
            TextBoxQuery.TextChanged += TextBoxQuery_TextChanged;
            ComboBoxRefreshMethod.DropDownClosed += ComboBoxRefreshMethod_DropDownClosed;
            ComboBoxClearMethod.DropDownClosed += ComboBoxClearMethod_DropDownClosed;
            TextBoxNumberOfRowsColumnsToBeRefreshed.TextChanged += TextBoxNumberOfRowsColumnsToBeRefreshed_TextChanged;

            ButtonQueryBuilder.Click += ButtonQueryBuilder_Click;
            ButtonUpdate.Click += ButtonUpdate_Click;

            this.Closed += Process_Closed;
        }

        private void Process_Closed(object sender, EventArgs e)
        {
            CheckIfConfigurationUpdated();
        }

        private void CheckIfConfigurationUpdated()
        {
            if (ButtonUpdate.IsEnabled)
            {
                var choice = MessageBox.Show("Update configuration?", "Configuration change not updated       ", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (choice == MessageBoxResult.Yes)
                {
                    ProcessForm.UpdateConfigFromForm();
                    ButtonUpdate.IsEnabled = false;
                }
            }
        }

        private void ButtonUpdate_Click(object sender, RoutedEventArgs e)
        {
            ProcessForm.UpdateConfigFromForm();
            ButtonUpdate.IsEnabled = false;
        }

        private void TextBoxNumberOfRowsColumnsToBeRefreshed_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateConfiguration();
        }

        private void ComboBoxClearMethod_DropDownClosed(object sender, EventArgs e)
        {
            UpdateConfiguration();
        }

        private void ComboBoxRefreshMethod_DropDownClosed(object sender, EventArgs e)
        {
            UpdateConfiguration();
        }

        private void TextBoxQuery_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateConfiguration();
        }

        private void ButtonInsertNewDataSheet_Click(object sender, RoutedEventArgs e)
        {
            var newDataSheet = TextBoxNewDataSheetName.Text;

            bool anyInvalidCharacter = new string[] { "*", "[", "]", "/", "\\" }.Any(s => newDataSheet.Contains(s));

            if (anyInvalidCharacter)
            {
                MessageBox.Show(@"Data Sheet name contains invalid character like * [ ] / \ ");
                TextBoxNewDataSheetName.Text = string.Empty;
                return;
            }

            if (ComboBoxDataSheet.Items.Contains(newDataSheet))
            {
                MessageBox.Show($"[{newDataSheet}] is present. Please enter new data sheet name");
                TextBoxNewDataSheetName.Text = string.Empty;
                return;
            }

            if (!newDataSheet.Trim().Equals(string.Empty))
            {
                ProcessForm.AddNewConfiguration(newDataSheet);
                //UpdateConfiguration();
            }
            else
            {
                MessageBox.Show("Please provide the new dataSheet name");
            }
        }

        private void ComboBoxDataSheet_DropDownClosed(object sender, EventArgs e)
        {
            CheckIfConfigurationUpdated();
            RefreshUserForm();
        }

        private void ButtonQueryBuilder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var query = ProcessForm.GetQueryFromQueryBuilder();

                if (query.Equals(string.Empty))
                    return;

                TextBoxQuery.Text = query;
            }
            catch (Exception exception)
            {
                TextBlockError.Text = exception.Message;
            } 
        }

        private void UpdateConfiguration()
        {
            ProcessForm.UpdateConfiguration();
        }

        private void RefreshUserForm()
        {
            ProcessForm.RefreshUserForm();
            //UpdateConfiguration();
        }
    }
}
