using System;
using System.Collections.Generic;

namespace MonitorAltTab
{
    public sealed class AltTabSession
    {
        private int selectedIndex;

        private AltTabSession(IList<WindowInfo> windows, Rect monitorBounds, int selectedIndex)
        {
            Windows = windows;
            MonitorBounds = monitorBounds;
            this.selectedIndex = selectedIndex;
        }

        public IList<WindowInfo> Windows { get; private set; }
        public Rect MonitorBounds { get; private set; }

        public int SelectedIndex
        {
            get { return selectedIndex; }
        }

        public bool HasSelection
        {
            get { return Windows != null && Windows.Count > 0 && selectedIndex >= 0; }
        }

        public WindowInfo Selected
        {
            get
            {
                if (!HasSelection)
                {
                    return null;
                }

                return Windows[selectedIndex];
            }
        }

        public static AltTabSession Start(
            IList<WindowInfo> windows,
            Rect monitorBounds,
            IntPtr currentHandle,
            Direction firstDirection)
        {
            var candidates = SwitchPlanner.FilterToMonitor(windows, monitorBounds);
            if (candidates.Count == 0)
            {
                return new AltTabSession(candidates, monitorBounds, -1);
            }

            if (candidates.Count == 1)
            {
                return new AltTabSession(candidates, monitorBounds, 0);
            }

            var currentIndex = FindIndex(candidates, currentHandle);
            var firstStep = firstDirection == Direction.Previous ? -1 : 1;
            var selectedIndex = currentIndex < 0
                ? (firstStep < 0 ? candidates.Count - 1 : 0)
                : Mod(currentIndex + firstStep, candidates.Count);

            return new AltTabSession(candidates, monitorBounds, selectedIndex);
        }

        public void Advance(Direction direction)
        {
            if (!HasSelection)
            {
                return;
            }

            var step = direction == Direction.Previous ? -1 : 1;
            selectedIndex = Mod(selectedIndex + step, Windows.Count);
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

        private static int Mod(int value, int divisor)
        {
            var remainder = value % divisor;
            return remainder < 0 ? remainder + divisor : remainder;
        }
    }
}
