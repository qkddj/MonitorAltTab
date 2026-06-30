using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MonitorAltTab
{
    internal sealed class OverlayForm : Form
    {
        private const int CardWidth = 220;
        private const int CardHeight = 168;
        private const int ThumbHeight = 112;
        private const int Gap = 14;
        private const int PaddingSize = 24;

        private readonly List<IntPtr> thumbnails = new List<IntPtr>();
        private AltTabSession session;
        private int columns;

        public OverlayForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(30, 30, 34);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9.0f);
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= (int)NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        public void ShowSession(AltTabSession nextSession)
        {
            session = nextSession;
            if (session == null || !session.HasSelection)
            {
                HideSession();
                return;
            }

            LayoutForSession();
            if (!Visible)
            {
                Show();
            }

            RegisterThumbnails();
            Invalidate();
        }

        public void HideSession()
        {
            UnregisterThumbnails();
            session = null;
            Hide();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                UnregisterThumbnails();
                Font.Dispose();
            }

            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.Clear(BackColor);

            if (session == null || !session.HasSelection)
            {
                return;
            }

            for (var i = 0; i < session.Windows.Count; i++)
            {
                DrawCard(e.Graphics, i, GetCardBounds(i));
            }
        }

        private void LayoutForSession()
        {
            var monitor = session.MonitorBounds;
            var maxWidth = Math.Max(CardWidth + PaddingSize * 2, monitor.Width - 120);
            columns = Math.Max(1, Math.Min(session.Windows.Count, (maxWidth - PaddingSize * 2 + Gap) / (CardWidth + Gap)));
            var rows = (int)Math.Ceiling((double)session.Windows.Count / columns);
            var width = PaddingSize * 2 + columns * CardWidth + (columns - 1) * Gap;
            var height = PaddingSize * 2 + rows * CardHeight + (rows - 1) * Gap;
            var left = monitor.Left + (monitor.Width - width) / 2;
            var top = monitor.Top + (monitor.Height - height) / 2;
            Bounds = new Rectangle(left, top, width, height);
        }

        private Rectangle GetCardBounds(int index)
        {
            var row = index / columns;
            var column = index % columns;
            return new Rectangle(
                PaddingSize + column * (CardWidth + Gap),
                PaddingSize + row * (CardHeight + Gap),
                CardWidth,
                CardHeight);
        }

        private Rectangle GetThumbnailBounds(Rectangle cardBounds)
        {
            return new Rectangle(cardBounds.Left + 10, cardBounds.Top + 10, cardBounds.Width - 20, ThumbHeight);
        }

        private void DrawCard(Graphics graphics, int index, Rectangle bounds)
        {
            var selected = index == session.SelectedIndex;
            var fill = selected ? Color.FromArgb(72, 98, 132) : Color.FromArgb(48, 50, 56);
            using (var brush = new SolidBrush(fill))
            {
                graphics.FillRectangle(brush, bounds);
            }

            using (var borderPen = new Pen(selected ? Color.FromArgb(84, 170, 255) : Color.FromArgb(72, 74, 82), selected ? 3 : 1))
            {
                graphics.DrawRectangle(borderPen, bounds);
            }

            var thumbBounds = GetThumbnailBounds(bounds);
            using (var thumbBrush = new SolidBrush(Color.FromArgb(18, 18, 20)))
            {
                graphics.FillRectangle(thumbBrush, thumbBounds);
            }

            DrawIconAndTitle(graphics, session.Windows[index], bounds, thumbBounds);
        }

        private void DrawIconAndTitle(Graphics graphics, WindowInfo window, Rectangle cardBounds, Rectangle thumbBounds)
        {
            using (var icon = WindowIconReader.GetIcon(window.Handle))
            {
                var iconBounds = new Rectangle(cardBounds.Left + 12, thumbBounds.Bottom + 14, 24, 24);
                graphics.DrawIcon(icon, iconBounds);
            }

            var titleBounds = new Rectangle(cardBounds.Left + 44, thumbBounds.Bottom + 12, cardBounds.Width - 56, 34);
            using (var textBrush = new SolidBrush(Color.White))
            {
                var format = new StringFormat();
                format.Trimming = StringTrimming.EllipsisCharacter;
                format.FormatFlags = StringFormatFlags.NoWrap;
                graphics.DrawString(window.Title, Font, textBrush, titleBounds, format);
                format.Dispose();
            }
        }

        private void RegisterThumbnails()
        {
            UnregisterThumbnails();
            if (session == null || !session.HasSelection || !IsHandleCreated)
            {
                return;
            }

            for (var i = 0; i < session.Windows.Count; i++)
            {
                IntPtr thumbnail;
                var hr = NativeMethods.DwmRegisterThumbnail(Handle, session.Windows[i].Handle, out thumbnail);
                if (hr == 0 && thumbnail != IntPtr.Zero)
                {
                    thumbnails.Add(thumbnail);
                    UpdateThumbnail(thumbnail, GetThumbnailBounds(GetCardBounds(i)));
                }
                else
                {
                    thumbnails.Add(IntPtr.Zero);
                }
            }
        }

        private void UpdateThumbnail(IntPtr thumbnail, Rectangle bounds)
        {
            if (thumbnail == IntPtr.Zero)
            {
                return;
            }

            var props = new NativeMethods.DWM_THUMBNAIL_PROPERTIES();
            props.dwFlags = NativeMethods.DWM_TNP_RECTDESTINATION
                | NativeMethods.DWM_TNP_VISIBLE
                | NativeMethods.DWM_TNP_OPACITY
                | NativeMethods.DWM_TNP_SOURCECLIENTAREAONLY;
            props.rcDestination = new NativeMethods.RECT
            {
                Left = bounds.Left,
                Top = bounds.Top,
                Right = bounds.Right,
                Bottom = bounds.Bottom
            };
            props.opacity = 255;
            props.fVisible = true;
            props.fSourceClientAreaOnly = true;

            NativeMethods.DwmUpdateThumbnailProperties(thumbnail, ref props);
        }

        private void UnregisterThumbnails()
        {
            for (var i = 0; i < thumbnails.Count; i++)
            {
                if (thumbnails[i] != IntPtr.Zero)
                {
                    NativeMethods.DwmUnregisterThumbnail(thumbnails[i]);
                }
            }

            thumbnails.Clear();
        }
    }
}
