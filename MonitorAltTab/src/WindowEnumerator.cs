using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace MonitorAltTab
{
    internal sealed class WindowEnumerator
    {
        public Rect GetCurrentMonitorBounds(IntPtr foregroundWindow)
        {
            if (foregroundWindow != IntPtr.Zero)
            {
                var foregroundMonitor = NativeMethods.MonitorFromWindow(
                    foregroundWindow,
                    NativeMethods.MONITOR_DEFAULTTONEAREST);

                Rect foregroundBounds;
                if (TryGetMonitorBounds(foregroundMonitor, out foregroundBounds))
                {
                    return foregroundBounds;
                }
            }

            return GetCursorMonitorBounds();
        }

        private Rect GetCursorMonitorBounds()
        {
            NativeMethods.POINT point;
            if (!NativeMethods.GetCursorPos(out point))
            {
                throw new InvalidOperationException("Could not read cursor position.");
            }

            var monitor = NativeMethods.MonitorFromPoint(point, NativeMethods.MONITOR_DEFAULTTONEAREST);
            if (monitor == IntPtr.Zero)
            {
                throw new InvalidOperationException("Could not find monitor for cursor.");
            }

            Rect monitorBounds;
            if (!TryGetMonitorBounds(monitor, out monitorBounds))
            {
                throw new InvalidOperationException("Could not read monitor bounds.");
            }

            return monitorBounds;
        }

        private static bool TryGetMonitorBounds(IntPtr monitor, out Rect monitorBounds)
        {
            monitorBounds = new Rect();
            if (monitor == IntPtr.Zero)
            {
                return false;
            }

            var info = new NativeMethods.MONITORINFO();
            info.cbSize = Marshal.SizeOf(typeof(NativeMethods.MONITORINFO));
            if (!NativeMethods.GetMonitorInfo(monitor, ref info))
            {
                return false;
            }

            monitorBounds = FromNativeRect(info.rcMonitor);
            return true;
        }

        public IntPtr GetForegroundWindow()
        {
            return NativeMethods.GetForegroundWindow();
        }

        public IList<WindowInfo> GetWindows()
        {
            var windows = new List<WindowInfo>();
            NativeMethods.EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                WindowInfo window;
                if (TryCreateWindowInfo(hWnd, out window))
                {
                    windows.Add(window);
                }

                return true;
            }, IntPtr.Zero);

            return windows;
        }

        public bool Activate(WindowInfo window)
        {
            if (window == null || window.Handle == IntPtr.Zero)
            {
                return false;
            }

            var foreground = NativeMethods.GetForegroundWindow();
            var currentThread = NativeMethods.GetCurrentThreadId();
            int foregroundProcessId;
            int targetProcessId;
            var foregroundThread = foreground == IntPtr.Zero
                ? 0
                : NativeMethods.GetWindowThreadProcessId(foreground, out foregroundProcessId);
            var targetThread = NativeMethods.GetWindowThreadProcessId(window.Handle, out targetProcessId);

            var attachedForeground = false;
            var attachedTarget = false;

            try
            {
                if (foregroundThread != 0 && foregroundThread != currentThread)
                {
                    attachedForeground = NativeMethods.AttachThreadInput(currentThread, foregroundThread, true);
                }

                if (targetThread != 0 && targetThread != currentThread)
                {
                    attachedTarget = NativeMethods.AttachThreadInput(currentThread, targetThread, true);
                }

                if (NativeMethods.IsIconic(window.Handle))
                {
                    NativeMethods.ShowWindow(window.Handle, NativeMethods.SW_RESTORE);
                }

                NativeMethods.BringWindowToTop(window.Handle);
                var foregroundSet = NativeMethods.SetForegroundWindow(window.Handle);
                NativeMethods.SetActiveWindow(window.Handle);
                NativeMethods.SetFocus(window.Handle);

                return foregroundSet || NativeMethods.GetForegroundWindow() == window.Handle;
            }
            finally
            {
                if (attachedTarget)
                {
                    NativeMethods.AttachThreadInput(currentThread, targetThread, false);
                }

                if (attachedForeground)
                {
                    NativeMethods.AttachThreadInput(currentThread, foregroundThread, false);
                }
            }
        }

        private static bool TryCreateWindowInfo(IntPtr hWnd, out WindowInfo window)
        {
            window = null;

            if (!IsAltTabCandidate(hWnd))
            {
                return false;
            }

            NativeMethods.RECT nativeRect;
            if (!NativeMethods.GetWindowRect(hWnd, out nativeRect))
            {
                return false;
            }

            var currentBounds = FromNativeRect(nativeRect);
            var minimized = NativeMethods.IsIconic(hWnd);
            var restoreBounds = GetRestoreBounds(hWnd, currentBounds);
            var bounds = WindowBoundsSelector.Select(currentBounds, restoreBounds, minimized);
            if (bounds.Width == 0 || bounds.Height == 0)
            {
                return false;
            }

            window = new WindowInfo(hWnd, GetTitle(hWnd), bounds);
            return true;
        }

        private static bool IsAltTabCandidate(IntPtr hWnd)
        {
            if (!NativeMethods.IsWindowVisible(hWnd))
            {
                return false;
            }

            if (IsCloaked(hWnd))
            {
                return false;
            }

            if (NativeMethods.GetWindowTextLength(hWnd) == 0)
            {
                return false;
            }

            var style = NativeMethods.GetWindowLongPtr(hWnd, NativeMethods.GWL_STYLE).ToInt64();
            if ((style & NativeMethods.WS_DISABLED) != 0)
            {
                return false;
            }

            var exStyle = NativeMethods.GetWindowLongPtr(hWnd, NativeMethods.GWL_EXSTYLE).ToInt64();
            var isToolWindow = (exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0;
            var isAppWindow = (exStyle & NativeMethods.WS_EX_APPWINDOW) != 0;
            var owner = NativeMethods.GetWindow(hWnd, NativeMethods.GW_OWNER);

            if (isToolWindow)
            {
                return false;
            }

            if (owner != IntPtr.Zero && !isAppWindow)
            {
                return false;
            }

            return true;
        }

        private static bool IsCloaked(IntPtr hWnd)
        {
            int cloaked;
            var result = NativeMethods.DwmGetWindowAttribute(
                hWnd,
                NativeMethods.DWMWA_CLOAKED,
                out cloaked,
                Marshal.SizeOf(typeof(int)));

            return result == 0 && cloaked != 0;
        }

        private static string GetTitle(IntPtr hWnd)
        {
            var length = NativeMethods.GetWindowTextLength(hWnd);
            if (length <= 0)
            {
                return string.Empty;
            }

            var builder = new StringBuilder(length + 1);
            NativeMethods.GetWindowText(hWnd, builder, builder.Capacity);
            return builder.ToString();
        }

        private static Rect FromNativeRect(NativeMethods.RECT rect)
        {
            return new Rect(rect.Left, rect.Top, rect.Right, rect.Bottom);
        }

        private static Rect GetRestoreBounds(IntPtr hWnd, Rect fallbackBounds)
        {
            var placement = new NativeMethods.WINDOWPLACEMENT();
            placement.length = Marshal.SizeOf(typeof(NativeMethods.WINDOWPLACEMENT));
            if (!NativeMethods.GetWindowPlacement(hWnd, ref placement))
            {
                return fallbackBounds;
            }

            return FromNativeRect(placement.rcNormalPosition);
        }
    }
}
