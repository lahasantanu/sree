using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Task.xaml
    /// </summary>
    public partial class Task : Window
    {
        public Task()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            //Initialize
            GridAddNewTask.Visibility = Visibility.Collapsed;
            ComboBoxTask.Items.Add("(+) Add task");

            ComboBoxTask.DropDownClosed += ComboBoxTask_DropDownClosed;
            ButtonAdd.Click += ButtonAdd_Click;

            ListBoxTask.AllowDrop = true;

            TreeViewConfig.MouseMove += TreeViewConfig_MouseMove;
            TreeViewConfig.DragOver += TreeViewConfig_DragOver;

            ListBoxTask.Drop += ListBoxTask_Drop;
            ListBoxTask.KeyDown += ListBoxTask_KeyDown;
            ListBoxTask.MouseDoubleClick += ListBoxTask_MouseDoubleClick;

            ButtonExecuteTask.Click += ButtonExecuteTask_Click;
        }

        private void ListBoxTask_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ListBoxTask.Items.Count <= 0)
                return;

            int selectedIndex = ListBoxTask.SelectedIndex;
            if (selectedIndex <= ListBoxTask.Items.Count - 1)
            {
                object selectedItem = ListBoxTask.SelectedItem;

                if (selectedItem.ToString().StartsWith("RunMacro"))
                {
                    var taskItem = selectedItem.ToString().Split(':');

                    var currentMacroName = taskItem[1].Trim();
                    var macroName = EditerForm.GetMacroName(currentMacroName);
                    ListBoxTask.Items.Remove(selectedItem);
                    ListBoxTask.Items.Insert(selectedIndex, $"{taskItem[0]}: {macroName}");
                    TaskForm.UpdateConfig();
                }
                if (selectedItem.ToString().StartsWith("CalculateFormula"))
                {
                    var taskItem = selectedItem.ToString().Replace("CalculateFormula :", "");

                    var currentRangeName = taskItem.Trim();
                    var rangeName = RangeSelectorForm.GetRangeName(TaskForm.SheetsList, currentRangeName);
                    ListBoxTask.Items.Remove(selectedItem);
                    ListBoxTask.Items.Insert(selectedIndex, $"CalculateFormula : {rangeName}");
                    TaskForm.UpdateConfig();
                }
            }
        }

        private void ButtonExecuteTask_Click(object sender, RoutedEventArgs e)
        {
            if (ComboBoxTask.Text.Equals("(+) Add task"))
            {
                MessageBox.Show($"Please select the task to execute.",
                    "No task selected", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            TaskForm.UpdateSelectedTaskInConfig();
        }

        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            var newTaskName = TextBoxTaskName.Text.Trim();
            ListBoxTask.Items.Clear();

            if (!string.IsNullOrWhiteSpace(newTaskName))
            {
                if (!ComboBoxTask.Items.Contains(newTaskName))
                {
                    ComboBoxTask.Items.Add(newTaskName);
                }
                else
                {
                    MessageBox.Show($"Task name : [{newTaskName}] is already present.",
                        "Please provide new task name", MessageBoxButton.OK,MessageBoxImage.Information);
                    return;
                }
                
                ComboBoxTask.Text = newTaskName;
                GridAddNewTask.Visibility = Visibility.Collapsed;
                TaskForm.UpdateConfig();
                ListBoxTask.AllowDrop = true;
            }
        }

        private void ComboBoxTask_DropDownClosed(object sender, System.EventArgs e)
        {
            ListBoxTask.Items.Clear();

            if (ComboBoxTask.Text.Equals("(+) Add task"))
            {
                GridAddNewTask.Visibility = ComboBoxTask.Text.Equals("(+) Add task") ? Visibility.Visible : Visibility.Collapsed;
                TextBoxTaskName.Text = $"Task{GetNewTaskName()}";
                ListBoxTask.AllowDrop = false;
            }
            else
            {
                GridAddNewTask.Visibility = ComboBoxTask.Text.Equals("(+) Add task") ? Visibility.Visible : Visibility.Collapsed;
                ListBoxTask.AllowDrop = true;
                foreach (var task in TaskForm.GetTaskList())
                    ListBoxTask.Items.Add(task);
            }
        }

        private int GetNewTaskName()
        {
            var i = 1;
            while (ComboBoxTask.Items.Contains($"Task{i}"))
                i++;
            return i;
        }

        private void ListBoxTask_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (ListBoxTask.Items.Count <= 0)
                return;

            int selectedIndex = ListBoxTask.SelectedIndex;

            if (e.Key == Key.Delete)
            {
                DeleteSelectedItemInListBox(ListBoxTask);
            }

            if (e.Key == Key.NumPad8)
            {
                if (selectedIndex > 0)
                {
                    object selectedItem = ListBoxTask.SelectedItem;
                    ListBoxTask.Items.Remove(selectedItem);
                    ListBoxTask.Items.Insert(selectedIndex - 1, selectedItem);
                    ListBoxTask.SelectedItem = selectedItem;
                    ListBoxTask.ScrollIntoView(selectedItem);
                }
            }

            if (e.Key == Key.NumPad2)
            {
                if (selectedIndex < ListBoxTask.Items.Count - 1)
                {
                    object selectedItem = ListBoxTask.SelectedItem;
                    ListBoxTask.Items.Remove(selectedItem);
                    ListBoxTask.Items.Insert(selectedIndex + 1, selectedItem);
                    ListBoxTask.SelectedItem = selectedItem;
                    ListBoxTask.ScrollIntoView(selectedItem);
                }
            }

            if (e.Key == Key.F2)
            {
                if (selectedIndex <= ListBoxTask.Items.Count - 1)
                {
                    object selectedItem = ListBoxTask.SelectedItem;

                    if (selectedItem.ToString().StartsWith("RunMacro"))
                    {
                        var taskItem = selectedItem.ToString().Split(':');

                        var currentMacroName = taskItem[1].Trim();
                        var macroName = EditerForm.GetMacroName(currentMacroName);
                        ListBoxTask.Items.Remove(selectedItem);
                        ListBoxTask.Items.Insert(selectedIndex, $"{taskItem[0]}: {macroName}");
                    }
                    if (selectedItem.ToString().StartsWith("CalculateFormula"))
                    {
                        var taskItem = selectedItem.ToString().Replace("CalculateFormula :","");

                        var currentRangeName = taskItem.Trim();
                        var rangeName = RangeSelectorForm.GetRangeName(TaskForm.SheetsList, currentRangeName);
                        ListBoxTask.Items.Remove(selectedItem);
                        ListBoxTask.Items.Insert(selectedIndex, $"CalculateFormula : {rangeName}");
                    }
                }
            }

            TaskForm.UpdateConfig();
        }

        private void ListBoxTask_Drop(object sender, DragEventArgs e)
        {
            if (ComboBoxTask.Text == "")
            {
                MessageBox.Show("Please select or add a task", "Select/Add task", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var obj = e.Data.GetData(typeof(TreeViewItem)) as TreeViewItem;

            if (obj?.Parent is TreeView)
            {
                if (obj.Header.ToString().Equals("RunMacro"))
                {
                    var macroName = EditerForm.GetMacroName("");
                    if (!string.IsNullOrWhiteSpace(macroName))
                    {
                        ListBoxTask.Items.Add($"{obj.Header} : {macroName}");
                    }
                }
                else if (obj.Header.ToString().Equals("CalculateFormula"))
                {
                    var rangeName = RangeSelectorForm.GetRangeName(TaskForm.SheetsList);
                    if (!string.IsNullOrWhiteSpace(rangeName))
                    {
                        ListBoxTask.Items.Add($"{obj.Header} : {rangeName}");
                    }
                }
                else
                {
                    ListBoxTask.Items.Add($"{obj.Header} : All");
                }
            }

            if (obj?.Parent is TreeViewItem item)
                ListBoxTask.Items.Add($"{item?.Header} : {obj.Header}");

            TaskForm.UpdateConfig();
        }

        private void TreeViewConfig_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(typeof(Task)) ? DragDropEffects.Move : DragDropEffects.None;
        }

        private void TreeViewConfig_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed && TreeViewConfig.SelectedValue != null)
            {
                DragDrop.DoDragDrop(TreeViewConfig, TreeViewConfig.SelectedValue,
                    DragDropEffects.Move);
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

        internal static async System.Threading.Tasks.Task Run(Action value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            await System.Threading.Tasks.Task.Run(value);
        }
    }
}
