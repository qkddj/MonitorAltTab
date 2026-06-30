namespace MonitorAltTab
{
    public static class WindowFilter
    {
        private const double MinimumMonitorOverlapRatio = 0.25;

        public static bool IsOnMonitor(WindowInfo window, Rect monitorBounds)
        {
            if (window == null)
            {
                return false;
            }

            if (window.Bounds.Area <= 0)
            {
                return false;
            }

            var overlapArea = window.Bounds.IntersectionArea(monitorBounds);
            var overlapRatio = (double)overlapArea / window.Bounds.Area;
            return overlapRatio >= MinimumMonitorOverlapRatio;
        }
    }
}
