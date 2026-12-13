using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FixSteps.Helpers;

namespace FixSteps.Controls
{
    public sealed class StatCard : Panel
    {
        private readonly Color _accent;
        private readonly Label _valueLabel;
        private readonly Label _titleLabel;
        private readonly Label _hintLabel;

        public StatCard(string title, string value, string hint, Color accent, Action onClick = null)
        {
            _accent = accent;
            Dock = DockStyle.Fill;
            BackColor = Theme.Surface;
            Padding = new Padding(Theme.SpaceLG, Theme.SpaceMD, Theme.SpaceLG, Theme.SpaceMD);
            Margin = new Padding(0, 0, Theme.SpaceMD, 0);
            if (onClick != null) Cursor = Cursors.Hand;

            _titleLabel = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 22,
                Font = Theme.CaptionFont,
                ForeColor = Theme.Secondary,
                Padding = new Padding(14, 0, 0, 0)
            };

            _valueLabel = new Label
            {
                Text = value,
                Dock = DockStyle.Fill,
                Font = Theme.MetricFont,
                ForeColor = Theme.Text,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _hintLabel = new Label
            {
                Text = hint,
                Dock = DockStyle.Bottom,
                Height = 20,
                Font = Theme.CaptionFont,
                ForeColor = Theme.Secondary,
                UseMnemonic = false
            };

            Controls.Add(_valueLabel);
            Controls.Add(_titleLabel);
            Controls.Add(_hintLabel);

            Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var border = new Pen(Theme.Border))
                    e.Graphics.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
                using (var dot = new SolidBrush(_accent))
                    e.Graphics.FillEllipse(dot, Theme.SpaceLG, Theme.SpaceMD + 5, 8, 8);
            };

            if (onClick != null)
            {
                EventHandler handler = (s, e) => onClick();
                Click += handler;
                _titleLabel.Click += handler;
                _valueLabel.Click += handler;
                _hintLabel.Click += handler;
            }
        }
    }
}
