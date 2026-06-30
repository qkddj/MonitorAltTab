using System;
using System.Collections.Generic;

namespace MonitorAltTab
{
    public struct SwitchPlan
    {
        private readonly bool suppressDefault;
        private readonly bool hasTarget;
        private readonly IntPtr targetHandle;

        public SwitchPlan(bool suppressDefault, bool hasTarget, IntPtr targetHandle)
        {
            this.suppressDefault = suppressDefault;
            this.hasTarget = hasTarget;
            this.targetHandle = targetHandle;
        }

        public bool SuppressDefault
        {
            get { return suppressDefault; }
        }

        public bool HasTarget
        {
            get { return hasTarget; }
        }

        public IntPtr TargetHandle
        {
            get { return targetHandle; }
        }
    }

    public static class SwitchPlanner
    {
        public static SwitchPlan Plan(
            IList<WindowInfo> windows,
            Rect monitorBounds,
            IntPtr currentHandle,
            Direction direction)
        {
            var steps = direction == Direction.Previous ? -1 : 1;
            return Plan(windows, monitorBounds, currentHandle, steps);
        }

        public static SwitchPlan Plan(
            IList<WindowInfo> windows,
            Rect monitorBounds,
            IntPtr currentHandle,
            int steps)
        {
            var candidates = FilterToMonitor(windows, monitorBounds);
            if (steps == 0 || candidates.Count <= 1)
            {
                return new SwitchPlan(true, false, IntPtr.Zero);
            }

            var selected = SelectBySteps(candidates, currentHandle, steps);
            if (selected == null)
            {
                return new SwitchPlan(true, false, IntPtr.Zero);
            }

            return new SwitchPlan(true, true, selected.Handle);
        }

        private static WindowInfo SelectBySteps(IList<WindowInfo> windows, IntPtr currentHandle, int steps)
        {
            if (windows == null || windows.Count == 0)
            {
                return null;
            }

            var currentIndex = FindIndex(windows, currentHandle);
            if (currentIndex < 0)
            {
                return steps < 0 ? windows[windows.Count - 1] : windows[0];
            }

            var selectedIndex = Mod(currentIndex + steps, windows.Count);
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

        private static int Mod(int value, int divisor)
        {
            var remainder = value % divisor;
            return remainder < 0 ? remainder + divisor : remainder;
        }

        public static IList<WindowInfo> FilterToMonitor(IList<WindowInfo> windows, Rect monitorBounds)
        {
            var filtered = new List<WindowInfo>();
            if (windows == null)
            {
                return filtered;
            }

            for (var i = 0; i < windows.Count; i++)
            {
                if (WindowFilter.IsOnMonitor(windows[i], monitorBounds))
                {
                    filtered.Add(windows[i]);
                }
            }

            return filtered;
        }
    }
}
