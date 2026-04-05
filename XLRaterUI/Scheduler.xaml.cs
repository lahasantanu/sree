using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for Scheduler.xaml
    /// </summary>
    public partial class Scheduler : Window
    {
        public Scheduler()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            for (var i = 0; i < 24; i++) ComboBoxHour.Items.Add(i.ToString("00"));
            for (var i = 0; i < 60; i++) ComboBoxMinute.Items.Add(i.ToString("00"));

            DatePickerStartDate.SelectedDate = DateTime.Today;

            var time = DateTime.Now;
            ComboBoxHour.Text = time.Hour.ToString("00");
            ComboBoxMinute.Text = time.Minute.ToString("00");

            ListBoxMonths.Visibility = Visibility.Hidden;
            ListBoxDaysInMonthlyTab.Visibility = Visibility.Hidden;

            LabelDaysInWeeklyTab.MouseDown += LabelDaysInWeeklyTab_MouseDown;
            LabelMonthsInMonthlyTab.MouseDown += LabelMonthsInMonthlyTab_MouseDown;
            LabelDaysInMonthlyTab.MouseDown += LabelDaysInMonthlyTab_MouseDown;

            ListBoxWeeks.MouseDown += ListBoxWeeks_MouseDown;
            ListBoxWeeks.SelectionChanged += ListBoxWeeks_SelectionChanged;

            ListBoxMonths.SelectionChanged += ListBoxMonths_SelectionChanged;
            ListBoxDaysInMonthlyTab.SelectionChanged += ListBoxDaysInMonthlyTab_SelectionChanged;

            ButtonAddTaskInScheduler.Click += ButtonAddTaskInScheduler_Click;
        }


        private void ListBoxDaysInMonthlyTab_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedList = (from ListBoxItem itm in ListBoxDaysInMonthlyTab.Items where itm.IsSelected select itm.Content.ToString()).ToList();
            LabelDaysInMonthlyTab.Content = string.Join(",", selectedList);
        }

        private void ListBoxMonths_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedList = (from ListBoxItem itm in ListBoxMonths.Items where itm.IsSelected select itm.Content.ToString()).ToList();
            LabelMonthsInMonthlyTab.Content = string.Join(",", selectedList);
        }

        private void ListBoxWeeks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedList = (from ListBoxItem itm in ListBoxWeeks.Items where itm.IsSelected select itm.Content.ToString()).ToList();
            LabelDaysInWeeklyTab.Content = string.Join(",", selectedList);
        }

        private void ListBoxWeeks_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var selItems = ListBoxWeeks.SelectedItems.Cast<string>().ToArray();
            LabelDaysInWeeklyTab.Content = string.Join(",", selItems);
        }

        private void LabelDaysInWeeklyTab_MouseDown(object sender, MouseButtonEventArgs e)
        {
            ListBoxWeeks.Visibility =
                ListBoxWeeks.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
        }

        private void LabelDaysInMonthlyTab_MouseDown(object sender, MouseButtonEventArgs e)
        {
            ListBoxDaysInMonthlyTab.Visibility =
                ListBoxDaysInMonthlyTab.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
        }

        private void LabelMonthsInMonthlyTab_MouseDown(object sender, MouseButtonEventArgs e)
        {
            ListBoxMonths.Visibility = ListBoxMonths.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
        }

        private void ButtonAddTaskInScheduler_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ComboBoxTask.Text))
            {
                MessageBox.Show("Please select task to schedule");
                return;
            }

            SchedulerForm.UpdateConfig();
        }

        private void Scheduler_OnClosing(object sender, CancelEventArgs e)
        {
            SchedulerForm.ClearConfig(); ;
        }

    }
}
