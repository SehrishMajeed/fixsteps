using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FixSteps.Helpers;

namespace FixSteps.Controls
{
    public sealed class StatusBadge : Control
    {
        public StatusBadge()
        {
            DoubleBuffered = true;
            Height = 28;
            Width = 156;
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            AccessibleName = "Repair status: " + Text;
            Invalidate();
        }

        public static Color StatusColor(string status)
        {
            if (status == "Delivered" || status == "Ready for Pickup") return Theme.Success;
            if (status == "Waiting for Parts") return Theme.Warning;
            if (status == "Cancelled" || status == "Unrepairable") return Theme.Error;
            return Theme.Primary;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var color = StatusColor(Text);
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = Theme.RoundedRect(rect, 13))
            using (var fill = new SolidBrush(Color.FromArgb(22, color)))
            using (var border = new Pen(Color.FromArgb(65, color)))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(border, path);
            }

            using (var dot = new SolidBrush(color))
                e.Graphics.FillEllipse(dot, 12, (Height - 7) / 2f, 7, 7);

            var textRect = new Rectangle(24, 0, Width - 30, Height);
            TextRenderer.DrawText(e.Graphics, Text, Font, textRect, color,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
