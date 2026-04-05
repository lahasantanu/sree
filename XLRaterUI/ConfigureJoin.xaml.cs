using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for ConfigureJoin.xaml
    /// </summary>
    public partial class ConfigureJoin : Window
    {
        public ConfigureJoin()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            LabelTable1.MouseDoubleClick += LabelTable1_MouseDoubleClick;
            ButtonOk.Click += ButtonOk_Click;

            ComboBoxJoinType.DropDownClosed += ComboBoxJoinType_DropDownClosed;
            ListBox1.SelectionChanged += ListBox1_SelectionChanged;
            ListBox2.SelectionChanged += ListBox2_SelectionChanged;
        }

        private void ListBox2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ConfigureJoinForm.UpdateTextBoxJoinQuery();
        }

        private void ListBox1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ConfigureJoinForm.UpdateTextBoxJoinQuery();
        }

        private void ComboBoxJoinType_DropDownClosed(object sender, EventArgs e)
        {
            ConfigureJoinForm.UpdateTextBoxJoinQuery();
        }

        private void ButtonOk_Click(object sender, RoutedEventArgs e)
        {
            ConfigureJoinForm.UpdateJoinQuery();
        }

        private void LabelTable1_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ConfigureJoinForm.ChangeTable();
            ConfigureJoinForm.UpdateTextBoxJoinQuery();
        }


    }
}
