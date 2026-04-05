using XLRaterUI.Configs;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace XLRaterUI
{
    public static class SchedulerForm
    {
        private static Scheduler _scheduler;
        private static List<TaskConfig> _taskConfigs;
        private static SchedulerConfig _schedulerConfig;
        private static bool _buttonAddTaskInSchedulerClicked;
        public static string PopulateForm(string taskConfigJson)
        {
            _taskConfigs = JsonConvert.DeserializeObject<List<TaskConfig>>(taskConfigJson) ?? new List<TaskConfig>();
            _schedulerConfig = new SchedulerConfig();
            _buttonAddTaskInSchedulerClicked = false;

            _scheduler = new Scheduler();
            foreach (var config in _taskConfigs)
                _scheduler.ComboBoxTask.Items.Add(config.Name);

            if (_taskConfigs.Count > 0)
                _scheduler.ComboBoxTask.SelectedIndex = 0;

            _scheduler.ShowDialog();

            return JsonConvert.SerializeObject(_schedulerConfig, Formatting.Indented);
        }

        public static void UpdateConfig()
        {
            _buttonAddTaskInSchedulerClicked = true;
            _schedulerConfig.TaskName = _scheduler.ComboBoxTask.Text;
            _schedulerConfig.SchedulerSetting = new List<string>();

            var startDate = _scheduler.DatePickerStartDate.DisplayDate;
            int.TryParse(_scheduler.ComboBoxHour.Text, out var hh);
            int.TryParse(_scheduler.ComboBoxMinute.Text, out var mm);

            var startDateTime = new DateTime(startDate.Year, startDate.Month, startDate.Day,
                                                        hh, mm, 0);

            _schedulerConfig.StartTime = startDateTime;

            var tabSelected = ((TabItem)_scheduler.TabControl.SelectedValue).Header.ToString();

            if (tabSelected.Equals("One time"))
            {
                _schedulerConfig.SchedulerSetting.Add(tabSelected);
            }
            if (tabSelected.Equals("Daily"))
            {
                _schedulerConfig.SchedulerSetting.Add(tabSelected);

                if (!int.TryParse(_scheduler.TextBoxDailyInterval.Text.Trim(), out var dailyInterval))
                {
                    MessageBox.Show("Please enter numerical data for daily interval");
                    return;
                }
                _schedulerConfig.SchedulerSetting.Add(dailyInterval.ToString());
            }
            if (tabSelected.Equals("Weekly"))
            {
                _schedulerConfig.SchedulerSetting.Add(tabSelected);

                if (!int.TryParse(_scheduler.TextBoxWeeklyInterval.Text.Trim(), out var weeklyInterval))
                {
                    MessageBox.Show("Please enter numerical data for weekly interval");
                    return;
                }

                if (string.IsNullOrWhiteSpace(_scheduler.LabelDaysInWeeklyTab.Content.ToString()))
                {
                    MessageBox.Show("Please select days to schedule before submitting");
                    return;
                }

                _schedulerConfig.SchedulerSetting.Add(weeklyInterval.ToString());
                _schedulerConfig.SchedulerSetting.Add(_scheduler.LabelDaysInWeeklyTab.Content.ToString());
            }
            if (tabSelected.Equals("Monthly"))
            {
                if (string.IsNullOrWhiteSpace(_scheduler.LabelMonthsInMonthlyTab.Content.ToString()))
                {
                    MessageBox.Show("Please select months to schedule before submitting");
                    return;
                }
                if (string.IsNullOrWhiteSpace(_scheduler.LabelDaysInMonthlyTab.Content.ToString()))
                {
                    MessageBox.Show("Please select days to schedule before submitting");
                    return;
                }

                _schedulerConfig.SchedulerSetting.Add(tabSelected);
                _schedulerConfig.SchedulerSetting.Add(_scheduler.LabelMonthsInMonthlyTab.Content.ToString());
                _schedulerConfig.SchedulerSetting.Add(_scheduler.LabelDaysInMonthlyTab.Content.ToString());
            }

            _scheduler.Close();
        }

        public static void ClearConfig()
        {
            if (_buttonAddTaskInSchedulerClicked == false)
            {
                _schedulerConfig = null;
            }
        }
    }
}
