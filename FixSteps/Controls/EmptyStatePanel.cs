using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FixSteps.Helpers;

namespace FixSteps.Controls
{
    public sealed class EmptyStatePanel : Panel
    {
        private readonly Label _title;
        private readonly Label _subtitle;
        private readonly Button _actionButton;

        public EmptyStatePanel(string title, string subtitle, string actionText = null, Action onAction = null)
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.Surface;
            Visible = false;

            var card = new TableLayoutPanel
            {
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Color.Transparent,
                Padding = new Padding(Theme.SpaceXL)
            };

            var iconBox = new Panel { Size = new Size(48, 48), Margin = new Padding(0, 0, 0, Theme.SpaceMD), Anchor = AnchorStyles.None };
            iconBox.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var bg = new SolidBrush(Theme.PrimarySoft))
                    e.Graphics.FillEllipse(bg, 0, 0, 47, 47);
                using (var pen = new Pen(Theme.Primary, 2f))
                {
                    e.Graphics.DrawEllipse(pen, 15, 15, 13, 13);
                    e.Graphics.DrawLine(pen, 26, 26, 33, 33);
                }
            };

            _title = new Label
            {
                Text = title,
                AutoSize = true,
                Font = Theme.BoldFont,
                ForeColor = Theme.Text,
                Anchor = AnchorStyles.None,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, Theme.SpaceXS)
            };
            _subtitle = new Label
            {
                Text = subtitle,
                AutoSize = true,
                MaximumSize = new Size(380, 0),
                Font = Theme.BodyFont,
                ForeColor = Theme.Secondary,
                Anchor = AnchorStyles.None,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, Theme.SpaceLG)
            };

            card.Controls.Add(iconBox, 0, 0);
            card.Controls.Add(_title, 0, 1);
            card.Controls.Add(_subtitle, 0, 2);

            if (!string.IsNullOrEmpty(actionText) && onAction != null)
            {
                _actionButton = Theme.Button(actionText, onAction, ButtonVariant.Primary);
                _actionButton.Anchor = AnchorStyles.None;
                _actionButton.Margin = new Padding(0);
                card.Controls.Add(_actionButton, 0, 3);
            }

            Controls.Add(card);
            Resize += (s, e) =>
            {
                card.Location = new Point(
                    Math.Max(0, (Width - card.Width) / 2),
                    Math.Max(0, (Height - card.Height) / 2));
            };
        }

        public void SetMessage(string title, string subtitle)
        {
            _title.Text = title;
            _subtitle.Text = subtitle;
        }
    }
}
