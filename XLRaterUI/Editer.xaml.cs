using System.Windows;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Editer.xaml
    /// </summary>
    public partial class Editer : Window
    {
        public Editer()
        {

            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            ButtonUpdate.Click += ButtonUpdate_Click;
        }

        private void ButtonUpdate_Click(object sender, RoutedEventArgs e)
        {
            EditerForm.Update();
        }
    }
}
