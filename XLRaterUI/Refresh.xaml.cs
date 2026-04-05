using System.Windows;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Refresh.xaml
    /// </summary>
    public partial class Refresh : Window
    {
        public Refresh()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

        }
    }
}
