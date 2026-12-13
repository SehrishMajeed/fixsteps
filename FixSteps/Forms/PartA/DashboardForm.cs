using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using FixSteps.BLL;
using FixSteps.Controls;
using FixSteps.Forms.Shared;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.Forms.PartA
{
    public sealed class DashboardForm : BaseForm
    {
        private readonly UserSession _user;
        private readonly OverviewService _overview;
        private readonly RepairService _repairs;
        private readonly TableLayoutPanel _cards = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 132,
            ColumnCount = 5,
            Padding = new Padding(Theme.SpaceXL, Theme.SpaceLG, Theme.SpaceMD, Theme.SpaceMD)
        };
        private readonly DataGridView _grid = Theme.Grid();
        private readonly EmptyStatePanel _empty;

        public DashboardForm(UserSession user)
        {
            _user = user;
            _overview = new OverviewService(user);
            _repairs = new RepairService(user);
            Text = "Dashboard";

            for (int i = 0; i < 5; i++)
                _cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

            var refreshBtn = Theme.Button("Refresh", RefreshData, ButtonVariant.Secondary);
            var header = Heading("Shop overview", "Live repair activity and workload across your shop", refreshBtn);

            var sectionBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(Theme.SpaceXL, Theme.SpaceSM, Theme.SpaceXL, 0)
            };
            sectionBar.Controls.Add(new Label
            {
                Text = "RECENT REPAIRS",
                Dock = DockStyle.Left,
                AutoSize = true,
                Font = Theme.SectionFont,
                ForeColor = Theme.Secondary
            });

            _empty = new EmptyStatePanel("No repairs yet", "Start by adding a customer, registering a device, and creating a repair intake.");
            var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.SpaceXL, Theme.SpaceXS, Theme.SpaceXL, Theme.SpaceMD) };
            var card = Theme.Card(_grid);
            card.Controls.Add(_empty);
            gridHost.Controls.Add(card);

            _grid.CellFormatting += (s, e) =>
            {
                if (_grid.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
                {
                    e.CellStyle.ForeColor = StatusBadge.StatusColor(e.Value.ToString());
                    e.CellStyle.Font = Theme.BoldFont;
                }
            };
            _grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && MdiParent is MainMDIForm mdi)
                    mdi.Open(() => new RepairTrackingForm(_user));
            };

            Controls.Add(gridHost);
            Controls.Add(sectionBar);
            Controls.Add(_cards);
            Controls.Add(header);
            Controls.Add(Notice);

            Shown += (s, e) => RefreshData();
            Activated += (s, e) => { if (IsHandleCreated) RefreshData(); };
            KeyDown += (s, e) => { if (e.KeyCode == Keys.F5) { RefreshData(); e.Handled = true; } };
        }

        public void RefreshData()
        {
            Run(() =>
            {
                var row = _overview.Dashboard().Rows[0];
                foreach (Control control in _cards.Controls.Cast<Control>().ToArray())
                    control.Dispose();

                Action openRepairs = () => { if (MdiParent is MainMDIForm mdi) mdi.Open(() => new RepairTrackingForm(_user)); };
                Action openInventory = () => { if (MdiParent is MainMDIForm mdi) mdi.Open(() => new FixSteps.Forms.PartB.InventoryForm(_user)); };

                _cards.Controls.Add(new StatCard("Received today", row["ReceivedToday"].ToString(), "Today's intake", Theme.Primary, openRepairs), 0, 0);
                _cards.Controls.Add(new StatCard("In repair", row["InRepair"].ToString(), "Active bench", Theme.Warning, openRepairs), 1, 0);
                _cards.Controls.Add(new StatCard("Ready for pickup", row["ReadyForPickup"].ToString(), "Awaiting collection", Theme.Success, openRepairs), 2, 0);
                _cards.Controls.Add(new StatCard("Delivered this month", row["DeliveredThisMonth"].ToString(), "Completed & billed", Theme.Success), 3, 0);
                _cards.Controls.Add(new StatCard("Low-stock items", row["LowStock"].ToString(), "At or below reorder", Theme.Secondary, openInventory), 4, 0);

                var repairs = _repairs.Search("", "", null, null);
                var recent = repairs.AsEnumerable().Take(10).ToList();
                _grid.DataSource = recent.Count == 0 ? repairs.Clone() : recent.CopyToDataTable();
                foreach (DataGridViewColumn column in _grid.Columns)
                    column.Visible = Array.IndexOf(new[] { "JobNo", "Customer", "Device", "Status", "ExpectedDate" }, column.Name) >= 0;
                if (_grid.Columns["JobNo"] != null) _grid.Columns["JobNo"].HeaderText = "Job #";
                if (_grid.Columns["ExpectedDate"] != null)
                {
                    _grid.Columns["ExpectedDate"].HeaderText = "Expected Date";
                    _grid.Columns["ExpectedDate"].DefaultCellStyle.Format = "dd-MMM-yyyy";
                }

                _empty.Visible = repairs.Rows.Count == 0;
                if (_empty.Visible) _empty.BringToFront();

                Notice.Text = repairs.Rows.Count == 0
                    ? "No repairs yet. Start with Customers → Devices → Repairs."
                    : "Live SQL Server values · Inventory management and billing are pending Part B.";
            });
        }
    }

    public sealed class NotificationsForm : BaseForm
    {
        private readonly OverviewService _service;
        private readonly ListView _list = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            BorderStyle = BorderStyle.None,
            BackColor = Theme.Surface,
            Font = Theme.BodyFont,
            HeaderStyle = ColumnHeaderStyle.Nonclickable
        };
        private readonly ImageList _icons = new ImageList { ImageSize = new Size(16, 16), ColorDepth = ColorDepth.Depth32Bit };
        private readonly EmptyStatePanel _empty;
        private readonly Button _markReadBtn;

        public NotificationsForm(UserSession user)
        {
            Text = "Notifications";
            _service = new OverviewService(user);

            _icons.Images.Add("unread", CreateDotIcon(Theme.Primary));
            _icons.Images.Add("read", CreateDotIcon(Theme.Border));
            _list.SmallImageList = _icons;
            _list.Columns.Add("Status", 90);
            _list.Columns.Add("Message", 560);
            _list.Columns.Add("Recorded", 170);

            _markReadBtn = Theme.Button("Mark selected read", MarkSelectedRead, ButtonVariant.Primary);
            _markReadBtn.Enabled = false;
            var header = Heading("Notifications", "In-app repair updates recorded automatically on status transitions", _markReadBtn);

            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(Theme.SpaceXL, Theme.SpaceSM, Theme.SpaceXL, Theme.SpaceSM),
                BackColor = Theme.Background
            };
            toolbar.Controls.Add(Theme.Button("Refresh", () => Run(LoadRows), ButtonVariant.Secondary));

            _empty = new EmptyStatePanel("All caught up", "Repair status changes automatically create in-app notifications here.");
            var host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.SpaceXL, 0, Theme.SpaceXL, Theme.SpaceMD) };
            var card = Theme.Card(_list);
            card.Controls.Add(_empty);
            host.Controls.Add(card);

            _list.SelectedIndexChanged += (s, e) => { _markReadBtn.Enabled = _list.SelectedItems.Count > 0; };
            _list.DoubleClick += (s, e) => MarkSelectedRead();

            Controls.Add(host);
            Controls.Add(toolbar);
            Controls.Add(header);
            Controls.Add(Notice);

            Shown += (s, e) => Run(LoadRows);
            KeyDown += (s, e) => { if (e.KeyCode == Keys.F5) { Run(LoadRows); e.Handled = true; } };
        }

        private void MarkSelectedRead()
        {
            Run(() =>
            {
                if (_list.SelectedItems.Count == 0) return;
                int id = (int)_list.SelectedItems[0].Tag;
                _service.MarkRead(id);
                LoadRows();
            });
        }

        private void LoadRows()
        {
            var rows = _service.Notifications();
            _list.BeginUpdate();
            _list.Items.Clear();
            int unreadCount = 0;
            foreach (DataRow row in rows.Rows)
            {
                bool isRead = (bool)row["IsRead"];
                if (!isRead) unreadCount++;
                var item = new ListViewItem(isRead ? "Read" : "Unread", isRead ? "read" : "unread")
                {
                    Tag = (int)row["NotificationID"],
                    ForeColor = isRead ? Theme.Secondary : Theme.Text,
                    Font = isRead ? Theme.BodyFont : Theme.BoldFont
                };
                item.SubItems.Add(row["Message"].ToString());
                var createdAt = row["CreatedAt"] is DateTime dt ? dt.ToString("dd-MMM-yyyy HH:mm") : "—";
                item.SubItems.Add(createdAt);
                _list.Items.Add(item);
            }
            _list.EndUpdate();

            _empty.Visible = rows.Rows.Count == 0;
            if (_empty.Visible) _empty.BringToFront();
            _markReadBtn.Enabled = _list.SelectedItems.Count > 0;
            Notice.Text = rows.Rows.Count == 0
                ? "No notifications yet. A repair status change creates one."
                : rows.Rows.Count + " recorded updates (" + unreadCount + " unread)";
        }

        private static Bitmap CreateDotIcon(Color color)
        {
            var bmp = new Bitmap(16, 16);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var brush = new SolidBrush(color))
                    g.FillEllipse(brush, 4, 4, 8, 8);
            }
            return bmp;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _icons.Dispose();
            base.Dispose(disposing);
        }
    }
}
