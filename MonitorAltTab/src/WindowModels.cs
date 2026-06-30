using System;

namespace MonitorAltTab
{
    public enum Direction
    {
        Next,
        Previous
    }

    public struct Rect
    {
        private readonly int left;
        private readonly int top;
        private readonly int right;
        private readonly int bottom;

        public Rect(int left, int top, int right, int bottom)
        {
            this.left = left;
            this.top = top;
            this.right = right;
            this.bottom = bottom;
        }

        public int Left
        {
            get { return left; }
        }

        public int Top
        {
            get { return top; }
        }

        public int Right
        {
            get { return right; }
        }

        public int Bottom
        {
            get { return bottom; }
        }

        public int Width
        {
            get { return Math.Max(0, Right - Left); }
        }

        public int Height
        {
            get { return Math.Max(0, Bottom - Top); }
        }

        public bool Intersects(Rect other)
        {
            return Left < other.Right
                && Right > other.Left
                && Top < other.Bottom
                && Bottom > other.Top;
        }

        public int Area
        {
            get { return Width * Height; }
        }

        public int IntersectionArea(Rect other)
        {
            var left = Math.Max(Left, other.Left);
            var top = Math.Max(Top, other.Top);
            var right = Math.Min(Right, other.Right);
            var bottom = Math.Min(Bottom, other.Bottom);
            var width = Math.Max(0, right - left);
            var height = Math.Max(0, bottom - top);
            return width * height;
        }
    }

    public sealed class WindowInfo
    {
        public WindowInfo(IntPtr handle, string title, Rect bounds)
        {
            Handle = handle;
            Title = title ?? string.Empty;
            Bounds = bounds;
        }

        public IntPtr Handle { get; private set; }
        public string Title { get; private set; }
        public Rect Bounds { get; private set; }
    }
}
