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
    public sealed class DeviceListForm : BaseForm
    {
        private readonly UserSession _user;
        private readonly DeviceService _service;
        private readonly DataGridView _grid = Theme.Grid();
        private readonly SearchTextBox _search = new SearchTextBox { Placeholder = "Search devices by IMEI, brand, model, or owner…" };
        private readonly EmptyStatePanel _empty;
        private readonly Button _editBtn;
        private readonly Button _deleteBtn;

        public DeviceListForm(UserSession user)
        {
            _user = user;
            _service = new DeviceService(user);
            Text = "Devices";
            bool canWrite = user.Role != "Technician";

            var primaryAdd = canWrite ? Theme.Button("+ Register device", () => Edit(false), ButtonVariant.Primary) : null;
            var header = Heading("Devices", "Verified 15-digit IMEIs and customer ownership", primaryAdd);

            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                Padding = new Padding(Theme.SpaceXL, Theme.SpaceSM, Theme.SpaceXL, Theme.SpaceSM),
                BackColor = Theme.Background
            };
            toolbar.Controls.Add(_search);
            if (canWrite)
            {
                _editBtn = Theme.Button("Edit", () => Edit(true), ButtonVariant.Secondary);
                _deleteBtn = Theme.Button("Delete", Delete, ButtonVariant.Danger);
                _editBtn.Enabled = false;
                _deleteBtn.Enabled = false;
                toolbar.Controls.Add(_editBtn);
                toolbar.Controls.Add(_deleteBtn);
            }
            toolbar.Controls.Add(Theme.Button("Refresh", LoadRecords, ButtonVariant.Secondary));

            _empty = new EmptyStatePanel("No devices found", "Register a customer's mobile device with a valid 15-digit IMEI.",
                canWrite ? "+ Register device" : null, canWrite ? (Action)(() => Edit(false)) : null);

            var host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.SpaceXL, 0, Theme.SpaceXL, Theme.SpaceMD) };
            var card = Theme.Card(_grid);
            card.Controls.Add(_empty);
            host.Controls.Add(card);

            if (canWrite)
            {
                var menu = new ContextMenuStrip();
                menu.Items.Add("Edit device", null, (s, e) => Edit(true));
                menu.Items.Add("Delete device", null, (s, e) => Delete());
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add("Refresh", null, (s, e) => LoadRecords());
                _grid.ContextMenuStrip = menu;
                _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Edit(true); };
            }

            _grid.SelectionChanged += (s, e) => UpdateActionState();
            _search.SearchChanged += (s, e) => LoadRecords();
            Shown += (s, e) => LoadRecords();
            KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.F) { _search.Focus(); e.Handled = true; }
                else if (e.KeyCode == Keys.F5) { LoadRecords(); e.Handled = true; }
            };

            Controls.Add(host);
            Controls.Add(toolbar);
            Controls.Add(header);
            Controls.Add(Notice);
        }

        private void UpdateActionState()
        {
            bool hasSelection = _grid.CurrentRow != null;
            if (_editBtn != null) _editBtn.Enabled = hasSelection;
            if (_deleteBtn != null) _deleteBtn.Enabled = hasSelection;
        }

        private DataRow Selected()
        {
            if (_grid.CurrentRow == null) throw new ValidationException("DeviceID", "Select a device first.");
            return ((DataRowView)_grid.CurrentRow.DataBoundItem).Row;
        }

        private void LoadRecords()
        {
            Run(() =>
            {
                var rows = _service.Search(_search.Text);
                _grid.DataSource = rows;
                foreach (var hidden in new[] { "DeviceID", "CustomerID", "ConditionNotes", "AccessoriesLeft" })
                    if (_grid.Columns[hidden] != null) _grid.Columns[hidden].Visible = false;

                _empty.Visible = rows.Rows.Count == 0;
                if (_empty.Visible) _empty.BringToFront();
                UpdateActionState();
                Notice.Text = rows.Rows.Count == 0
                    ? "No devices found. Register a customer's device to create a repair."
                    : rows.Rows.Count + " registered devices";
            });
        }

        private void Edit(bool existing)
        {
            Run(() =>
            {
                Device device = null;
                if (existing)
                {
                    var row = Selected();
                    device = new Device
                    {
                        DeviceID = (int)row["DeviceID"],
                        CustomerID = (int)row["CustomerID"],
                        Brand = row["Brand"].ToString(),
                        Model = row["Model"].ToString(),
                        Color = row["Color"].ToString(),
                        IMEI = row["IMEI"].ToString(),
                        AccessoriesLeft = row["AccessoriesLeft"].ToString(),
                        ConditionNotes = row["ConditionNotes"].ToString()
                    };
                }
                using (var dialog = new DeviceEditForm(_user, _service, device))
                    if (dialog.ShowDialog(this) == DialogResult.OK) LoadRecords();
            });
        }

        private void Delete()
        {
            Run(() =>
            {
                var row = Selected();
                if (MessageBox.Show(this, "Delete this device? Devices with repair history are protected.",
                    "Delete device", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _service.Delete((int)row["DeviceID"]);
                    LoadRecords();
                }
            });
        }
    }

    public sealed class DeviceEditForm : EditDialog
    {
        private readonly DeviceService _service;
        private readonly int _id;
        private readonly ComboBox _customer = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "FullName", ValueMember = "CustomerID" };

        public DeviceEditForm(UserSession user, DeviceService service, Device device)
            : base(device == null ? "Register device" : "Edit device", "Link a verified 15-digit IMEI to its customer.")
        {
            _service = service;
            device = device ?? new Device();
            _id = device.DeviceID;
            Height = 700;

            _customer.DataSource = new CustomerService(user).Search("");
            if (device.CustomerID > 0) _customer.SelectedValue = device.CustomerID;
            Field("CustomerID", "Customer", _customer);
            TextField("Brand", "Brand", device.Brand);
            TextField("Model", "Model", device.Model);
            TextField("Color", "Colour", device.Color);

            var imei = TextField("IMEI", "IMEI (15 digits)", device.IMEI);
            imei.MaxLength = 15;
            imei.Leave += (s, e) =>
            {
                imei.BackColor = Validator.IsValidImei(imei.Text) ? Theme.Surface : Color.FromArgb(254, 226, 226);
            };

            TextField("AccessoriesLeft", "Accessories left", device.AccessoriesLeft);
            TextField("ConditionNotes", "Condition notes", device.ConditionNotes, true);
        }

        protected override void SaveRecord()
        {
            _service.Save(new Device
            {
                DeviceID = _id,
                CustomerID = _customer.SelectedValue == null ? 0 : (int)_customer.SelectedValue,
                Brand = Value("Brand"),
                Model = Value("Model"),
                Color = Value("Color"),
                IMEI = Value("IMEI"),
                AccessoriesLeft = Value("AccessoriesLeft"),
                ConditionNotes = Value("ConditionNotes")
            });
        }
    }
}
