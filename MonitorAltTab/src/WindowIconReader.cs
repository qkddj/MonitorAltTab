using System;
using System.Drawing;

namespace MonitorAltTab
{
    internal static class WindowIconReader
    {
        public static Icon GetIcon(IntPtr windowHandle)
        {
            var iconHandle = NativeMethods.SendMessage(
                windowHandle,
                NativeMethods.WM_GETICON,
                new IntPtr(NativeMethods.ICON_SMALL2),
                IntPtr.Zero);

            if (iconHandle == IntPtr.Zero)
            {
                iconHandle = NativeMethods.SendMessage(
                    windowHandle,
                    NativeMethods.WM_GETICON,
                    new IntPtr(NativeMethods.ICON_SMALL),
                    IntPtr.Zero);
            }

            if (iconHandle == IntPtr.Zero)
            {
                iconHandle = NativeMethods.GetClassLongPtr(windowHandle, NativeMethods.GCL_HICONSM);
            }

            if (iconHandle == IntPtr.Zero)
            {
                iconHandle = NativeMethods.GetClassLongPtr(windowHandle, NativeMethods.GCL_HICON);
            }

            if (iconHandle == IntPtr.Zero)
            {
                return SystemIcons.Application;
            }

            var copiedIcon = NativeMethods.CopyIcon(iconHandle);
            if (copiedIcon == IntPtr.Zero)
            {
                return SystemIcons.Application;
            }

            try
            {
                using (var icon = Icon.FromHandle(copiedIcon))
                {
                    return (Icon)icon.Clone();
                }
            }
            finally
            {
                NativeMethods.DestroyIcon(copiedIcon);
            }
        }
    }
}
