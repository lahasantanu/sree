using System.Net.Mime;
using System.Windows;
using XLRaterUI.Utilities;

namespace XLRaterUI
{
    /// <summary>
    /// Interaction logic for LockUnlock.xaml
    /// </summary>
    public partial class LockUnlock : Window
    {
        public LockUnlock()
        {
            //  Load resources using centralized utility
            ResourceLoader.LoadColorsDictionary(this);

            InitializeComponent();

            TextBlockStatus.Visibility = Visibility.Hidden;
            ButtonLockUnlock.Click += ButtonLockUnlock_Click;            
        }

        private void ButtonLockUnlock_Click(object sender, RoutedEventArgs e)
        {
            if (ButtonLockUnlock.Content.ToString().ToLower().Trim() == "lock")
            {
                if (PasswordBoxEnterPassword.Password.Equals(PasswordBoxConfirmPassword.Password))
                {
                    if (PasswordBoxEnterPassword.Password == "" && PasswordBoxConfirmPassword.Password == "")
                    {
                        TextBlockStatus.Text = "Please enter the password";
                        TextBlockStatus.Visibility = Visibility.Visible;
                        return;
                    }

                    LockUnlockForm.UpdateLockConfig();
                }
                else
                {
                    PasswordBoxEnterPassword.Password = "";
                    PasswordBoxConfirmPassword.Password = "";
                    TextBlockStatus.Visibility = Visibility.Visible;
                    TextBlockStatus.Text = @"Password doesn't match!";
                }
            }
            else
            {
                if (LockUnlockForm.CorrectPassword(PasswordBoxEnterPassword.Password))
                {
                    LockUnlockForm.UpdateUnlockConfig();
                }
                else
                {
                    PasswordBoxEnterPassword.Password = "";
                    TextBlockStatus.Visibility = Visibility.Visible;
                    TextBlockStatus.Text = $"Invalid credential\nEnter correct password\n{LockUnlockForm.GetLockDetails()}";
                }
            }
            LockUnlockForm.FormClosedByLockButton();
        }


    }
}
