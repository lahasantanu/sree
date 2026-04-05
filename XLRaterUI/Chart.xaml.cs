using System;
using System.Windows;
using System.Windows.Input;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Chart.xaml
    /// </summary>
    public partial class Chart : Window
    {
        public Chart()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            ListBoxFields.AllowDrop = true;
            ListBoxSeries.AllowDrop = true;
            ListBoxCategory.AllowDrop = true;

            ComboBoxChartType.DropDownClosed += ComboBoxChartType_DropDownClosed;
            ComboBoxChartType.SelectionChanged += ComboBoxChartType_SelectionChanged;

            ListBoxFields.MouseMove += ListBoxFields_MouseMove;
            ListBoxSeries.MouseMove += ListBoxSeries_MouseMove;
            ListBoxCategory.MouseMove += ListBoxCategory_MouseMove;

            ListBoxFields.Drop += ListBoxFields_Drop;
            ListBoxSeries.Drop += ListBoxSeries_Drop;
            ListBoxCategory.Drop += ListBoxCategory_Drop;

            CheckBoxAddNameRange.Click += CheckBoxAddNameRange_Click;
            ButtonSwitchAxis.Click += ButtonSwitchAxis_Click;

            TextBoxDataRange.TextChanged += TextBoxDataRange_TextChanged;
            TextBoxDataRange.MouseDoubleClick += TextBoxDataRange_MouseDoubleClick;
        }

        private void TextBoxDataRange_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ChartForm.GetRangeAddress();
        }

        private void TextBoxDataRange_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            try
            {
                TextBlockError.Text = string.Empty;
                if (ChartForm.EnableEvent)
                {
                    ChartForm.UpdateDataRange();
                    ChartForm.CreateChart();
                }
            }
            catch (Exception exception)
            {
                TextBlockError.Text = exception.Message;
            }
        }

        private void ButtonSwitchAxis_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                TextBlockError.Text = string.Empty;
                ChartForm.SwitchAxis();
            }
            catch (Exception exception)
            {
                TextBlockError.Text = exception.Message;
            }
        }

        private void ListBoxCategory_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string fieldData)
            {
                try
                {
                    ListBoxCategory.Items.Add(fieldData);
                    ListBoxCategory.SelectedIndex = ListBoxCategory.Items.Count - 1;
                    ListBoxCategory.ScrollIntoView(ListBoxCategory.SelectedItem);

                    ChartForm.CreateChart();
                }
                catch
                {
                    // ignored
                }
            }
        }

        private void ListBoxSeries_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string fieldData)
            {
                try
                {
                    ListBoxSeries.Items.Add(fieldData);
                    ListBoxSeries.SelectedIndex = ListBoxSeries.Items.Count - 1;
                    ListBoxSeries.ScrollIntoView(ListBoxSeries.SelectedItem);

                    ChartForm.CreateChart();
                }
                catch
                {
                    // ignored
                }
            }
        }

        private void ListBoxFields_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string fieldData)
            {
                try
                {
                    if (ListBoxFields.Items.Contains(fieldData))
                        return;

                    ListBoxFields.Items.Add(fieldData);
                    ListBoxFields.SelectedIndex = ListBoxFields.Items.Count - 1;
                    ListBoxFields.ScrollIntoView(ListBoxFields.SelectedItem);

                    ChartForm.CreateChart();
                }
                catch
                {
                    // ignored
                }
            }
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
                    //ListBoxFields.Items.Remove(selectedItem);

                    DragDrop.DoDragDrop(this, new DataObject(DataFormats.FileDrop, selectedItem), DragDropEffects.Copy);
                }
            }
            catch
            {
                // ignored
            }
        }

        private void ListBoxSeries_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            try
            {
                Point mousePosition = e.GetPosition(null);

                if (e.LeftButton == MouseButtonState.Pressed
                    && Math.Abs(mousePosition.X) > SystemParameters.MinimumHorizontalDragDistance
                    && Math.Abs(mousePosition.Y) > SystemParameters.MinimumVerticalDragDistance)
                {
                    var selectedItem = (string)ListBoxSeries.SelectedItem;
                    ListBoxSeries.Items.Remove(selectedItem);

                    DragDrop.DoDragDrop(this, new DataObject(DataFormats.FileDrop, selectedItem), DragDropEffects.Copy);
                }
                ChartForm.CreateChart();
            }
            catch
            {
                // ignored
            }
        }

        private void ListBoxCategory_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            try
            {
                Point mousePosition = e.GetPosition(null);

                if (e.LeftButton == MouseButtonState.Pressed
                    && Math.Abs(mousePosition.X) > SystemParameters.MinimumHorizontalDragDistance
                    && Math.Abs(mousePosition.Y) > SystemParameters.MinimumVerticalDragDistance)
                {
                    var selectedItem = (string)ListBoxCategory.SelectedItem;
                    ListBoxCategory.Items.Remove(selectedItem);

                    DragDrop.DoDragDrop(this, new DataObject(DataFormats.FileDrop, selectedItem), DragDropEffects.Copy);
                }
                ChartForm.CreateChart();
            }
            catch
            {
                // ignored
            }
        }

        private void CheckBoxAddNameRange_Click(object sender, RoutedEventArgs e)
        {
            ChartForm.CreateChart();
        }

        private void ComboBoxChartType_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            try
            {
                TextBlockError.Text = string.Empty;
                ChartForm.UpdateChart();
            }
            catch (Exception exception)
            {
                TextBlockError.Text = exception.Message;
            }
        }

        private void ComboBoxChartType_DropDownClosed(object sender, System.EventArgs e)
        {
            try
            {
                TextBlockError.Text = string.Empty;
                ChartForm.UpdateChart();
            }
            catch (Exception exception)
            {
                TextBlockError.Text = exception.Message;
            }
        }

        private void ButtonSwitchAxis_Click_1(object sender, RoutedEventArgs e)
        {

        }
    }
}
