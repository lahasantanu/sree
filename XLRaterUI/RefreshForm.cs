using System.Windows.Threading;

namespace XLRaterUI
{
    public static class RefreshForm
    {
        private static Refresh _refresh;

        public static void Show()
        {
            _refresh = new Refresh();
            _refresh.Show();
        }

        public static void Show(string text)
        {
            _refresh.RefreshTextBlock.Text = text;
            _refresh.RefreshTextBlock.Dispatcher?.Invoke(delegate { }, DispatcherPriority.Render);
        }

        public static void Unload()
        {
            _refresh.Hide();
            _refresh.Close();
        }
    }
}
