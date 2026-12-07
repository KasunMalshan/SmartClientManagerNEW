// ============================================================
// File: Helpers/ScreenFit.cs
// Purpose: Keeps windows inside the current monitor's work area
//          so the app can open on small and large screens.
// ============================================================

using System.Drawing;

namespace SmartClientManager.Helpers
{
    public static class ScreenFit
    {
        public static Rectangle WorkingArea(Control control)
        {
            Screen screen = control.IsHandleCreated
                ? Screen.FromControl(control)
                : Screen.PrimaryScreen ?? Screen.AllScreens[0];
            return screen.WorkingArea;
        }

        public static void FitDialog(Form form, int preferredWidth, int preferredHeight, int minWidth, int minHeight)
        {
            Rectangle work = WorkingArea(form);
            int width = Math.Min(preferredWidth, Math.Max(320, work.Width - 16));
            int height = Math.Min(preferredHeight, Math.Max(240, work.Height - 16));

            form.MinimumSize = new Size(
                Math.Min(minWidth, width),
                Math.Min(minHeight, height));
            form.MaximumSize = new Size(work.Width, work.Height);
            form.Size = new Size(width, height);
            form.AutoScroll = preferredWidth > work.Width - 16 || preferredHeight > work.Height - 16;
        }

        public static void PrepareMainWindow(Form form)
        {
            Rectangle work = WorkingArea(form);
            form.MinimumSize = new Size(
                Math.Min(780, Math.Max(640, work.Width)),
                Math.Min(480, Math.Max(400, work.Height)));
            form.StartPosition = FormStartPosition.CenterScreen;
            form.WindowState = FormWindowState.Maximized;
        }
    }
}
