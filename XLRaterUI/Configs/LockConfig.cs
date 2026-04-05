using System;

namespace XLRaterUI.Configs
{
    public class LockConfig
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string EnteredPassword { get; set; }
        public DateTime UpdatedTime { get; set; }
        public bool IsLocked { get; set; }
    }
}