using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Dashboard.xaml
    /// </summary>
    public partial class Dashboard : Window
    {
        public Dashboard()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            TextBoxDestinationAddress.IsEnabled = false;
            BtnOpenQueryBuilder.Click += BtnOpenQueryBuilder_Click;

            ListBoxSelectedColumn.AllowDrop = true;
            ListBoxGroupBy.AllowDrop = true;
            ListBoxOrderBy.AllowDrop = true;
            TextBoxWhere.AllowDrop = true;

            ListBoxFields.MouseMove += ListBoxFields_MouseMove;

            ListBoxSelectedColumn.Drop += ListBoxSelectedColumn_Drop;
            ListBoxGroupBy.Drop += ListBoxGroupBy_Drop;
            ListBoxOrderBy.Drop += ListBoxOrderBy_Drop;
            ListBoxOrderBy.MouseDoubleClick += ListBoxOrderBy_MouseDoubleClick;

            ListBoxSelectedColumn.KeyDown += ListBoxSelectedColumn_KeyDown;
            ListBoxGroupBy.KeyDown += ListBoxGroupBy_KeyDown;
            ListBoxOrderBy.KeyDown += ListBoxOrderBy_KeyDown;

            TextBoxWhere.PreviewDragOver += TextBoxWhere_PreviewDragOver;
            TextBoxWhere.Drop += TextBoxWhere_Drop;
            TextBoxWhere.TextChanged += TextBoxWhere_TextChanged;

            CheckBoxTranspose.Click += CheckBoxTranspose_Click;

            TextBoxRefRange.TextChanged += TextBoxRefRange_TextChanged;
            TextBoxRefRange.MouseDoubleClick += TextBoxRefRange_MouseDoubleClick;

            ButtonUpdate.Click += ButtonUpdate_Click;
            ButtonPrev.Click += ButtonPrev_Click;
            ButtonNext.Click += ButtonNext_Click;

            ButtonDeleteTable.Click += ButtonDeleteTable_Click;

            TextBoxFirst.TextChanged += TextBoxFirst_TextChanged;
        }

        private void BtnOpenQueryBuilder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var query = DashboardForm.GetQueryFromQueryBuilder();

                if (query.Equals(string.Empty))
                    return;

                TextBoxRefRange.Text = query;
            }
            catch
            {
                //TextBlockError.Text = exception.Message;
            }

            DashboardForm.UpdateDataRange();
            ButtonUpdate.IsEnabled = true;
        }

        private void CheckBoxTranspose_Click(object sender, RoutedEventArgs e)
        {
            ButtonUpdate.IsEnabled = true;
        }

        private void TextBoxWhere_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ButtonUpdate.IsEnabled = true;
        }

        private void TextBoxFirst_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ButtonUpdate.IsEnabled = true;
        }

        private void ButtonDeleteTable_Click(object sender, RoutedEventArgs e)
        {
            DashboardForm.DeleteConfig();
        }

        private void ButtonNext_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            DashboardForm.NextConfig();
        }

        private void ButtonPrev_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            DashboardForm.PreviousConfig();
        }

        private void ButtonUpdate_Click(object sender, RoutedEventArgs e)
        {
            DashboardForm.UpdateConfig();
        }

        private void TextBoxRefRange_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DashboardForm.GetRangeAddress();
        }

        private void TextBoxRefRange_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            DashboardForm.UpdateDataRange();
            ButtonUpdate.IsEnabled = true;
        }

        private void ListBoxOrderBy_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ListBoxOrderBy.Items.Count <= 0)
                return;

            int selectedIndex = ListBoxOrderBy.SelectedIndex;
            var text = ListBoxOrderBy.SelectedValue.ToString();

            text = text.Contains("<asc>")
                    ? text.Replace("<asc>", "<desc>")
                    : text.Contains("<desc>")
                        ? text.Replace("<desc>", "<asc>")
                        : text;

            ListBoxOrderBy.Items.RemoveAt(selectedIndex);
            ListBoxOrderBy.Items.Insert(selectedIndex, text);
        }

        private void ListBoxOrderBy_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete)
            {
                DeleteSelectedItemInListBox(ListBoxOrderBy);
                ButtonUpdate.IsEnabled = true;
            }

            int selectedIndex = ListBoxOrderBy.SelectedIndex;

            if (e.Key == Key.NumPad8)
            {
                if (selectedIndex > 0)
                {
                    object selectedItem = ListBoxOrderBy.SelectedItem;
                    ListBoxOrderBy.Items.Remove(selectedItem);
                    ListBoxOrderBy.Items.Insert(selectedIndex - 1, selectedItem);
                    ListBoxOrderBy.SelectedItem = selectedItem;
                    ListBoxOrderBy.ScrollIntoView(selectedItem);
                }
            }

            if (e.Key == Key.NumPad2)
            {
                if (selectedIndex < ListBoxOrderBy.Items.Count - 1)
                {
                    object selectedItem = ListBoxOrderBy.SelectedItem;
                    ListBoxOrderBy.Items.Remove(selectedItem);
                    ListBoxOrderBy.Items.Insert(selectedIndex + 1, selectedItem);
                    ListBoxOrderBy.SelectedItem = selectedItem;
                    ListBoxOrderBy.ScrollIntoView(selectedItem);
                }
            }
        }

        private static string ChangeAggregateFunction(string text, int direction = 1)
        {
            var aggregateFunctions = new string[] { "FIRST", "LAST", "SUM", "COUNT", "MIN", "MAX", "AVG", "" };
            var currentFunction = GetFunctionName(text);

            var fieldName = GetSubStringBetweenString(text, "[", "]");

            var renamedFieldName = fieldName;
            if (text.ToUpper().Contains(" AS "))
            {
                renamedFieldName = text.Substring(text.ToUpper().IndexOf(" AS ", StringComparison.Ordinal) + 4);
                renamedFieldName = string.IsNullOrWhiteSpace(renamedFieldName)
                    ? fieldName
                    : GetSubStringBetweenString(renamedFieldName, "[", "]");
            }

            if (aggregateFunctions.Contains(currentFunction))
            {
                var indexOf = Array.IndexOf(aggregateFunctions, currentFunction);
                var nextIndex = (indexOf + 1 * direction) % aggregateFunctions.Count();
                if (nextIndex < 0) nextIndex = aggregateFunctions.Count() - 1;
                var nextFunction = aggregateFunctions.ElementAt(nextIndex);

                return nextFunction == "" ? $"[{fieldName}] AS [{renamedFieldName}]" : $"{nextFunction}([{fieldName}]) AS [{renamedFieldName}]";
            }
            return text;
        }


        private static string GetFunctionName(string text)
        {
            try
            {
                return text.Substring(0, text.IndexOf('('));
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string GetSubStringBetweenString(string text, string startCharacter, string endCharacter)
        {
            try
            {
                return text.Equals(string.Empty)
                    ? string.Empty
                    : text.Substring((text.IndexOf(startCharacter, StringComparison.Ordinal) + startCharacter.Length),
                        (text.IndexOf(endCharacter, StringComparison.Ordinal) -
                         text.IndexOf(startCharacter, StringComparison.Ordinal) - startCharacter.Length));
            }
            catch
            {
                return text;
            }
        }

        private void ListBoxGroupBy_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete)
            {
                DeleteSelectedItemInListBox(ListBoxGroupBy);
                ButtonUpdate.IsEnabled = true;
            }

            int selectedIndex = ListBoxGroupBy.SelectedIndex;

            if (e.Key == Key.NumPad8)
            {
                if (selectedIndex > 0)
                {
                    object selectedItem = ListBoxGroupBy.SelectedItem;
                    ListBoxGroupBy.Items.Remove(selectedItem);
                    ListBoxGroupBy.Items.Insert(selectedIndex - 1, selectedItem);
                    ListBoxGroupBy.SelectedItem = selectedItem;
                    ListBoxGroupBy.ScrollIntoView(selectedItem);
                }
            }

            if (e.Key == Key.NumPad2)
            {
                if (selectedIndex < ListBoxGroupBy.Items.Count - 1)
                {
                    object selectedItem = ListBoxGroupBy.SelectedItem;
                    ListBoxGroupBy.Items.Remove(selectedItem);
                    ListBoxGroupBy.Items.Insert(selectedIndex + 1, selectedItem);
                    ListBoxGroupBy.SelectedItem = selectedItem;
                    ListBoxGroupBy.ScrollIntoView(selectedItem);
                }
            }
        }

        private void ListBoxSelectedColumn_KeyDown(object sender, KeyEventArgs e)
        {
            if (ListBoxSelectedColumn.Items.Count <= 0)
                return;

            int selectedIndex = ListBoxSelectedColumn.SelectedIndex;
            var text = ListBoxSelectedColumn.SelectedValue.ToString();

            if (e.Key == Key.F2)
            {
                ListBoxSelectedColumn.Items.RemoveAt(selectedIndex);
                ListBoxSelectedColumn.Items.Insert(selectedIndex, EditerForm.Edit(text));
                ButtonUpdate.IsEnabled = true;
            }

            if (e.Key == Key.Delete)
            {
                DeleteSelectedItemInListBox(ListBoxSelectedColumn);
                ButtonUpdate.IsEnabled = true;
            }

            if ((Keyboard.IsKeyDown(Key.Left) && Keyboard.IsKeyDown(Key.RightCtrl))
                || Keyboard.IsKeyDown(Key.NumPad4))
            {
                ListBoxSelectedColumn.Items.RemoveAt(selectedIndex);
                ListBoxSelectedColumn.Items.Insert(selectedIndex, ChangeAggregateFunction(text, -1));
                ButtonUpdate.IsEnabled = true;
            }

            if ((Keyboard.IsKeyDown(Key.Right) && Keyboard.IsKeyDown(Key.RightCtrl))
                || Keyboard.IsKeyDown(Key.NumPad6))
            {
                ListBoxSelectedColumn.Items.RemoveAt(selectedIndex);
                ListBoxSelectedColumn.Items.Insert(selectedIndex, ChangeAggregateFunction(text, 1));
                ButtonUpdate.IsEnabled = true;
            }

            ListBoxSelectedColumn.SelectedIndex = selectedIndex;

            if (e.Key == Key.NumPad8)
            {
                if (selectedIndex > 0)
                {
                    object selectedItem = ListBoxSelectedColumn.SelectedItem;
                    ListBoxSelectedColumn.Items.Remove(selectedItem);
                    ListBoxSelectedColumn.Items.Insert(selectedIndex - 1, selectedItem);
                    ListBoxSelectedColumn.SelectedItem = selectedItem;
                    ListBoxSelectedColumn.ScrollIntoView(selectedItem);
                }
            }

            if (e.Key == Key.NumPad2)
            {
                if (selectedIndex < ListBoxSelectedColumn.Items.Count - 1)
                {
                    object selectedItem = ListBoxSelectedColumn.SelectedItem;
                    ListBoxSelectedColumn.Items.Remove(selectedItem);
                    ListBoxSelectedColumn.Items.Insert(selectedIndex + 1, selectedItem);
                    ListBoxSelectedColumn.SelectedItem = selectedItem;
                    ListBoxSelectedColumn.ScrollIntoView(selectedItem);
                }
            }
        }

        private void DeleteSelectedItemInListBox(System.Windows.Controls.ListBox listBox)
        {
            var index = listBox.SelectedIndex;

            listBox.Items.Remove(listBox.SelectedItem);
            if (index > 0)
            {
                if (index >= listBox.Items.Count)
                    listBox.SelectedIndex = index - 1;
            }

            listBox.SelectedIndex = index;

            listBox.UpdateLayout();
            listBox.Focus();
        }

        private void TextBoxWhere_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string fieldData)
            {
                try
                {
                    TextBoxWhere.Text = $"{TextBoxWhere.Text}{fieldData}";
                    ButtonUpdate.IsEnabled = true;
                }
                catch
                {
                    // ignored
                }
            }
        }

        private void TextBoxWhere_PreviewDragOver(object sender, DragEventArgs e)
        {
            e.Handled = true;
        }

        private void ListBoxOrderBy_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string fieldData)
            {
                try
                {
                    ListBoxOrderBy.Items.Add($"<asc> {fieldData}");
                    ListBoxOrderBy.SelectedIndex = ListBoxOrderBy.Items.Count - 1;
                    ListBoxOrderBy.ScrollIntoView(ListBoxOrderBy.SelectedItem);
                    ButtonUpdate.IsEnabled = true;
                }
                catch
                {
                    // ignored
                }
            }
        }

        private void ListBoxGroupBy_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string fieldData)
            {
                try
                {
                    ListBoxGroupBy.Items.Add(fieldData);
                    ListBoxGroupBy.SelectedIndex = ListBoxSelectedColumn.Items.Count - 1;
                    ListBoxGroupBy.ScrollIntoView(ListBoxSelectedColumn.SelectedItem);
                    ButtonUpdate.IsEnabled = true;
                }
                catch
                {
                    // ignored
                }
            }
        }

        private void ListBoxSelectedColumn_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string fieldData)
            {
                try
                {
                    var columnName = RenameColumnNameIfPresent(fieldData,
                        ListBoxSelectedColumn.Items.OfType<string>().ToList());

                    ListBoxSelectedColumn.Items.Add(columnName);
                    ListBoxSelectedColumn.SelectedIndex = ListBoxSelectedColumn.Items.Count - 1;
                    ListBoxSelectedColumn.ScrollIntoView(ListBoxSelectedColumn.SelectedItem);
                    ButtonUpdate.IsEnabled = true;
                }
                catch
                {
                    // ignored
                }
            }
        }

        private string RenameColumnNameIfPresent(string columnName, List<string> columns)
        {
            if (!columns.Contains(columnName))
            {
                return columnName;
            }

            int i = 1;
            columnName = columnName.Replace("[", string.Empty).Replace("]", string.Empty);
            var newColumnName = $"[{columnName}] AS [{columnName}{i}]";

            while (columns.Contains(newColumnName))
            {
                i++;
                newColumnName = $"[{columnName}] AS [{columnName}{i}]";
            }
            return newColumnName;
        }

        private void ListBoxFields_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            try
            {
                Point mousePosition = e.GetPosition(null);

                if (e.LeftButton == MouseButtonState.Pressed
                    && Math.Abs(mousePosition.X) > SystemParameters.MinimumHorizontalDragDistance
                    && Math.Abs(mousePosition.Y) > SystemParameters.MinimumVerticalDragDistance)
                {
                    var selectedItem = (string)ListBoxFields.SelectedItem;

                    DragDrop.DoDragDrop(this, new DataObject(DataFormats.FileDrop, selectedItem), DragDropEffects.Copy);
                }
            }
            catch
            {
                // ignored
            }
        }

        private void CheckIfConfigurationUpdated()
        {
            if (ButtonUpdate.IsEnabled)
            {
                var choice = MessageBox.Show("Update configuration?", "Configuration change not updated       ", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (choice == MessageBoxResult.Yes)
                {
                    DashboardForm.UpdateConfig();
                    ButtonUpdate.IsEnabled = false;
                }
            }
        }

        private void Dashboard_OnClosing(object sender, CancelEventArgs e)
        {
            DashboardForm.OnClosing();
        }
    }
}
