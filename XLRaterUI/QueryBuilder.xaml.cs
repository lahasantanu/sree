using System.Windows;
using System.Windows.Input;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for QueryBuilder.xaml
    /// </summary>
    public partial class QueryBuilder : Window
    {
        public QueryBuilder()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            HideT1();
            HideT2();
            HideT3();

            ListBoxWorksheets.MouseDoubleClick += ListBoxWorksheets_MouseDoubleClick;

            TextBlockT1.MouseDown += TextBlockT1_MouseDown;
            TextBlockT2.MouseDown += TextBlockT2_MouseDown;
            TextBlockT3.MouseDown += TextBlockT3_MouseDown;
                      
            ButtonRemoveT1.Click += ButtonRemoveT1_Click;
            ButtonRemoveT2.Click += ButtonRemoveT2_Click;
            ButtonRemoveT3.Click += ButtonRemoveT3_Click;

            TextBlockJoin1.MouseDown += TextBlockJoin1_MouseDown;
            TextBlockJoin2.MouseDown += TextBlockJoin2_MouseDown;

            ListBoxT1.SelectionChanged += ListBoxT1_SelectionChanged;
            ListBoxT2.SelectionChanged += ListBoxT2_SelectionChanged;
            ListBoxT3.SelectionChanged += ListBoxT3_SelectionChanged;

            ListBoxSelectedFields.KeyDown += ListBoxSelectedFields_KeyDown;

            ButtonDone.Click += ButtonDone_Click;

        }

        private void ButtonRemoveT3_Click(object sender, RoutedEventArgs e)
        {
            HideT3();
        }

        private void ButtonRemoveT2_Click(object sender, RoutedEventArgs e)
        {
            HideT2();
            HideT3();
        }

        private void ButtonRemoveT1_Click(object sender, RoutedEventArgs e)
        {
            HideT1();
            HideT2();
            HideT3();
        }

        private void ListBoxSelectedFields_KeyDown(object sender, KeyEventArgs e)
        {
            var selectedIndex = ListBoxSelectedFields.SelectedIndex;

            if (e.Key == Key.Delete)
            {
                DeleteSelectedItemInListBox(ListBoxSelectedFields);
            }

            if (e.Key == Key.NumPad8)
            {
                if (selectedIndex > 0)
                {
                    object selectedItem = ListBoxSelectedFields.SelectedItem;
                    ListBoxSelectedFields.Items.Remove(selectedItem);
                    ListBoxSelectedFields.Items.Insert(selectedIndex - 1, selectedItem);
                    ListBoxSelectedFields.SelectedItem = selectedItem;
                    ListBoxSelectedFields.ScrollIntoView(selectedItem);
                }
            }

            if (e.Key == Key.NumPad2)
            {
                if (selectedIndex < ListBoxSelectedFields.Items.Count - 1)
                {
                    object selectedItem = ListBoxSelectedFields.SelectedItem;
                    ListBoxSelectedFields.Items.Remove(selectedItem);
                    ListBoxSelectedFields.Items.Insert(selectedIndex + 1, selectedItem);
                    ListBoxSelectedFields.SelectedItem = selectedItem;
                    ListBoxSelectedFields.ScrollIntoView(selectedItem);
                }
            }

            QueryBuilderForm.UpdateTextBoxQuery();
        }

        private void DeleteSelectedItemInListBox(System.Windows.Controls.ListBox listBox)
        {
            var index = listBox.SelectedIndex;
            listBox.Items.Remove(listBox.SelectedItem);
            if (index > 0)
            {
                listBox.SelectedIndex = index - 1;
            }

            if (index == 0 && listBox.Items.Count > 0)
            {
                listBox.SelectedIndex = index;
            }

            listBox.UpdateLayout();
            listBox.Focus();
        }

        private void ButtonDone_Click(object sender, RoutedEventArgs e)
        {
            QueryBuilderForm.UpdateQuery();
        }

        private void ListBoxT3_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (ListBoxT3.SelectedIndex == -1)
                return;
            QueryBuilderForm.AddToListBoxSelectedFields("t3", ListBoxT3.SelectedItem.ToString());
            QueryBuilderForm.UpdateTextBoxQuery();
        }

        private void ListBoxT2_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (ListBoxT2.SelectedIndex == -1)
                return;
            QueryBuilderForm.AddToListBoxSelectedFields("t2", ListBoxT2.SelectedItem.ToString());
            QueryBuilderForm.UpdateTextBoxQuery();
        }

        private void ListBoxT1_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (ListBoxT1.SelectedIndex == -1)
                return;
            QueryBuilderForm.AddToListBoxSelectedFields("t1", ListBoxT1.SelectedItem.ToString());
            QueryBuilderForm.UpdateTextBoxQuery();
        }

        private void TextBlockJoin2_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var query = QueryBuilderForm.GetJoinQuery(2);
            if (query != "")
            {
                TextBlockJoin2.Text = query;
                QueryBuilderForm.UpdateTextBoxQuery();
            }
        }

        private void TextBlockJoin1_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var query = QueryBuilderForm.GetJoinQuery(1);
            if (query != "")
            {
                TextBlockJoin1.Text = query;
                QueryBuilderForm.UpdateTextBoxQuery();
            }
        }

        private void TextBlockT3_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var currentText = TextBlockT3.Text;
            TextBlockT3.Text = QueryBuilderForm.GetRangeAddress();
            var updatedText = TextBlockT3.Text;
            if (!currentText.Equals(updatedText))
            {
                QueryBuilderForm.UpdateListBoxT3();
            }
        }

        private void TextBlockT2_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var currentText = TextBlockT2.Text;
            TextBlockT2.Text = QueryBuilderForm.GetRangeAddress();
            var updatedText = TextBlockT2.Text;
            if (!currentText.Equals(updatedText))
            {
                QueryBuilderForm.UpdateListBoxT2();
            }
        }

        private void TextBlockT1_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var currentText = TextBlockT1.Text;
            TextBlockT1.Text = QueryBuilderForm.GetRangeAddress();
            var updatedText = TextBlockT1.Text;
            if (!currentText.Equals(updatedText))
            {
                QueryBuilderForm.UpdateListBoxT1();
            }            
        }

        private void HideT1()
        {
            TextBlockT1.Text = "";
            ListBoxT1.ItemsSource = null;

            GridTable1.Visibility = Visibility.Hidden;
            TextBlockT1.Visibility = Visibility.Hidden;
            ListBoxT1.Visibility = Visibility.Hidden;

            QueryBuilderForm.RemoveFieldsOfTable("t1");
            QueryBuilderForm.UpdateTextBoxQuery();
            QueryBuilderForm.ClearTableDetails(0);
        }

        private void HideT2()
        {
            TextBlockT2.Text = "";
            ListBoxT2.ItemsSource = null;

            GridTable2.Visibility = Visibility.Hidden;
            TextBlockT2.Visibility = Visibility.Hidden;
            ListBoxT2.Visibility = Visibility.Hidden;

            TextBlockJoin1.Text = "configure join";
            TextBlockJoin1.Visibility = Visibility.Hidden;

            QueryBuilderForm.RemoveFieldsOfTable("t2");
            QueryBuilderForm.UpdateTextBoxQuery();
            QueryBuilderForm.ClearTableDetails(1);
        }

        private void HideT3()
        {
            TextBlockT3.Text = "";
            ListBoxT3.ItemsSource = null;

            GridTable3.Visibility = Visibility.Hidden;
            TextBlockT3.Visibility = Visibility.Hidden;
            ListBoxT3.Visibility = Visibility.Hidden;

            TextBlockJoin2.Text = "configure join";
            TextBlockJoin2.Visibility = Visibility.Hidden;

            QueryBuilderForm.RemoveFieldsOfTable("t3");
            QueryBuilderForm.UpdateTextBoxQuery();
            QueryBuilderForm.ClearTableDetails(2);
        }

        private void ListBoxWorksheets_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            QueryBuilderForm.InsertTableInListBox(ListBoxWorksheets.SelectedItem.ToString());
        }
    }
}
