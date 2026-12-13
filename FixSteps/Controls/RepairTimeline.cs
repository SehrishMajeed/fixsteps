using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FixSteps.Helpers;

namespace FixSteps.Controls
{
    public sealed class RepairTimeline : Control
    {
        private static readonly string[] Steps =
        {
            "Received",
            "Diagnosing",
            "Waiting for Parts",
            "In Repair",
            "Ready for Pickup",
            "Delivered"
        };

        public RepairTimeline()
        {
            DoubleBuffered = true;
            Height = 88;
            Dock = DockStyle.Top;
            BackColor = Theme.Surface;
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            AccessibleName = "Repair progress: " + Text;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var border = new Pen(Theme.Border))
                e.Graphics.DrawLine(border, 0, Height - 1, Width, Height - 1);

            int active = Array.IndexOf(Steps, Text);
            if (active < 0)
            {
                var statusColor = StatusBadge.StatusColor(Text);
                var pill = new Rectangle(24, 24, 240, 36);
                using (var path = Theme.RoundedRect(pill, 8))
                using (var bg = new SolidBrush(Color.FromArgb(20, statusColor)))
                using (var pen = new Pen(Color.FromArgb(70, statusColor)))
                {
                    e.Graphics.FillPath(bg, path);
                    e.Graphics.DrawPath(pen, path);
                }
                TextRenderer.DrawText(e.Graphics, "Closed: " + Text, Theme.BoldFont, pill, statusColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            float margin = 32f;
            float width = (Width - margin * 2f) / Steps.Length;
            float cy = 28f;

            for (int i = 0; i < Steps.Length; i++)
            {
                float x = margin + width * (i + 0.5f);
                if (i > 0)
                {
                    var lineColor = i <= active ? Theme.Primary : Theme.Border;
                    using (var pen = new Pen(lineColor, 2.5f))
                        e.Graphics.DrawLine(pen, x - width + 11, cy, x - 11, cy);
                }
            }

            for (int i = 0; i < Steps.Length; i++)
            {
                float x = margin + width * (i + 0.5f);
                bool completed = i < active;
                bool current = i == active;

                if (completed)
                {
                    using (var fill = new SolidBrush(Theme.Primary))
                        e.Graphics.FillEllipse(fill, x - 10, cy - 10, 20, 20);
                    using (var checkPen = new Pen(Color.White, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    {
                        e.Graphics.DrawLines(checkPen, new[]
                        {
                            new PointF(x - 4.5f, cy),
                            new PointF(x - 1f, cy + 3.5f),
                            new PointF(x + 4.5f, cy - 3.5f)
                        });
                    }
                }
                else if (current)
                {
                    using (var halo = new SolidBrush(Theme.PrimarySoft))
                        e.Graphics.FillEllipse(halo, x - 13, cy - 13, 26, 26);
                    using (var fill = new SolidBrush(Theme.Primary))
                        e.Graphics.FillEllipse(fill, x - 8, cy - 8, 16, 16);
                    using (var core = new SolidBrush(Color.White))
                        e.Graphics.FillEllipse(core, x - 3, cy - 3, 6, 6);
                }
                else
                {
                    using (var fill = new SolidBrush(Theme.Surface))
                    using (var ring = new Pen(Theme.Border, 2f))
                    {
                        e.Graphics.FillEllipse(fill, x - 9, cy - 9, 18, 18);
                        e.Graphics.DrawEllipse(ring, x - 9, cy - 9, 18, 18);
                    }
                }

                var labelColor = current ? Theme.Primary : (completed ? Theme.Text : Theme.Secondary);
                var labelFont = current ? Theme.BoldFont : Theme.CaptionFont;
                var labelRect = new Rectangle((int)(x - width / 2f), 46, (int)width, 36);
                TextRenderer.DrawText(e.Graphics, Steps[i], labelFont, labelRect, labelColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak);
            }
        }
    }
}
