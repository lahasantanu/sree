using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using XLRaterUI.Configs;
using DataFormats = System.Windows.DataFormats;
using DataObject = System.Windows.DataObject;
using DragDropEffects = System.Windows.DragDropEffects;
using DragEventArgs = System.Windows.DragEventArgs;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using MessageBox = System.Windows.MessageBox;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using XLRaterUI.Utilities;


namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Import.xaml
    /// </summary>
    public partial class Import : Window
    {
        public Import()
        {

            // Load resources using centralized utility
            // ResourceLoader.LoadColorResources(this, "Resources/Colors.xaml", "pack://application:,,,/XLRaterUI;component/Resources/Colors.xaml");
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            GridExcel.Visibility = Visibility.Collapsed;
            GridText.Visibility = Visibility.Collapsed;

            ListBoxSelectedColumn.AllowDrop = true;
            Grid2.AllowDrop = true;
            ListBoxGroupBy.AllowDrop = true;
            TextBoxUniqueKey.AllowDrop = true;
            TextBoxCondition.AllowDrop = true;

            ButtonBrowse.Click += ButtonBrowse_Click;

            ListBoxSelectedColumn.MouseMove += ListBoxSelectedColumn_MouseMove;

            ListViewAvailableColumn.MouseMove += ListViewAvailableColumn_MouseMove;
            ListBoxSelectedColumn.Drop += ListBoxSelectedColumn_Drop;
            ListBoxSelectedColumn.KeyDown += ListBoxSelectedColumn_KeyDown;

            ListBoxGroupBy.Drop += ListBoxGroupBy_Drop;
            ListBoxGroupBy.KeyDown += ListBoxGroupBy_KeyDown;

            TextBoxCondition.PreviewDragOver += TextBoxCondition_PreviewDragOver;
            TextBoxCondition.Drop += TextBoxCondition_Drop;

            TextBoxUniqueKey.PreviewDragOver += TextBoxUniqueKey_PreviewDragOver;
            TextBoxUniqueKey.Drop += TextBoxUniqueKey_Drop;
            
            ButtonPrev.Click += ButtonPrev_Click;
            ButtonNext.Click += ButtonNext_Click;
            ButtonUpdate.Click += ButtonUpdate_Click;

            TextBoxFilePath.TextChanged += TextBoxFilePath_TextChanged;
            ComboBoxSheetName.SelectionChanged += ComboBoxSheetName_SelectionChanged;
            
            TextBoxRange.TextChanged += TextBoxRange_TextChanged;
            TextBoxDelimiter.TextChanged += TextBoxDelimiter_TextChanged;
            CheckBoxImportAsText.Click += CheckBoxImportAsText_Click;
            ComboBoxHasHeader.SelectionChanged += ComboBoxHasHeader_SelectionChanged;

            TextBoxDestinationSheet.TextChanged += TextBoxDestinationSheet_TextChanged;
            //Selected Column
            //ListBoxGroupBy
            TextBoxUniqueKey.TextChanged += TextBoxUniqueKey_TextChanged;
            TextBoxCondition.TextChanged += TextBoxCondition_TextChanged;

            ButtonSelectAll.Click += ButtonSelectAll_Click;
            ButtonDelete.Click += ButtonDelete_Click;

        }

        private void ButtonSelectAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (ColumnDetail item in ListViewAvailableColumn.Items)
            {
                var columnName = RenameColumnNameIfPresent($"[{item.ColumnName}]",
                    ListBoxSelectedColumn.Items.OfType<string>().ToList());
                ListBoxSelectedColumn.Items.Add(columnName);
            }
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteSelectedItemInListBox(ListBoxSelectedColumn);
        }

        private void TextBoxCondition_PreviewDragOver(object sender, DragEventArgs e)
        {
            e.Handled = true;
        }

        private void TextBoxCondition_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is ColumnDetail columnDetail)
            {
                try
                {
                    TextBoxCondition.Text =$"{TextBoxCondition.Text} [{columnDetail.ColumnName}]";
                }
                catch
                {
                    // ignored
                }
            }

            if (e.Data.GetData(DataFormats.FileDrop) is string listItem)
            {
                var columnName = listItem.Split(new string[] { "AS" }, StringSplitOptions.None).Last().Trim();
                var text = TextBoxCondition.Text;
                text = text.Trim().Equals(string.Empty) ? columnName : $"{text} + {columnName}";

                TextBoxCondition.Text = text;
            }

        }

        private void ButtonNext_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            ImportForm.NextConfig();
        }

        private void ButtonPrev_Click(object sender, RoutedEventArgs e)
        {
            CheckIfConfigurationUpdated();
            ImportForm.PreviousConfig();
        }

        private void CheckIfConfigurationUpdated()
        {
            if (ButtonUpdate.IsEnabled)
            {
                var choice = MessageBox.Show("Update configuration?", "Configuration change not updated       ", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (choice == MessageBoxResult.Yes)
                {
                    ImportForm.UpdateConfigFromForm();
                    ButtonUpdate.IsEnabled = false;
                }
            }
        }

        private void ButtonUpdate_Click(object sender, RoutedEventArgs e)
        {
            ImportForm.UpdateConfigFromForm();
            if (ImportForm.RequiredFieldsPresent())
            {
                ButtonUpdate.IsEnabled = false;
            }
        }

        private void ListViewAvailableColumn_MouseMove(object sender, MouseEventArgs e)
        {
            {
                Point mousePosition = e.GetPosition(null);

                if (e.LeftButton == MouseButtonState.Pressed
                    && Math.Abs(mousePosition.X) > SystemParameters.MinimumHorizontalDragDistance
                    && Math.Abs(mousePosition.Y) > SystemParameters.MinimumVerticalDragDistance)
                {
                    var colorAvailableColumn = ListViewAvailableColumn.Background;
                    var colorSelectedColumn = ListBoxSelectedColumn.Background;
                    var colorGroupBy = ListBoxGroupBy.Background;
                    var colorCondition = TextBoxCondition.Background;

                    var colorSource = new SolidColorBrush(Color.FromRgb(216, 228, 188));
                    var colorDestination = new SolidColorBrush(Color.FromRgb(216, 228, 188));

                    ListViewAvailableColumn.Background = colorSource;
                    ListBoxSelectedColumn.Background = colorDestination;
                    ListBoxGroupBy.Background = colorDestination;
                    TextBoxCondition.Background = colorDestination;

                    try
                    {
                        var selectedItem = (ColumnDetail)ListViewAvailableColumn.SelectedItem;

                        DragDrop.DoDragDrop(this, new DataObject(DataFormats.FileDrop, selectedItem), DragDropEffects.Copy);
                    }
                    catch (Exception errException)
                    {
                        TextBlockError.Text = $"{errException.Message}";
                    }

                    ListViewAvailableColumn.Background = colorAvailableColumn;
                    ListBoxSelectedColumn.Background = colorSelectedColumn;
                    ListBoxGroupBy.Background = colorGroupBy;
                    TextBoxCondition.Background = colorCondition;
                }
            }
        }

        private void ListBoxSelectedColumn_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is ColumnDetail columnDetail)
            {
                try
                {
                    var columnName = RenameColumnNameIfPresent($"[{columnDetail.ColumnName}]",
                        ListBoxSelectedColumn.Items.OfType<string>().ToList());
                    ListBoxSelectedColumn.Items.Add(columnName);
                    ListBoxSelectedColumn.SelectedIndex = ListBoxSelectedColumn.Items.Count - 1;
                    ListBoxSelectedColumn.ScrollIntoView(ListBoxSelectedColumn.SelectedItem);
                }
                catch
                {
                    // ignored
                }
            }
            UpdateConfiguration();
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

        private void ListBoxSelectedColumn_KeyDown(object sender, KeyEventArgs e)
        {
            if (ListBoxSelectedColumn.Items.Count <= 0)
                return;

            UpdateConfiguration();

            int selectedIndex = ListBoxSelectedColumn.SelectedIndex;
            var text = ListBoxSelectedColumn.SelectedValue.ToString();

            if (Keyboard.IsKeyDown(Key.Left) && Keyboard.IsKeyDown(Key.RightCtrl))
            {
                ListBoxSelectedColumn.Items.RemoveAt(selectedIndex);
                ListBoxSelectedColumn.Items.Insert(selectedIndex, ChangeAggregateFunction(text));
            }

            if (Keyboard.IsKeyDown(Key.Right) && Keyboard.IsKeyDown(Key.RightCtrl))
            {
                ListBoxSelectedColumn.Items.RemoveAt(selectedIndex);
                ListBoxSelectedColumn.Items.Insert(selectedIndex, ChangeAggregateFunction(text, -1));
            }

            if (e.Key == Key.F2)
            {
                ListBoxSelectedColumn.Items.RemoveAt(selectedIndex);
                ListBoxSelectedColumn.Items.Insert(selectedIndex, EditerForm.Edit(text));
            }

            ListBoxSelectedColumn.SelectedIndex = selectedIndex;

            if (e.Key == Key.Delete)
            {
                DeleteSelectedItemInListBox(ListBoxSelectedColumn);
            }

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
                if (selectedIndex < ListBoxSelectedColumn.Items.Count -1)
                {
                    object selectedItem = ListBoxSelectedColumn.SelectedItem;
                    ListBoxSelectedColumn.Items.Remove(selectedItem);
                    ListBoxSelectedColumn.Items.Insert(selectedIndex + 1, selectedItem);
                    ListBoxSelectedColumn.SelectedItem = selectedItem;
                    ListBoxSelectedColumn.ScrollIntoView(selectedItem);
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


        private void ListBoxGroupBy_KeyDown(object sender, KeyEventArgs e)
        {
            UpdateConfiguration();

            if (e.Key == Key.Delete)
            {
                DeleteSelectedItemInListBox(ListBoxGroupBy);
            }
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


        private void ButtonBrowse_Click(object sender, RoutedEventArgs e)
        {
            var filePath = ImportForm.GetFileNameFromOpenFileDialog();
            if (!filePath.Equals(string.Empty))
            {
                ImportForm.EnableGridBasedOnFileType(filePath);
                TextBoxFilePath.Text = filePath;

                ComboBoxHasHeader.Text = "Yes";
            }
        }

        private void ListBoxSelectedColumn_MouseMove(object sender, MouseEventArgs e)
        {
            Point mousePosition = e.GetPosition(null);

            if (e.LeftButton == MouseButtonState.Pressed 
                && Math.Abs(mousePosition.X) > SystemParameters.MinimumHorizontalDragDistance
                && Math.Abs(mousePosition.Y) > SystemParameters.MinimumVerticalDragDistance)
            {
                var colorSelectedColumn = ListBoxSelectedColumn.Background;
                var colorUniqueKey = TextBoxUniqueKey.Background;

                var colorSource = new SolidColorBrush(Color.FromRgb(216, 228, 188));
                var colorDestination = new SolidColorBrush(Color.FromRgb(216, 228, 188));

                ListBoxSelectedColumn.Background = colorSource;
                TextBoxUniqueKey.Background = colorDestination;

                try
                {
                    var selectedItem = ListBoxSelectedColumn.SelectedItem;
                    //ListBoxSelectedColumn.Items.Remove(selectedItem);

                    DragDrop.DoDragDrop(this, new DataObject(DataFormats.FileDrop, selectedItem), DragDropEffects.Copy);
                }
                catch(Exception errException)
                {
                    TextBlockError.Text = $"{errException.Message}";
                }

                ListBoxSelectedColumn.Background = colorSelectedColumn;
                TextBoxUniqueKey.Background = colorUniqueKey;
            }
        }

        private void ListBoxGroupBy_Drop(object sender, DragEventArgs e)
        {
            UpdateConfiguration();

            if (e.Data.GetData(DataFormats.FileDrop) is ColumnDetail columnDetail)
            {
                try
                {
                    ListBoxGroupBy.Items.Add($"[{columnDetail.ColumnName}]");
                    ListBoxGroupBy.SelectedIndex = ListBoxGroupBy.Items.Count - 1;
                    ListBoxGroupBy.ScrollIntoView(ListBoxGroupBy.SelectedItem);
                }
                catch
                {
                    // ignored
                }
            }
        }

        private void TextBoxUniqueKey_PreviewDragOver(object sender, DragEventArgs e)
        {
            e.Handled = true;
        }

        private void TextBoxUniqueKey_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string listItem)
            {
                var columnName = listItem.Split(new string[] {" AS ", " as "}, StringSplitOptions.None).Last().Trim();
                var text = TextBoxUniqueKey.Text;
                text = text.Trim().Equals(string.Empty) ? columnName : $"{text} + {columnName}";

                TextBoxUniqueKey.Text = text;
            }
        }

        private void TextBoxFilePath_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            PopulateAvailableColumnListView(true);
        }
        private void ComboBoxSheetName_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            PopulateAvailableColumnListView();
        }

        private void TextBoxRange_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            PopulateAvailableColumnListView();
        }

        private void TextBoxDelimiter_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            PopulateAvailableColumnListView();
        }

        private void CheckBoxImportAsText_Click(object sender, RoutedEventArgs e)
        {
            PopulateAvailableColumnListView();
        }

        private void ComboBoxHasHeader_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            PopulateAvailableColumnListView();
        }

        private void TextBoxUniqueKey_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateConfiguration();
        }

        private void TextBoxCondition_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateConfiguration();
        }

        private void TextBoxDestinationSheet_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateConfiguration();
        }

        private void PopulateAvailableColumnListView(bool filePathChanged = false)
        {
            try
            {
                ImportForm.PopulateAvailableColumnListView(filePathChanged);
            }
            catch (Exception exception)
            {
                var methodName = GetExecutingMethodName(exception);
                TextBlockError.Text = $"{methodName} - {exception.Message}";
            }
        }

        public static string GetExecutingMethodName(Exception exception)
        {
            var trace = new StackTrace(exception);
            var frame = trace.GetFrame(0);
            var method = frame.GetMethod();
            return string.Concat(method.DeclaringType == null ? string.Empty : method.DeclaringType.FullName, ".", method.Name);
        }

        private void UpdateConfiguration()
        {

            ImportForm.UpdateConfiguration();
        }
    }
}
