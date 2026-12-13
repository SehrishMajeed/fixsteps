using System;
using System.Drawing;
using System.Windows.Forms;
using FixSteps.Helpers;

namespace FixSteps.Forms.Shared
{
    public class BaseForm : Form
    {
        protected readonly Label Notice = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 32,
            Padding = new Padding(Theme.SpaceXL, 6, Theme.SpaceXL, 6),
            ForeColor = Theme.Secondary,
            BackColor = Theme.Surface,
            Font = Theme.CaptionFont,
            Text = "Ready"
        };

        public BaseForm()
        {
            Font = Theme.BodyFont;
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            Icon = Theme.AppIcon;
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(760, 520);
            Size = new Size(1040, 680);
            AutoScaleMode = AutoScaleMode.Dpi;
            KeyPreview = true;
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape && Modal) Close(); };
            Notice.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawLine(pen, 0, 0, Notice.Width, 0);
            };
        }

        protected void Run(Action action)
        {
            try { action(); }
            catch (Exception error)
            {
                Notice.Text = Errors.Friendly(error);
                MessageBox.Show(this, Notice.Text, "FixSteps", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected Panel Heading(string text, string subtitle, Control primaryAction = null)
        {
            return Theme.PageHeader(text, subtitle, primaryAction);
        }
    }
}
