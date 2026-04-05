namespace XLRaterUI
{
    public static class CredentialForm
    {
        private static Credential _credential;
        private static string _userId;
        private static string _password;

        public static string[] AddCredential(string userId = "", string password = "")
        {
            _credential = new Credential();
            _credential.TextBoxUserId.Text = userId;
            _credential.BoxUserCredential.Password = password;

            _credential.ShowDialog();

            return new []{ _userId, _password };
        }

        public static void Unload()
        {
            _credential.Hide();
            _credential.Close();
        }

        public static void UpdateCredential()
        {
            _userId = _credential.TextBoxUserId.Text;
            _password = _credential.BoxUserCredential.Password;
            Unload();
        }

    }
}
