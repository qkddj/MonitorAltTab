using System;
using System.Collections.Generic;

namespace MonitorAltTab
{
    internal sealed class AltTabController
    {
        private readonly WindowEnumerator windowEnumerator;

        public AltTabController(WindowEnumerator windowEnumerator)
        {
            if (windowEnumerator == null)
            {
                throw new ArgumentNullException("windowEnumerator");
            }

            this.windowEnumerator = windowEnumerator;
        }

        public bool SwitchWindow(Direction direction)
        {
            var steps = direction == Direction.Previous ? -1 : 1;
            return SwitchWindowSteps(steps);
        }

        public bool SwitchWindowSteps(int steps)
        {
            var foreground = windowEnumerator.GetForegroundWindow();
            var monitorBounds = windowEnumerator.GetCurrentMonitorBounds(foreground);
            var windows = windowEnumerator.GetWindows();
            var plan = SwitchPlanner.Plan(windows, monitorBounds, foreground, steps);

            if (!plan.HasTarget)
            {
                return plan.SuppressDefault;
            }

            for (var i = 0; i < windows.Count; i++)
            {
                if (windows[i].Handle == plan.TargetHandle)
                {
                    windowEnumerator.Activate(windows[i]);
                    return plan.SuppressDefault;
                }
            }

            return plan.SuppressDefault;
        }

        public AltTabSession BeginSession(Direction direction)
        {
            var foreground = windowEnumerator.GetForegroundWindow();
            var monitorBounds = windowEnumerator.GetCurrentMonitorBounds(foreground);
            var windows = windowEnumerator.GetWindows();
            return AltTabSession.Start(windows, monitorBounds, foreground, direction);
        }

        public bool ActivateWindow(WindowInfo window)
        {
            return windowEnumerator.Activate(window);
        }
    }
}
