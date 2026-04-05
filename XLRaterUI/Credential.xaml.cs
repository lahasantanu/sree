using System.Windows;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Credential.xaml
    /// </summary>
    public partial class Credential : Window
    {
        public Credential()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            ButtonOk.Click += ButtonOk_Click;
        }

        private void ButtonOk_Click(object sender, RoutedEventArgs e)
        {
            CredentialForm.UpdateCredential();
        }
    }
}
