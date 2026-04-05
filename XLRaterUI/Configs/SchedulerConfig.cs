using System;
using System.Collections.Generic;

namespace XLRaterUI.Configs
{
    public class SchedulerConfig
    {
        public string TaskName { get; set; }
        public DateTime StartTime { get; set; }
        public List<string> SchedulerSetting { get; set; }
    }
}
