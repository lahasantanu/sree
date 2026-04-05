using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using XLRaterUI.Configs;
using Newtonsoft.Json;

namespace XLRaterUI
{
    public static class TaskForm
    {
        private static Task _task;
        private static TaskConfig _config;
        private static List<TaskConfig> _configs;
        public static List<string> SheetsList;

        public static string PopulateForm(string importJson, string databaseImportJson, string processJson,
                string dashboardJson, string excelExportJson, string powerpointJson, string mailJson, string taskConfigJson, string sharePointConfigJson,
                List<string> sheets)
        {
            _task = new Task();
            _configs = JsonConvert.DeserializeObject<List<TaskConfig>>(taskConfigJson) ?? new List<TaskConfig>();
            SheetsList = sheets;

            foreach (var config in _configs) _task.ComboBoxTask.Items.Add(config.Name);
            PopulateTreeView(importJson, databaseImportJson, processJson, 
                                dashboardJson, excelExportJson, powerpointJson, mailJson, sharePointConfigJson);

            SelectFirstTask();

            _task.ShowDialog();
            return JsonConvert.SerializeObject(_configs, Formatting.Indented);
        }

        private static void SelectFirstTask()
        {
            if (_configs.Count > 0)
            {
                _config = _configs[0];
                _task.ComboBoxTask.Text = _config.Name;
                foreach (var task in _config.TaskList) _task.ListBoxTask.Items.Add(task);
            }
        }

        public static List<string> GetTaskList()
        {
            var taskName = _task.ComboBoxTask.Text;
            _config = _configs.FirstOrDefault(x => x.Name.Equals(taskName));

            return _config != null ? _config.TaskList : new List<string>();
        }

        private static void PopulateTreeView(string importJson, string databaseImportJson, string processJson,
            string dashboardJson, string excelExportJson, string powerpointJson, string mailJson, string sharePointConfigJson)
        {
            //==================Import===================================
            var inputConfigs = JsonConvert.DeserializeObject<List<InputConfig>>(importJson);
            var parentItem = new TreeViewItem {Header = "Import"};
            _task.TreeViewConfig.Items.Add(parentItem);

            if (inputConfigs != null)
            {
                foreach (var config in inputConfigs)
                {
                    var childItem = new TreeViewItem {Header = config.Id, IsExpanded = true};
                    parentItem.Items.Add(childItem);
                }
            }

            //==================Database Import===========================
            var databaseImportConfigs = JsonConvert.DeserializeObject<List<DatabaseImportConfig>>(databaseImportJson);
            parentItem = new TreeViewItem {Header = "Database Import"};
            _task.TreeViewConfig.Items.Add(parentItem);

            if (databaseImportConfigs != null)
            {
                foreach (var config in databaseImportConfigs)
                {
                    var childItem = new TreeViewItem {Header = config.Id, IsExpanded = true};
                    parentItem.Items.Add(childItem);
                }
            }

            //==================Process====================================
            var processConfigs = JsonConvert.DeserializeObject<List<ProcessConfig>>(processJson);
            parentItem = new TreeViewItem {Header = "Process"};
            _task.TreeViewConfig.Items.Add(parentItem);

            if (processConfigs != null)
            {
                foreach (var config in processConfigs)
                {
                    var childItem = new TreeViewItem {Header = config.DataSheetName, IsExpanded = true};
                    parentItem.Items.Add(childItem);
                }
            }

            //==================Dashboard====================================
            var dashboardConfigs = JsonConvert.DeserializeObject<List<DashboardConfig>>(dashboardJson);
            parentItem = new TreeViewItem { Header = "Dashboard" };
            _task.TreeViewConfig.Items.Add(parentItem);

            if (processConfigs != null)
            {
                foreach (var config in dashboardConfigs)
                {
                    var childItem = new TreeViewItem { Header = config.DestinationAddress, IsExpanded = true };
                    parentItem.Items.Add(childItem);
                }
            }

            //==================Export====================================
            var exportConfigs = JsonConvert.DeserializeObject<List<ExcelConfig>>(excelExportJson);
            parentItem = new TreeViewItem {Header = "Export"};
            _task.TreeViewConfig.Items.Add(parentItem);

            if (exportConfigs != null)
            {
                foreach (var config in exportConfigs)
                {
                    var childItem = new TreeViewItem {Header = config.Id, IsExpanded = true};
                    parentItem.Items.Add(childItem);
                }
            }

            //==================Powerpoint====================================
            var powerpointConfigs = JsonConvert.DeserializeObject<List<PowerpointConfig>>(powerpointJson);
            parentItem = new TreeViewItem {Header = "Powerpoint"};
            _task.TreeViewConfig.Items.Add(parentItem);

            if (powerpointConfigs != null)
            {
                foreach (var config in powerpointConfigs)
                {
                    var childItem = new TreeViewItem {Header = config.Id, IsExpanded = true};
                    parentItem.Items.Add(childItem);
                }
            }

            //==================Mail==========================================
            var mailConfigs = JsonConvert.DeserializeObject<List<MailConfig>>(mailJson);
            parentItem = new TreeViewItem {Header = "Email"};
            _task.TreeViewConfig.Items.Add(parentItem);

            if (mailConfigs != null)
            {
                foreach (var config in mailConfigs)
                {
                    var childItem = new TreeViewItem {Header = config.Id, IsExpanded = true};
                    parentItem.Items.Add(childItem);
                }
            }

            //==================SharePoint====================================
            var sharePointConfigs = JsonConvert.DeserializeObject<List<SharePointConfig>>(sharePointConfigJson);
            parentItem = new TreeViewItem { Header = "SharePoint" };
            _task.TreeViewConfig.Items.Add(parentItem);

            if (sharePointConfigs != null)
            {
                foreach (var config in sharePointConfigs)
                {
                    var childItem = new TreeViewItem { Header = config.Id, IsExpanded = true };
                    parentItem.Items.Add(childItem);
                }
            }

            //==================RunMacro====================================
            parentItem = new TreeViewItem { Header = "RunMacro" };
            _task.TreeViewConfig.Items.Add(parentItem);

            //==================Calculate Formula====================================
            parentItem = new TreeViewItem { Header = "CalculateFormula" };
            _task.TreeViewConfig.Items.Add(parentItem);
        }

        public static void UpdateConfig()
        {
            var taskName = _task.ComboBoxTask.Text;
            var taskList = _task.ListBoxTask.Items.Cast<string>().ToList();

            _config = null;

            try
            {
                _config = _configs.FirstOrDefault(x => x.Name.Equals(taskName));
            }
            catch
            {
                // ignored
            }

            if (_config == null && !string.IsNullOrWhiteSpace(taskName))
            {
                _config = new TaskConfig {Name = taskName};
                _configs.Add(_config);
            }

            if (_config != null) _config.TaskList = taskList;
        }

        public static void UpdateSelectedTaskInConfig()
        {
            foreach (var config in _configs)
            {
                config.TaskSelected = false;
                if (config.Name.Equals(_task.ComboBoxTask.Text))
                {
                    config.TaskSelected = true;
                }
            }
            _task.Close();
        }
    }
}
