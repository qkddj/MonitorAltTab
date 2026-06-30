namespace MonitorAltTab
{
    public static class WindowBoundsSelector
    {
        public static Rect Select(Rect currentBounds, Rect restoreBounds, bool minimized)
        {
            if (minimized && restoreBounds.Width > 0 && restoreBounds.Height > 0)
            {
                return restoreBounds;
            }

            return currentBounds;
        }
    }
}
