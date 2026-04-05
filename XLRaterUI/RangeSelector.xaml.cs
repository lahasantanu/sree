using System.ComponentModel;
using System.Windows;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for RangeSelector.xaml
    /// </summary>
    public partial class RangeSelector : Window
    {
        public RangeSelector()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            ButtonOk.Click += ButtonOk_Click;
        }

        private void ButtonOk_Click(object sender, RoutedEventArgs e)
        {     
            RangeSelectorForm.Update();
        }

        private void RangeSelector_OnClosing(object sender, CancelEventArgs e)
        {
            RangeSelectorForm.Update(true);
        }
    }
}