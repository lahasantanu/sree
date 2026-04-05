using System.Text;
using System.Windows;
using System.Windows.Input;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Email.xaml
    /// </summary>
    public partial class Email : Window
    {
        public Email()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            TextBoxTo.TextChanged += TextBoxTo_TextChanged;
            TextBoxCc.TextChanged += TextBoxCc_TextChanged;
            TextBoxBcc.TextChanged += TextBoxBcc_TextChanged;
            TextBoxSubject.TextChanged += TextBoxSubject_TextChanged;
            TextBoxBody.TextChanged += TextBoxBody_TextChanged;
            TextBoxRange.TextChanged += TextBoxRange_TextChanged;
            TextBoxAttachments.TextChanged += TextBoxAttachments_TextChanged;

            TextBoxBody.KeyDown += TextBoxBody_KeyDown;

            ButtonAddRange.Click += ButtonAddRange_Click;
            ButtonAddAttachment.Click += ButtonAddAttachment_Click;

            CheckBoxSendMail.Click += CheckBoxSendMail_Click;
            CheckBoxSendIndividually.Click += CheckBoxSendIndividually_Click;

            ButtonUpdate.Click += ButtonUpdate_Click;
            ButtonPrev.Click += ButtonPrev_Click;
            ButtonNext.Click += ButtonNext_Click;
        }

        private void ButtonAddRange_Click(object sender, RoutedEventArgs e)
        {
            EmailForm.GetRangeAddress();
        }

        private void ButtonAddAttachment_Click(object sender, RoutedEventArgs e)
        {
            var filePath = EmailForm.GetFileNameFromOpenFileDialog();
            TextBoxAttachments.Text = filePath.Equals(string.Empty)
                ? TextBoxAttachments.Text
                : TextBoxAttachments.Text.Equals(string.Empty)
                    ? filePath
                    : $"{TextBoxAttachments.Text};\r{filePath}";
        }

        private void TextBoxBody_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                var sb = new StringBuilder();
                sb.Append(TextBoxBody.Text);
                sb.AppendLine("");
                TextBoxBody.Text = sb.ToString();
                TextBoxBody.CaretIndex = TextBoxBody.Text.Length;
            }
        }

        private void TextBoxTo_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            EmailForm.UpdateConfiguration();
        }

        private void TextBoxCc_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            EmailForm.UpdateConfiguration();
        }

        private void TextBoxBcc_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            EmailForm.UpdateConfiguration();
        }

        private void TextBoxSubject_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            EmailForm.UpdateConfiguration();
        }

        private void TextBoxBody_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            EmailForm.UpdateConfiguration();
        }

        private void TextBoxRange_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            EmailForm.UpdateConfiguration();
        }

        private void TextBoxAttachments_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            EmailForm.UpdateConfiguration();
        }

        private void CheckBoxSendMail_Click(object sender, RoutedEventArgs e)
        {
            EmailForm.UpdateConfiguration();
        }

        private void CheckBoxSendIndividually_Click(object sender, RoutedEventArgs e)
        {
            EmailForm.UpdateConfiguration();
        }

        private void ButtonUpdate_Click(object sender, RoutedEventArgs e)
        {
            EmailForm.UpdateConfigFromForm();
            if (EmailForm.RequiredFieldsPresent())
            {
                ButtonUpdate.IsEnabled = false;
            }
        }

        private void ButtonNext_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            EmailForm.NextConfig();
        }

        private void ButtonPrev_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            EmailForm.PreviousConfig();
        }

        private void CheckIfConfigurationUpdated()
        {
            if (ButtonUpdate.IsEnabled)
            {
                var choice = MessageBox.Show("Update configuration?", "Configuration change not updated       ", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (choice == MessageBoxResult.Yes)
                {
                    EmailForm.UpdateConfigFromForm();
                    ButtonUpdate.IsEnabled = false;
                }
            }
        }
    }
}
