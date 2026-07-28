using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulatorLauncher
{
    public class LicenseTextBox : TextBox
    {
        public event EventHandler PasteIntercepted;

        protected override void WndProc(ref Message m)
        {
            const int WM_PASTE = 0x0302;

            if (m.Msg == WM_PASTE)
            {
                PasteIntercepted?.Invoke(this, EventArgs.Empty);
                return; // evitar que Windows haga el pegado estándar
            }

            base.WndProc(ref m);
        }
    }
}
