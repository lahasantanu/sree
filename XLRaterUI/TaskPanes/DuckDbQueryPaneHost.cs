using System.Windows.Forms;
using System.Windows.Forms.Integration;
using XLRaterUI.Panels;

namespace XLRater.TaskPanes
{
    public sealed class DuckDbQueryPaneHost : UserControl
    {
        public DuckDbQueryPaneHost(DuckDbQueryPanel panel)
        {
            var elementHost = new ElementHost
            {
                Dock = DockStyle.Fill,
                Child = panel
            };

            Controls.Add(elementHost);
        }
    }
}
