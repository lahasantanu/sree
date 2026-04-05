using System.Collections.Generic;

namespace XLRaterUI.Configs
{
    public class TaskConfig
    {
        public string Name { get; set; }
        public List<string> TaskList { get; set; }
        public bool TaskSelected { get; set; }

        public TaskConfig()
        {

        }

        public TaskConfig(string name, List<string> taskList)
        {
            Name = name;
            TaskList = taskList;
            TaskSelected = false;
        }
    }

    public class SchedulerSetting
    {
    }
}
