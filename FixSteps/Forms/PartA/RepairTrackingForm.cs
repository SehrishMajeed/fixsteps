using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FixSteps.BLL;
using FixSteps.Controls;
using FixSteps.Forms.Shared;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.Forms.PartA
{
    public sealed class RepairTrackingForm : BaseForm
    {
        private readonly UserSession _user;
        private readonly RepairService _service;
        private readonly DataGridView _grid = Theme.Grid();
        private readonly SearchTextBox _search = new SearchTextBox { Width = 200, Placeholder = "Search job #, customer, IMEI…" };
        private readonly ComboBox _status = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 135, AccessibleName = "Filter by status" };
        private readonly ComboBox _technician = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 135, DisplayMember = "FullName", ValueMember = "UserID", AccessibleName = "Filter by technician" };
        private readonly DateTimePicker _since = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MMM-yyyy", ShowCheckBox = true, Checked = false, Width = 152, AccessibleName = "Received on or after" };
        private readonly MonthCalendar _calendar = new MonthCalendar { MaxSelectionCount = 1, Visible = false };
        private readonly EmptyStatePanel _empty;
        private readonly Button _detailsBtn;

        public RepairTrackingForm(UserSession user)
        {
            _user = user;
            _service = new RepairService(user);
            Text = "Repairs";
            bool canCreate = user.Role != "Technician";

            var primaryNew = canCreate ? Theme.Button("+ New repair", NewRepair, ButtonVariant.Primary) : null;
            var header = Heading("Repair workspace", "Track every device from intake to collection", primaryNew);

            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                Padding = new Padding(Theme.SpaceXL, Theme.SpaceSM, Theme.SpaceXL, Theme.SpaceSM),
                BackColor = Theme.Background,
                WrapContents = false,
                AutoScroll = true
            };
            _status.Items.Add("All statuses");
            _status.Items.AddRange(RepairWorkflow.Statuses);
            _status.SelectedIndex = 0;

            var calToggle = Theme.Button("Calendar", ToggleCalendar, ButtonVariant.Secondary);
            _detailsBtn = Theme.Button("View details", Details, ButtonVariant.Secondary);
            _detailsBtn.Enabled = false;

            toolbar.Controls.Add(_search);
            toolbar.Controls.Add(_status);
            toolbar.Controls.Add(_technician);
            toolbar.Controls.Add(_since);
            toolbar.Controls.Add(calToggle);
            toolbar.Controls.Add(_detailsBtn);
            toolbar.Controls.Add(Theme.Button("Refresh", LoadRecords, ButtonVariant.Secondary));

            _empty = new EmptyStatePanel("No repairs match these filters", "Create a new repair intake or clear the search and status filters.",
                canCreate ? "+ New repair" : null, canCreate ? (Action)NewRepair : null);

            var host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.SpaceXL, 0, Theme.SpaceXL, Theme.SpaceMD) };
            var card = Theme.Card(_grid);
            card.Controls.Add(_empty);
            host.Controls.Add(card);

            _calendar.DateSelected += (s, e) =>
            {
                _since.Checked = true;
                _since.Value = e.Start;
                _calendar.Visible = false;
                LoadRecords();
            };

            var menu = new ContextMenuStrip();
            menu.Items.Add("View details", null, (s, e) => Details());
            menu.Items.Add("Refresh", null, (s, e) => LoadRecords());
            _grid.ContextMenuStrip = menu;

            Shown += (s, e) => Run(() =>
            {
                var technicians = _service.Technicians();
                var all = technicians.NewRow();
                all["UserID"] = 0;
                all["FullName"] = "All technicians";
                technicians.Rows.InsertAt(all, 0);
                _technician.DataSource = technicians;
                LoadRecords();
            });
            _search.SearchChanged += (s, e) => LoadRecords();
            _status.SelectedIndexChanged += (s, e) => LoadRecords();
            _technician.SelectedIndexChanged += (s, e) => LoadRecords();
            _since.ValueChanged += (s, e) => LoadRecords();
            _grid.SelectionChanged += (s, e) => { _detailsBtn.Enabled = _grid.CurrentRow != null; };
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Details(); };
            _grid.CellFormatting += (s, e) =>
            {
                if (_grid.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
                {
                    e.CellStyle.ForeColor = StatusBadge.StatusColor(e.Value.ToString());
                    e.CellStyle.Font = Theme.BoldFont;
                }
            };
            KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.F) { _search.Focus(); e.Handled = true; }
                else if (e.KeyCode == Keys.F5) { LoadRecords(); e.Handled = true; }
            };

            Controls.Add(host);
            Controls.Add(toolbar);
            Controls.Add(header);
            Controls.Add(Notice);
            Controls.Add(_calendar);
        }

        private void ToggleCalendar()
        {
            _calendar.Location = new Point(Math.Max(Theme.SpaceXL, Width - _calendar.Width - Theme.SpaceXL), 128);
            _calendar.Visible = !_calendar.Visible;
            if (_calendar.Visible) _calendar.BringToFront();
        }

        public void NewRepair()
        {
            Run(() =>
            {
                using (var dialog = new RepairJobForm(_user))
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadRecords();
                        Notice.Text = "Created " + dialog.JobNumber;
                    }
            });
        }

        private void LoadRecords()
        {
            Run(() =>
            {
                int technician = _technician.SelectedValue is int ? (int)_technician.SelectedValue : 0;
                var table = _service.Search(_search.Text, _status.SelectedIndex <= 0 ? "" : _status.Text,
                    _since.Checked ? _since.Value : (DateTime?)null, technician == 0 ? (int?)null : technician);
                _grid.DataSource = table;
                foreach (DataGridViewColumn column in _grid.Columns)
                    column.Visible = Array.IndexOf(new[] { "JobNo", "Customer", "Device", "Status", "ExpectedDate", "Technician" }, column.Name) >= 0;
                if (_grid.Columns["JobNo"] != null) _grid.Columns["JobNo"].HeaderText = "Job #";
                if (_grid.Columns["ExpectedDate"] != null)
                {
                    _grid.Columns["ExpectedDate"].HeaderText = "Expected Date";
                    _grid.Columns["ExpectedDate"].DefaultCellStyle.Format = "dd-MMM-yyyy";
                }

                _empty.Visible = table.Rows.Count == 0;
                if (_empty.Visible) _empty.BringToFront();
                _detailsBtn.Enabled = _grid.CurrentRow != null;
                Notice.Text = table.Rows.Count == 0
                    ? "No repairs match these filters. Create an intake or clear the filters."
                    : table.Rows.Count + " repairs · double-click a row for history and actions";
            });
        }

        private void Details()
        {
            Run(() =>
            {
                if (_grid.CurrentRow == null) throw new ValidationException("JobID", "Select a repair first.");
                int id = (int)((DataRowView)_grid.CurrentRow.DataBoundItem)["JobID"];
                using (var dialog = new RepairDetailsForm(_user, _service, id))
                    dialog.ShowDialog(this);
                LoadRecords();
            });
        }
    }

    public sealed class RepairDetailsForm : BaseForm
    {
        private readonly UserSession _user;
        private readonly RepairService _service;
        private readonly int _id;
        private DataRow _job;
        private readonly Label _summary = new Label { Dock = DockStyle.Fill, Padding = new Padding(Theme.SpaceLG), BackColor = Theme.Surface, Font = Theme.BodyFont };
        private readonly StatusBadge _badge = new StatusBadge();
        private readonly ProgressBar _progress = new ProgressBar { Width = 180, Height = 16, Maximum = 100, Style = ProgressBarStyle.Continuous, AccessibleName = "Repair stage progress" };
        private readonly RepairTimeline _timeline = new RepairTimeline();
        private readonly DataGridView _history = Theme.Grid();
        private readonly DataGridView _parts = Theme.Grid();
        private readonly ComboBox _next = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170, AccessibleName = "Next repair status" };
        private readonly TextBox _remarks = new TextBox { Width = 300, MaxLength = 200, BorderStyle = BorderStyle.FixedSingle, AccessibleName = "Status change remarks" };

        public RepairDetailsForm(UserSession user, RepairService service, int id)
        {
            _user = user;
            _service = service;
            _id = id;
            Text = "Repair details";
            Size = new Size(1040, 680);

            var printBtn = Theme.Button("Print intake slip", () => Run(() => RepairSlip.Preview(this, _job)), ButtonVariant.Primary);
            var header = Heading("Repair details", "Progress, intake information, and permanent audit history", printBtn);

            var toolStrip = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden, BackColor = Theme.Surface, Padding = new Padding(Theme.SpaceXL, 4, Theme.SpaceXL, 4) };
            toolStrip.Items.Add(new ToolStripButton("Refresh", null, (s, e) => Run(LoadDetails)));
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(new ToolStripButton("Generate bill", null, (s, e) => Run(() =>
            {
                using (var dlg = new FixSteps.Forms.PartB.SalesBillingForm(_user, _id))
                    dlg.ShowDialog(this);
                LoadDetails();
            })));

            var statusBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 46,
                Padding = new Padding(Theme.SpaceXL, 8, Theme.SpaceXL, 6),
                BackColor = Theme.Surface
            };
            statusBar.Controls.Add(_badge);
            statusBar.Controls.Add(new Label { Text = "Completion:", AutoSize = true, Padding = new Padding(12, 6, 4, 0), ForeColor = Theme.Secondary, Font = Theme.CaptionFont });
            statusBar.Controls.Add(_progress);

            var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 6) };
            var overviewTab = new TabPage("Overview & Summary") { BackColor = Theme.Background, Padding = new Padding(Theme.SpaceMD) };
            overviewTab.Controls.Add(Theme.Card(_summary));

            var historyTab = new TabPage("Status History") { BackColor = Theme.Background, Padding = new Padding(Theme.SpaceMD) };
            historyTab.Controls.Add(Theme.Card(_history));

            var partsTab = new TabPage("Parts & Billing") { BackColor = Theme.Background, Padding = new Padding(Theme.SpaceMD) };
            partsTab.Controls.Add(Theme.Card(_parts));

            tabs.TabPages.Add(overviewTab);
            tabs.TabPages.Add(historyTab);
            tabs.TabPages.Add(partsTab);

            var tabHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.SpaceXL, Theme.SpaceMD, Theme.SpaceXL, Theme.SpaceMD) };
            tabHost.Controls.Add(tabs);

            var updateBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 62,
                BackColor = Theme.Surface,
                Padding = new Padding(Theme.SpaceXL, 12, Theme.SpaceXL, 12)
            };
            updateBar.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawLine(pen, 0, 0, updateBar.Width, 0);
            };
            var updateFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = Color.Transparent };
            updateFlow.Controls.Add(new Label { Text = "Next status:", AutoSize = true, Font = Theme.BoldFont, Padding = new Padding(0, 7, 4, 0) });
            updateFlow.Controls.Add(_next);
            updateFlow.Controls.Add(new Label { Text = "Remarks:", AutoSize = true, Font = Theme.BoldFont, Padding = new Padding(12, 7, 4, 0) });
            updateFlow.Controls.Add(_remarks);
            updateFlow.Controls.Add(Theme.Button("Update status", () => Run(() =>
            {
                if (_next.SelectedItem == null)
                    throw new ValidationException("Status", "This repair is closed; no further transition is available.");
                _service.ChangeStatus(_id, _next.Text, _remarks.Text, (byte[])_job["RowVersion"]);
                _remarks.Clear();
                LoadDetails();
            }), ButtonVariant.Primary));
            updateBar.Controls.Add(updateFlow);

            Controls.Add(tabHost);
            Controls.Add(_timeline);
            Controls.Add(statusBar);
            Controls.Add(toolStrip);
            Controls.Add(header);
            Controls.Add(updateBar);
            Controls.Add(Notice);

            Shown += (s, e) => Run(LoadDetails);
        }

        private void LoadDetails()
        {
            _job = _service.Get(_id);
            Text = _job["JobNo"] + " — FixSteps";
            _badge.Text = _job["Status"].ToString();
            _timeline.Text = _badge.Text;
            _progress.Value = ProgressForStatus(_badge.Text);

            _next.Items.Clear();
            _next.Items.AddRange(RepairWorkflow.Next(_badge.Text));
            if (_next.Items.Count > 0) _next.SelectedIndex = 0;

            _summary.Text =
                "Job Number:  " + _job["JobNo"] + Environment.NewLine +
                "Customer:    " + _job["Customer"] + "  (" + _job["Phone"] + ")" + Environment.NewLine +
                "Device:      " + _job["Device"] + "  |  IMEI: " + _job["IMEI"] + Environment.NewLine +
                "Technician:  " + (_job["Technician"] == DBNull.Value ? "Unassigned" : _job["Technician"].ToString()) + Environment.NewLine + Environment.NewLine +
                "Reported Issue:" + Environment.NewLine + _job["ReportedIssue"] + Environment.NewLine + Environment.NewLine +
                "Estimate:    Rs. " + ((decimal)_job["EstimatedCost"]).ToString("N2") +
                "    |    Advance Paid: Rs. " + ((decimal)_job["AdvancePaid"]).ToString("N2") +
                "    |    Expected Date: " + (_job["ExpectedDate"] is DateTime ? ((DateTime)_job["ExpectedDate"]).ToString("dd-MMM-yyyy") : "—");

            _history.DataSource = _service.History(_id);
            if (_history.Columns["ChangedAt"] != null)
                _history.Columns["ChangedAt"].DefaultCellStyle.Format = "dd-MMM-yyyy HH:mm";

            _parts.DataSource = _service.Parts(_id);

            Notice.Text = "Status history is permanent. Notifications are recorded with each change. Review parts and billing in the tab above.";
        }

        private static int ProgressForStatus(string status)
        {
            if (status == "Received") return 15;
            if (status == "Diagnosing") return 35;
            if (status == "Waiting for Parts") return 50;
            if (status == "In Repair") return 70;
            if (status == "Ready for Pickup") return 90;
            if (status == "Delivered" || status == "Cancelled" || status == "Unrepairable") return 100;
            return 0;
        }
    }
}
