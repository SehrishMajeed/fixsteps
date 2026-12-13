using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace FixSteps.Helpers
{
    public enum ButtonVariant
    {
        Primary,
        Secondary,
        Danger,
        Ghost
    }

    public static class Theme
    {
        // Design System Palette (Linear / Stripe / Fluent 2 inspired)
        public static readonly Color Background = ColorTranslator.FromHtml("#F8FAFC");
        public static readonly Color Surface = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color Primary = ColorTranslator.FromHtml("#2563EB");
        public static readonly Color PrimaryHover = ColorTranslator.FromHtml("#1D4ED8");
        public static readonly Color PrimarySoft = ColorTranslator.FromHtml("#EFF6FF");
        public static readonly Color Text = ColorTranslator.FromHtml("#18181B");
        public static readonly Color Secondary = ColorTranslator.FromHtml("#64748B");
        public static readonly Color Border = ColorTranslator.FromHtml("#E4E4E7");
        public static readonly Color RowHover = ColorTranslator.FromHtml("#F1F5F9");
        public static readonly Color Success = ColorTranslator.FromHtml("#16A34A");
        public static readonly Color Warning = ColorTranslator.FromHtml("#D97706");
        public static readonly Color Error = ColorTranslator.FromHtml("#DC2626");

        // Spacing scale: 4, 8, 12, 16, 24, 32
        public const int SpaceXS = 4;
        public const int SpaceSM = 8;
        public const int SpaceMD = 12;
        public const int SpaceLG = 16;
        public const int SpaceXL = 24;
        public const int Space2XL = 32;

        // Typography
        public static readonly Font BodyFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Segoe UI", 16f, FontStyle.Bold);
        public static readonly Font SectionFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font CaptionFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        public static readonly Font MetricFont = new Font("Segoe UI", 24f, FontStyle.Bold);

        private static Icon _appIcon;

        public static Icon AppIcon
        {
            get
            {
                if (_appIcon == null)
                {
                    try { _appIcon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location); }
                    catch { _appIcon = SystemIcons.Application; }
                }
                return _appIcon;
            }
        }

        public static Button Button(string text, Action action, bool primary = false)
        {
            return Button(text, action, primary ? ButtonVariant.Primary : ButtonVariant.Secondary);
        }

        public static Button Button(string text, Action action, ButtonVariant variant)
        {
            Color back = Surface;
            Color fore = Text;
            Color border = Border;
            Color hover = RowHover;

            if (variant == ButtonVariant.Primary)
            {
                back = Primary;
                fore = Color.White;
                border = Primary;
                hover = PrimaryHover;
            }
            else if (variant == ButtonVariant.Danger)
            {
                back = Surface;
                fore = Error;
                border = Color.FromArgb(254, 202, 202);
                hover = Color.FromArgb(254, 242, 242);
            }
            else if (variant == ButtonVariant.Ghost)
            {
                back = Color.Transparent;
                fore = Secondary;
                border = Color.Transparent;
                hover = RowHover;
            }

            var button = new Button
            {
                Text = text,
                AutoSize = true,
                Height = 34,
                MinimumSize = new Size(88, 34),
                Padding = new Padding(12, 2, 12, 2),
                FlatStyle = FlatStyle.Flat,
                Font = variant == ButtonVariant.Primary ? BoldFont : BodyFont,
                BackColor = back,
                ForeColor = fore,
                Margin = new Padding(0, 0, SpaceSM, 0),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = variant == ButtonVariant.Ghost ? 0 : 1;
            if (variant != ButtonVariant.Ghost) button.FlatAppearance.BorderColor = border;
            button.FlatAppearance.MouseOverBackColor = hover;
            button.FlatAppearance.MouseDownBackColor = variant == ButtonVariant.Primary ? PrimaryHover : Border;
            if (variant == ButtonVariant.Primary)
            {
                button.EnabledChanged += (s, e) =>
                {
                    button.BackColor = button.Enabled ? Primary : Border;
                    button.ForeColor = button.Enabled ? Color.White : Secondary;
                    button.FlatAppearance.BorderColor = button.Enabled ? Primary : Border;
                };
            }
            button.Click += (s, e) => action();
            return button;
        }

        public static DataGridView Grid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Surface,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Border,
                AutoGenerateColumns = true,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
            };

            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Background,
                ForeColor = Secondary,
                Font = SectionFont,
                Padding = new Padding(10, 4, 10, 4),
                SelectionBackColor = Background,
                SelectionForeColor = Secondary
            };
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = BodyFont,
                ForeColor = Text,
                BackColor = Surface,
                SelectionBackColor = PrimarySoft,
                SelectionForeColor = Text,
                Padding = new Padding(10, 4, 10, 4),
                NullValue = "—"
            };
            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                Font = BodyFont,
                ForeColor = Text,
                BackColor = Color.FromArgb(252, 253, 255),
                SelectionBackColor = PrimarySoft,
                SelectionForeColor = Text,
                Padding = new Padding(10, 4, 10, 4),
                NullValue = "—"
            };
            grid.RowTemplate.Height = 42;
            return grid;
        }

        public static Panel Card(Control content, Padding? padding = null)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Surface,
                Padding = padding ?? new Padding(1)
            };
            panel.Paint += (s, e) =>
            {
                using (var pen = new Pen(Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };
            if (content != null) panel.Controls.Add(content);
            return panel;
        }

        public static Panel PageHeader(string title, string subtitle, Control primaryAction = null)
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Surface,
                Padding = new Padding(SpaceXL, SpaceMD, SpaceXL, SpaceMD)
            };
            header.Paint += (s, e) =>
            {
                using (var pen = new Pen(Border))
                    e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };

            var textPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            var sub = new Label
            {
                Text = subtitle ?? "",
                UseMnemonic = false,
                Dock = DockStyle.Top,
                Height = 22,
                Font = BodyFont,
                ForeColor = Secondary,
                AutoEllipsis = true
            };
            var heading = new Label
            {
                Text = title ?? "",
                UseMnemonic = false,
                Dock = DockStyle.Top,
                Height = 30,
                Font = TitleFont,
                ForeColor = Text,
                AutoEllipsis = true
            };
            textPanel.Controls.Add(sub);
            textPanel.Controls.Add(heading);
            header.Controls.Add(textPanel);

            if (primaryAction != null)
            {
                var right = new FlowLayoutPanel
                {
                    Dock = DockStyle.Right,
                    AutoSize = true,
                    FlowDirection = FlowDirection.RightToLeft,
                    WrapContents = false,
                    Padding = new Padding(0, 8, 0, 0),
                    BackColor = Color.Transparent
                };
                primaryAction.Margin = new Padding(0);
                right.Controls.Add(primaryAction);
                header.Controls.Add(right);
            }

            return header;
        }

        public static void DrawLogoSymbol(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int radius = Math.Max(4, bounds.Width / 4);
            using (var path = RoundedRect(bounds, radius))
            using (var brush = new SolidBrush(Primary))
                g.FillPath(brush, path);

            float unit = bounds.Width / 16f;
            using (var white = new SolidBrush(Color.White))
            {
                g.FillRectangle(white, bounds.X + 3.5f * unit, bounds.Y + 9.5f * unit, 2.5f * unit, 3f * unit);
                g.FillRectangle(white, bounds.X + 6.75f * unit, bounds.Y + 7f * unit, 2.5f * unit, 5.5f * unit);
                g.FillRectangle(white, bounds.X + 10f * unit, bounds.Y + 4f * unit, 2.5f * unit, 8.5f * unit);
            }
        }

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
