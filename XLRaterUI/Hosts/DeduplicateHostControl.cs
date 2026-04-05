using System.Windows.Forms;
using System.Windows.Forms.Integration;

namespace XLRaterUI.Hosts
{
    public class DeduplicateHostControl : UserControl
    {
        public DeduplicateHostControl(System.Windows.UIElement wpfControl)
        {
            var host = new ElementHost
            {
                Dock = DockStyle.Fill,
                Child = wpfControl
            };

            Controls.Add(host);
        }
    }
}
