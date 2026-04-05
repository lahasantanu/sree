namespace XLRaterUI
{
    public static class EditerForm
    {
        private static Editer _editer;
        private static string _updatedText;

        public static string Edit(string text)
        {
            _editer = new Editer();
            _updatedText = text;
            _editer.TextBoxEditer.Text = _updatedText;
            _editer.ShowDialog();
            
            return _updatedText;
        }

        public static string GetMacroName(string text)
        {
            _editer = new Editer {Title = "Enter macro Name", ButtonUpdate = {Content = "Ok"}};

            _updatedText = text;
            _editer.TextBoxEditer.Text = _updatedText;
            _editer.ShowDialog();

            return _updatedText;
        }


        public static void Update()
        {
            _updatedText = _editer.TextBoxEditer.Text;
            Unload();
        }

        public static void Unload()
        {
            _editer.Hide();
            _editer.Close();
        }
    }
}
