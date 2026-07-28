namespace SimulatorLauncher
{
    public class TabControlWithoutHeader : TabControl
    {
        protected override void WndProc(ref Message m)
        {
            // 0x1328 = TCM_ADJUSTRECT
            if (m.Msg == 0x1328 && !DesignMode)
            {
                m.Result = (IntPtr)1;
                return;
            }
            base.WndProc(ref m);
        }
    }
}
