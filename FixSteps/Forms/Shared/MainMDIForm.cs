using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using FixSteps.BLL;
using FixSteps.Forms.PartA;
using FixSteps.Forms.PartB;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.Forms.Shared
{
    public sealed class MainMDIForm : BaseForm
    {
        private readonly UserSession _user;
        private readonly OverviewService _overview;
        private readonly Timer _notifications = new Timer { Interval = 30000 };
        private readonly ToolStripStatusLabel _notificationLabel = new ToolStripStatusLabel("Notifications: checking…");
        private readonly ToolStripStatusLabel _latest = new ToolStripStatusLabel { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
        private readonly Dictionary<Type, NavItem> _navItems = new Dictionary<Type, NavItem>();
        private NavItem _notificationsNav;
        private int _latestId;
        private int _unreadCount;

        public MainMDIForm(UserSession user)
        {
            _user = user;
            _overview = new OverviewService(user);
            Text = "FixSteps — From broken to fixed.";
            IsMdiContainer = true;
            Size = new Size(1380, 880);
            MinimumSize = new Size(1120, 720);
            StartPosition = FormStartPosition.CenterScreen;

            var menu = new MenuStrip { BackColor = Theme.Surface, ForeColor = Theme.Text };
            var file = new ToolStripMenuItem("&File");
            file.DropDownItems.Add("Sign &out", null, (s, e) => Close());
            file.DropDownItems.Add("E&xit", null, (s, e) => Application.Exit());
            menu.Items.Add(file);

            var navigate = new ToolStripMenuItem("&Navigate");
            navigate.DropDownItems.Add("Overview", null, (s, e) => Open(() => new DashboardForm(_user)));
            navigate.DropDownItems.Add("Customers", null, (s, e) => Open(() => new CustomerListForm(_user)));
            navigate.DropDownItems.Add("Devices", null, (s, e) => Open(() => new DeviceListForm(_user)));
            navigate.DropDownItems.Add("Repairs", null, (s, e) => Open(() => new RepairTrackingForm(_user)));
            navigate.DropDownItems.Add("Notifications", null, (s, e) => Open(() => new NotificationsForm(_user)));
            if (_user.Role != "Technician")
            {
                navigate.DropDownItems.Add(new ToolStripSeparator());
                navigate.DropDownItems.Add("New Repair Intake\tCtrl+N", null, (s, e) => Open(() => new RepairTrackingForm(_user)).NewRepair());
            }
            menu.Items.Add(navigate);

            var window = new ToolStripMenuItem("&Window");
            window.DropDownItems.Add("Cascade", null, (s, e) => LayoutMdi(MdiLayout.Cascade));
            window.DropDownItems.Add("Tile horizontally", null, (s, e) => LayoutMdi(MdiLayout.TileHorizontal));
            menu.MdiWindowListItem = window;
            menu.Items.Add(window);
            MainMenuStrip = menu;

            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 224,
                BackColor = Theme.Surface,
                Padding = new Padding(Theme.SpaceMD, Theme.SpaceLG, Theme.SpaceMD, Theme.SpaceMD)
            };
            sidebar.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawLine(pen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
            };

            var brand = new Panel { Dock = DockStyle.Top, Height = 56, Margin = new Padding(0, 0, 0, Theme.SpaceMD) };
            brand.Paint += (s, e) =>
            {
                Theme.DrawLogoSymbol(e.Graphics, new Rectangle(4, 6, 32, 32));
                TextRenderer.DrawText(e.Graphics, "FixSteps", new Font("Segoe UI", 13.5f, FontStyle.Bold),
                    new Point(44, 4), Theme.Text);
                TextRenderer.DrawText(e.Graphics, "Repair Desk", Theme.CaptionFont,
                    new Point(45, 25), Theme.Secondary);
            };

            var navList = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, Theme.SpaceSM, 0, 0),
                BackColor = Color.Transparent
            };

            _navItems[typeof(DashboardForm)] = AddNav(navList, "Overview", NavIcon.Overview, () => Open(() => new DashboardForm(_user)));
            _navItems[typeof(CustomerListForm)] = AddNav(navList, "Customers", NavIcon.Customers, () => Open(() => new CustomerListForm(_user)));
            _navItems[typeof(DeviceListForm)] = AddNav(navList, "Devices", NavIcon.Devices, () => Open(() => new DeviceListForm(_user)));
            _navItems[typeof(RepairTrackingForm)] = AddNav(navList, "Repairs", NavIcon.Repairs, () => Open(() => new RepairTrackingForm(_user)));
            _notificationsNav = AddNav(navList, "Notifications", NavIcon.Notifications, () => Open(() => new NotificationsForm(_user)));
            _navItems[typeof(NotificationsForm)] = _notificationsNav;

            var partBHeader = new Label
            {
                Text = "OPERATIONS",
                Width = 196,
                Height = 36,
                Padding = new Padding(8, 16, 0, 0),
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Theme.Secondary
            };
            navList.Controls.Add(partBHeader);

            _navItems[typeof(InventoryForm)] = AddNav(navList, "Inventory", NavIcon.Inventory, () => Open(() => new InventoryForm(_user)));
            _navItems[typeof(SalesBillingForm)] = AddNav(navList, "Sales & billing", NavIcon.Billing, () => Open(() => new SalesBillingForm(_user)));
            _navItems[typeof(ReportsForm)] = AddNav(navList, "Reports", NavIcon.Reports, () => Open(() => new ReportsForm(_user)));

            var userCard = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 84,
                BackColor = Theme.Background,
                Padding = new Padding(10, 8, 10, 8)
            };
            userCard.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, userCard.Width - 1, userCard.Height - 1);
            };
            var userLabel = new Label
            {
                Text = user.FullName,
                Dock = DockStyle.Top,
                Height = 20,
                Font = Theme.BoldFont,
                ForeColor = Theme.Text,
                AutoEllipsis = true
            };
            var roleLabel = new Label
            {
                Text = user.Role + " · Active",
                Dock = DockStyle.Top,
                Height = 18,
                Font = Theme.CaptionFont,
                ForeColor = Theme.Secondary
            };
            var signOutBtn = Theme.Button("Sign out", () => Close(), ButtonVariant.Ghost);
            signOutBtn.Dock = DockStyle.Bottom;
            signOutBtn.Height = 26;
            signOutBtn.TextAlign = ContentAlignment.MiddleLeft;
            signOutBtn.Padding = new Padding(0);

            userCard.Controls.Add(signOutBtn);
            userCard.Controls.Add(roleLabel);
            userCard.Controls.Add(userLabel);

            sidebar.Controls.Add(navList);
            sidebar.Controls.Add(brand);
            sidebar.Controls.Add(userCard);

            var status = new StatusStrip { BackColor = Theme.Surface, SizingGrip = false };
            status.Items.Add(new ToolStripStatusLabel(user.FullName + " (" + user.Role + ")"));
            status.Items.Add(new ToolStripSeparator());
            status.Items.Add(_notificationLabel);
            status.Items.Add(new ToolStripSeparator());
            status.Items.Add(_latest);
            status.Items.Add(new ToolStripStatusLabel("Ctrl+N New Repair  ·  F5 Refresh") { ForeColor = Theme.Secondary });

            Controls.Add(sidebar);
            Controls.Add(menu);
            Controls.Add(status);

            MdiChildActivate += (s, e) => SyncActiveNav();
            _notifications.Tick += (s, e) => RefreshNotifications();
            Shown += (s, e) =>
            {
                Open(() => new DashboardForm(_user));
                RefreshNotifications();
                _notifications.Start();
            };
            KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.N && _user.Role != "Technician")
                {
                    Open(() => new RepairTrackingForm(_user)).NewRepair();
                    e.Handled = true;
                }
            };
        }

        private NavItem AddNav(FlowLayoutPanel panel, string title, NavIcon icon, Action action, bool muted = false)
        {
            var item = new NavItem(title, icon, action, muted);
            panel.Controls.Add(item);
            return item;
        }

        private void SyncActiveNav()
        {
            var active = ActiveMdiChild;
            foreach (var pair in _navItems)
                pair.Value.SetActive(active != null && pair.Key == active.GetType());
        }

        public T Open<T>(Func<T> create) where T : Form
        {
            var existing = MdiChildren.OfType<T>().FirstOrDefault();
            if (existing != null)
            {
                existing.Activate();
                SyncActiveNav();
                return existing;
            }
            var form = create();
            form.MdiParent = this;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
            SyncActiveNav();
            return form;
        }

        private async void RefreshNotifications()
        {
            if (!_notifications.Enabled && !Visible) return;
            _notifications.Stop();
            try
            {
                var table = await System.Threading.Tasks.Task.Run(() => _overview.Notifications());
                if (IsDisposed) return;
                var unread = table.AsEnumerable().Where(row => !(bool)row["IsRead"]).ToList();
                _unreadCount = unread.Count;
                _notificationLabel.Text = "Notifications: " + _unreadCount + " unread";
                _notificationsNav.SetBadge(_unreadCount);
                if (unread.Count > 0)
                {
                    var latest = unread.OrderByDescending(row => (int)row["NotificationID"]).First();
                    if ((int)latest["NotificationID"] > _latestId)
                    {
                        _latestId = (int)latest["NotificationID"];
                        _latest.Text = latest["Message"].ToString();
                    }
                }
                else
                {
                    _latest.Text = "All caught up";
                }
            }
            catch (Exception error)
            {
                if (!IsDisposed) _notificationLabel.Text = Errors.Friendly(error);
            }
            finally
            {
                if (!IsDisposed) _notifications.Start();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _notifications.Dispose();
            base.Dispose(disposing);
        }

        private enum NavIcon
        {
            Overview,
            Customers,
            Devices,
            Repairs,
            Notifications,
            Inventory,
            Billing,
            Reports
        }

        private sealed class NavItem : Control
        {
            private readonly NavIcon _icon;
            private readonly bool _muted;
            private bool _active;
            private bool _hovered;
            private int _badge;

            public NavItem(string text, NavIcon icon, Action action, bool muted)
            {
                Text = text;
                _icon = icon;
                _muted = muted;
                Width = 198;
                Height = 36;
                Margin = new Padding(0, 0, 0, 4);
                Cursor = Cursors.Hand;
                DoubleBuffered = true;
                BackColor = Theme.Surface;
                AccessibleName = text;
                AccessibleRole = AccessibleRole.PushButton;
                TabStop = true;
                Click += (s, e) => action();
                KeyDown += (s, e) =>
                {
                    if (e.KeyCode != Keys.Enter && e.KeyCode != Keys.Space) return;
                    action();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                };
                MouseEnter += (s, e) => { _hovered = true; Invalidate(); };
                MouseLeave += (s, e) => { _hovered = false; Invalidate(); };
            }

            public void SetActive(bool active)
            {
                if (_active == active) return;
                _active = active;
                Invalidate();
            }

            public void SetBadge(int count)
            {
                if (_badge == count) return;
                _badge = count;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, Width - 1, Height - 1);
                if (_active)
                {
                    using (var path = Theme.RoundedRect(rect, 6))
                    using (var bg = new SolidBrush(Theme.PrimarySoft))
                        e.Graphics.FillPath(bg, path);
                    using (var bar = new SolidBrush(Theme.Primary))
                        e.Graphics.FillRectangle(bar, 0, 6, 3, Height - 12);
                }
                else if (_hovered)
                {
                    using (var path = Theme.RoundedRect(rect, 6))
                    using (var bg = new SolidBrush(Theme.RowHover))
                        e.Graphics.FillPath(bg, path);
                }

                var iconColor = _active ? Theme.Primary : (_muted ? Color.FromArgb(148, 163, 184) : Theme.Secondary);
                var textColor = _active ? Theme.Primary : (_muted ? Theme.Secondary : Theme.Text);
                DrawIcon(e.Graphics, _icon, new Rectangle(12, 10, 16, 16), iconColor);

                var font = _active ? Theme.BoldFont : Theme.BodyFont;
                TextRenderer.DrawText(e.Graphics, Text, font, new Rectangle(36, 0, Width - 66, Height), textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                if (_badge > 0)
                {
                    string badgeText = _badge > 99 ? "99+" : _badge.ToString();
                    var badgeRect = new Rectangle(Width - 32, 9, 24, 18);
                    using (var path = Theme.RoundedRect(badgeRect, 9))
                    using (var bg = new SolidBrush(Theme.Primary))
                        e.Graphics.FillPath(bg, path);
                    TextRenderer.DrawText(e.Graphics, badgeText, new Font("Segoe UI", 7.5f, FontStyle.Bold), badgeRect, Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                if (Focused) ControlPaint.DrawFocusRectangle(e.Graphics, new Rectangle(4, 3, Width - 8, Height - 6));
            }

            private static void DrawIcon(Graphics g, NavIcon icon, Rectangle r, Color color)
            {
                using (var pen = new Pen(color, 1.5f))
                {
                    if (icon == NavIcon.Overview)
                    {
                        g.DrawRectangle(pen, r.X + 1, r.Y + 1, 6, 6);
                        g.DrawRectangle(pen, r.X + 9, r.Y + 1, 6, 6);
                        g.DrawRectangle(pen, r.X + 1, r.Y + 9, 6, 6);
                        g.DrawRectangle(pen, r.X + 9, r.Y + 9, 6, 6);
                    }
                    else if (icon == NavIcon.Customers)
                    {
                        g.DrawEllipse(pen, r.X + 5, r.Y + 1, 6, 6);
                        g.DrawArc(pen, r.X + 2, r.Y + 9, 12, 8, 180, 180);
                    }
                    else if (icon == NavIcon.Devices)
                    {
                        g.DrawRectangle(pen, r.X + 4, r.Y + 1, 8, 14);
                        g.DrawLine(pen, r.X + 7, r.Y + 12, r.X + 9, r.Y + 12);
                    }
                    else if (icon == NavIcon.Repairs)
                    {
                        g.DrawLine(pen, r.X + 2, r.Y + 14, r.X + 12, r.Y + 4);
                        g.DrawEllipse(pen, r.X + 10, r.Y + 1, 5, 5);
                    }
                    else if (icon == NavIcon.Notifications)
                    {
                        g.DrawArc(pen, r.X + 3, r.Y + 2, 10, 10, 180, 180);
                        g.DrawLine(pen, r.X + 2, r.Y + 12, r.X + 14, r.Y + 12);
                        g.DrawLine(pen, r.X + 7, r.Y + 14, r.X + 9, r.Y + 14);
                    }
                    else if (icon == NavIcon.Inventory)
                    {
                        g.DrawRectangle(pen, r.X + 2, r.Y + 4, 12, 10);
                        g.DrawLine(pen, r.X + 2, r.Y + 7, r.X + 14, r.Y + 7);
                        g.DrawLine(pen, r.X + 6, r.Y + 10, r.X + 10, r.Y + 10);
                    }
                    else if (icon == NavIcon.Billing)
                    {
                        g.DrawRectangle(pen, r.X + 3, r.Y + 1, 10, 14);
                        g.DrawLine(pen, r.X + 5, r.Y + 6, r.X + 11, r.Y + 6);
                        g.DrawLine(pen, r.X + 5, r.Y + 9, r.X + 11, r.Y + 9);
                        g.DrawLine(pen, r.X + 5, r.Y + 12, r.X + 9, r.Y + 12);
                    }
                    else if (icon == NavIcon.Reports)
                    {
                        g.DrawLine(pen, r.X + 2, r.Y + 14, r.X + 14, r.Y + 14);
                        g.DrawRectangle(pen, r.X + 4, r.Y + 9, 2, 5);
                        g.DrawRectangle(pen, r.X + 8, r.Y + 6, 2, 8);
                        g.DrawRectangle(pen, r.X + 12, r.Y + 3, 2, 11);
                    }
                    else
                    {
                        g.DrawRectangle(pen, r.X + 2, r.Y + 2, 12, 12);
                        g.DrawLine(pen, r.X + 5, r.Y + 8, r.X + 11, r.Y + 8);
                    }
                }
            }
        }
    }
}
