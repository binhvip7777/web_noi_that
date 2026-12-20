using System;
using System.Windows.Forms;

namespace Sland.WinForms.Forms
{
    internal class NavigationTabControl : TabControl
    {
        public bool HideTabs { get; set; }

        protected override void WndProc(ref Message m)
        {
            const int TcmAdjustRect = 0x1328;
            if (HideTabs && m.Msg == TcmAdjustRect)
            {
                m.Result = (IntPtr)1;
                return;
            }

            base.WndProc(ref m);
        }
    }
}
