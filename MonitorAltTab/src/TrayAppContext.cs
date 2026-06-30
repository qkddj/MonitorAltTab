using System;
using System.Drawing;
using System.Windows.Forms;

namespace MonitorAltTab
{
    internal sealed class TrayAppContext : ApplicationContext
    {
        private readonly AltTabController controller;
        private readonly KeyboardHook keyboardHook;
        private readonly NotifyIcon notifyIcon;
        private readonly ToolStripMenuItem pauseMenuItem;
        private readonly Timer switchTimer;
        private readonly OverlayForm overlayForm;
        private AltTabSession session;

        public TrayAppContext()
        {
            controller = new AltTabController(new WindowEnumerator());
            keyboardHook = new KeyboardHook();
            keyboardHook.HotkeyPressed += OnHotkeyPressed;
            keyboardHook.Install();

            switchTimer = new Timer();
            switchTimer.Interval = 15;
            switchTimer.Tick += OnSwitchTimerTick;
            overlayForm = new OverlayForm();

            pauseMenuItem = new ToolStripMenuItem("Pause", null, OnPauseClicked);
            var exitMenuItem = new ToolStripMenuItem("Exit", null, OnExitClicked);

            var menu = new ContextMenuStrip();
            menu.Items.Add(pauseMenuItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(exitMenuItem);

            notifyIcon = new NotifyIcon();
            notifyIcon.Icon = SystemIcons.Application;
            notifyIcon.Text = "MonitorAltTab";
            notifyIcon.ContextMenuStrip = menu;
            notifyIcon.Visible = true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                notifyIcon.Visible = false;
                notifyIcon.Dispose();
                switchTimer.Dispose();
                overlayForm.Dispose();
                keyboardHook.Dispose();
            }

            base.Dispose(disposing);
        }

        private void OnHotkeyPressed(object sender, HotkeyEventArgs e)
        {
            e.Handled = true;
            if (session == null || !session.HasSelection)
            {
                session = controller.BeginSession(e.Direction);
            }
            else
            {
                session.Advance(e.Direction);
            }

            if (session != null && session.HasSelection)
            {
                overlayForm.ShowSession(session);
            }

            switchTimer.Stop();
            switchTimer.Start();
        }

        private void OnPauseClicked(object sender, EventArgs e)
        {
            keyboardHook.Enabled = !keyboardHook.Enabled;
            session = null;
            switchTimer.Stop();
            overlayForm.HideSession();
            pauseMenuItem.Text = keyboardHook.Enabled ? "Pause" : "Resume";
        }

        private void OnExitClicked(object sender, EventArgs e)
        {
            ExitThread();
        }

        private void OnSwitchTimerTick(object sender, EventArgs e)
        {
            if (IsAltPressed())
            {
                return;
            }

            switchTimer.Stop();
            var selected = session == null ? null : session.Selected;
            session = null;
            overlayForm.HideSession();
            try
            {
                if (selected != null)
                {
                    controller.ActivateWindow(selected);
                }
            }
            catch
            {
            }
        }

        private static bool IsAltPressed()
        {
            return (NativeMethods.GetAsyncKeyState(NativeMethods.VK_MENU) & 0x8000) != 0;
        }
    }
}
