using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Slicer.xaml
    /// </summary>
    public partial class Slicer : Window
    {
        public Slicer()
        {
            // Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);
            //ResourceLoader.LoadColorResources(this, "Resources/Colors.xaml", "pack://application:,,,/XLRaterUI;component/Resources/Colors.xaml");

            InitializeComponent();

            Loaded += Slicer_Loaded;
        }

        private async void Slicer_Loaded(object sender, RoutedEventArgs e)
        {
            // Fix: Ensure Task.Run is correctly resolved by including the System.Threading.Tasks namespace
            await Task.Run(() => LoadData());
        }

        private void LoadData()
        {
            Dispatcher.Invoke(() =>
            {
                ListBoxColumnName.KeyDown += ListBoxColumnName_KeyDown;
                ListBoxColumnName.MouseDoubleClick += ListBoxColumnName_MouseDoubleClick;
                ButtonRemoveSelectedColumn1.Click += ButtonRemoveSelectedColumn1_Click;
                ButtonRemoveSelectedColumn2.Click += ButtonRemoveSelectedColumn2_Click;
                ButtonRemoveSelectedColumn3.Click += ButtonRemoveSelectedColumn3_Click;

                ButtonSearchColumn1.Click += ButtonSearchColumn1_Click;
                ButtonSearchColumn2.Click += ButtonSearchColumn2_Click;
                ButtonSearchColumn3.Click += ButtonSearchColumn3_Click;

                TextBoxSearch1.TextChanged += TextBoxSearch1_TextChanged;
                TextBoxSearch2.TextChanged += TextBoxSearch2_TextChanged;
                TextBoxSearch3.TextChanged += TextBoxSearch3_TextChanged;

                ButtonSelectAll1.Click += ButtonSelectAll1_Click;
                ButtonSelectAll2.Click += ButtonSelectAll2_Click;
                ButtonSelectAll3.Click += ButtonSelectAll3_Click;

                ButtonExecute.Click += ButtonExecute_Click;
            });
        }

        private void ButtonSearchColumn1_Click(object sender, RoutedEventArgs e)
        {
            ResetFilterUI();
            ToggleSearchBox(
                TextBoxSearch1,
                ListBoxSelectedColumn1
            );
            
        }

        private void ButtonSearchColumn2_Click(object sender, RoutedEventArgs e)
        {
            ResetFilterUI();
            ToggleSearchBox(
                TextBoxSearch2,
                ListBoxSelectedColumn2
            );
        }

        private void ButtonSearchColumn3_Click(object sender, RoutedEventArgs e)
        {
            ResetFilterUI();
            ToggleSearchBox(
                TextBoxSearch3,
                ListBoxSelectedColumn3
            );
        }

        /// <summary>
        /// Toggles the visibility of a search TextBox and manages the associated ListBox's position and visibility.
        /// </summary>
        /// <param name="searchBox">The TextBox used for searching.</param>
        /// <param name="listBox">The ListBox associated with the search box.</param>
        private static void ToggleSearchBox(TextBox searchBox, ListBox listBox)
        {
            if (searchBox.Visibility == Visibility.Visible)
            {
                // Hide the search textbox
                searchBox.Text = "";
                searchBox.Visibility = Visibility.Collapsed;

                // Move the ListBox to the same grid row/column as the TextBox
                Grid.SetRow(listBox, 1);
                //Grid.SetRow(listBox, Grid.GetRow(searchBox));
                //Grid.SetColumn(listBox, Grid.GetColumn(searchBox));

                // Optionally, show the ListBox if it was hidden
                listBox.Visibility = Visibility.Visible;
            }
            else
            {
                // Show the search textbox
                searchBox.Visibility = Visibility.Visible;
                searchBox.Text = "";
                searchBox.Focus();

                // Restore ListBox to its original position if needed
                // (Assume original row/column are 1/0, adjust as per your layout)
                Grid.SetRow(listBox, 2);
                //Grid.SetRow(listBox, Grid.GetRow(listBox) + 1);
            }
        }

        private void ResetFilterUI()
        {
            //Grid.SetRow(ListBoxSelectedColumn1, 1);
            //Grid.SetRow(ListBoxSelectedColumn2, 1);
            //Grid.SetRow(ListBoxSelectedColumn3, 1);

            //TextBoxSearch1.Visibility = Visibility.Collapsed;
            //TextBoxSearch2.Visibility = Visibility.Collapsed;
            //TextBoxSearch3.Visibility = Visibility.Collapsed;
        }

        private void TextBoxSearch1_TextChanged(object sender, TextChangedEventArgs e)
        {
            SlicerForm.FilterList1();
        }

        private void TextBoxSearch2_TextChanged(object sender, TextChangedEventArgs e)
        {
            SlicerForm.FilterList2();
        }

        private void TextBoxSearch3_TextChanged(object sender, TextChangedEventArgs e)
        {
            SlicerForm.FilterList3();
        }

        private void ButtonExecute_Click(object sender, RoutedEventArgs e)
        {
            SlicerForm.ReloadForm();
        }

        private void ButtonRemoveSelectedColumn3_Click(object sender, RoutedEventArgs e)
        {
            SlicerForm.RemoveSlicer(LabelSelectedColumn3.Content);
            ResetFilterUI();
        }

        private void ButtonRemoveSelectedColumn2_Click(object sender, RoutedEventArgs e)
        {
            SlicerForm.RemoveSlicer(LabelSelectedColumn2.Content);
            ResetFilterUI();
        }

        private void ButtonRemoveSelectedColumn1_Click(object sender, RoutedEventArgs e)
        {
            SlicerForm.RemoveSlicer(LabelSelectedColumn1.Content);
            ResetFilterUI();
        }

        private void ListBoxColumnName_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ResetFilterUI();
            SlicerForm.AddSlicer();
        }

        private void ListBoxColumnName_KeyDown(object sender, KeyEventArgs e)
        {
            ResetFilterUI();
            SlicerForm.AddSlicer();
        }

        private void ButtonSelectAll_Click(ListView listView)
        {
            var items = listView.ItemsSource as IEnumerable<Configs.ListBoxCheckBoxDetail>;
            if (items == null) return;

            bool allSelected = items.All(item => item.IsSelected);

            foreach (var item in items)
            {
                item.IsSelected = !allSelected;
            }

            listView.Items.Refresh();
        }

        private void ButtonSelectAll1_Click(object sender, RoutedEventArgs e)
        {
            ButtonSelectAll_Click(ListBoxSelectedColumn1);
        }

        private void ButtonSelectAll2_Click(object sender, RoutedEventArgs e)
        {
            ButtonSelectAll_Click(ListBoxSelectedColumn2);
        }

        private void ButtonSelectAll3_Click(object sender, RoutedEventArgs e)
        {
            ButtonSelectAll_Click(ListBoxSelectedColumn3);
        }

    }
}
