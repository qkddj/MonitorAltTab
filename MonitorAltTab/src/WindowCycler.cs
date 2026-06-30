using System;
using System.Collections.Generic;

namespace MonitorAltTab
{
    public static class WindowCycler
    {
        public static WindowInfo Select(IList<WindowInfo> windows, IntPtr currentHandle, Direction direction)
        {
            if (windows == null || windows.Count == 0)
            {
                return null;
            }

            var currentIndex = FindIndex(windows, currentHandle);
            if (currentIndex < 0)
            {
                return direction == Direction.Previous ? windows[windows.Count - 1] : windows[0];
            }

            var delta = direction == Direction.Previous ? -1 : 1;
            var selectedIndex = (currentIndex + delta + windows.Count) % windows.Count;
            return windows[selectedIndex];
        }

        private static int FindIndex(IList<WindowInfo> windows, IntPtr handle)
        {
            for (var i = 0; i < windows.Count; i++)
            {
                if (windows[i].Handle == handle)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
