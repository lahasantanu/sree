using System;
using System.Windows;
using XLRaterUI.Configs;
using Newtonsoft.Json;

namespace XLRaterUI
{
    public static class LockUnlockForm
    {
        private static LockUnlock _lockUnlock;
        private static LockConfig _lockConfig;
        private static bool _cancelledByCloseButton;

        public static string PopulateForm(string json)
        {
            _cancelledByCloseButton = true;
            _lockUnlock = new LockUnlock();
            _lockConfig = JsonConvert.DeserializeObject<LockConfig>(json);

            if (string.IsNullOrWhiteSpace(_lockConfig.Password))
            {
                // No Password // Config need to be locked
                _lockConfig.IsLocked = false;
                _lockUnlock.LabelHeader.Content = "Enter password to lock config";
                _lockUnlock.ButtonLockUnlock.Content = "Lock";

                _lockUnlock.LabelConfirmPassword.Visibility = Visibility.Visible;
                _lockUnlock.PasswordBoxConfirmPassword.Visibility = Visibility.Visible;
            }
            else
            {
                // Password // Config need to be unlocked
                _lockConfig.IsLocked = true;
                _lockUnlock.LabelHeader.Content = "Enter password to unlock config";
                _lockUnlock.ButtonLockUnlock.Content = "Unlock";

                _lockUnlock.LabelConfirmPassword.Visibility = Visibility.Hidden;
                _lockUnlock.PasswordBoxConfirmPassword.Visibility = Visibility.Hidden;
            }

            _lockUnlock.ShowDialog();

            return _cancelledByCloseButton ? string.Empty : JsonConvert.SerializeObject(_lockConfig, Formatting.Indented);
        }

        public static void UpdateLockConfig()
        {
            _lockConfig.IsLocked = false;
            _lockConfig.EnteredPassword = _lockUnlock.PasswordBoxEnterPassword.Password.ToString();
            _lockConfig.UserName = Environment.UserName;
            _lockConfig.UpdatedTime = DateTime.Now;
            _lockUnlock.Close();
        }

        public static void UpdateUnlockConfig()
        {
            _lockConfig.IsLocked = true;
            _lockConfig.EnteredPassword = _lockUnlock.PasswordBoxEnterPassword.Password;
            _lockUnlock.Close();
        }

        public static bool CorrectPassword(string password)
        {
            return _lockConfig.Password.Equals(password);
        }

        public static void FormClosedByLockButton()
        {
            _cancelledByCloseButton = false;
        }

        public static string GetLockDetails()
        {
            return $"Protected by {_lockConfig.UserName} on {_lockConfig.UpdatedTime:dd-MMM-yy hh:mm}";
        }
    }
}
