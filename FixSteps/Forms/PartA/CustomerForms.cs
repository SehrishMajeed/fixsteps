using System;
using System.Drawing;
using System.Windows.Forms;
using FixSteps.BLL;
using FixSteps.Controls;
using FixSteps.Forms.Shared;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.Forms.PartA
{
    public sealed class CustomerListForm : BaseForm
    {
        private readonly CustomerService _service;
        private readonly DataGridView _grid = Theme.Grid();
        private readonly SearchTextBox _search = new SearchTextBox { Placeholder = "Search customers by name or phone…" };
        private readonly EmptyStatePanel _empty;
        private readonly Button _editBtn;
        private readonly Button _deleteBtn;

        public CustomerListForm(UserSession user)
        {
            _service = new CustomerService(user);
            Text = "Customers";
            bool canWrite = user.Role != "Technician";

            var primaryAdd = canWrite ? Theme.Button("+ Add customer", () => Edit(null), ButtonVariant.Primary) : null;
            var header = Heading("Customers", "Manage customer profiles and normalized mobile numbers", primaryAdd);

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
                _editBtn = Theme.Button("Edit", () => Edit(Selected()), ButtonVariant.Secondary);
                _deleteBtn = Theme.Button("Delete", Delete, ButtonVariant.Danger);
                _editBtn.Enabled = false;
                _deleteBtn.Enabled = false;
                toolbar.Controls.Add(_editBtn);
                toolbar.Controls.Add(_deleteBtn);
            }
            toolbar.Controls.Add(Theme.Button("Refresh", LoadRecords, ButtonVariant.Secondary));

            _empty = new EmptyStatePanel("No customers found", "Add a customer record to register devices and create repair jobs.",
                canWrite ? "+ Add customer" : null, canWrite ? (Action)(() => Edit(null)) : null);

            var host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.SpaceXL, 0, Theme.SpaceXL, Theme.SpaceMD) };
            var card = Theme.Card(_grid);
            card.Controls.Add(_empty);
            host.Controls.Add(card);

            if (canWrite)
            {
                var menu = new ContextMenuStrip();
                menu.Items.Add("Edit customer", null, (s, e) => Edit(Selected()));
                menu.Items.Add("Delete customer", null, (s, e) => Delete());
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add("Refresh", null, (s, e) => LoadRecords());
                _grid.ContextMenuStrip = menu;
                _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Edit(Selected()); };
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

        private Customer Selected()
        {
            if (_grid.CurrentRow == null) throw new ValidationException("Customer", "Select a customer first.");
            return (Customer)_grid.CurrentRow.DataBoundItem;
        }

        private void LoadRecords()
        {
            Run(() =>
            {
                var rows = _service.Search(_search.Text);
                _grid.DataSource = rows;
                if (_grid.Columns["CustomerID"] != null) _grid.Columns["CustomerID"].Visible = false;
                if (_grid.Columns["FullName"] != null) _grid.Columns["FullName"].HeaderText = "Full Name";
                _empty.Visible = rows.Count == 0;
                if (_empty.Visible) _empty.BringToFront();
                UpdateActionState();
                Notice.Text = rows.Count == 0
                    ? "No customers found. Add a customer to start a repair."
                    : rows.Count + " customers";
            });
        }

        private void Edit(Customer customer)
        {
            Run(() =>
            {
                using (var dialog = new CustomerEditForm(_service, customer))
                    if (dialog.ShowDialog(this) == DialogResult.OK) LoadRecords();
            });
        }

        private void Delete()
        {
            Run(() =>
            {
                var customer = Selected();
                if (MessageBox.Show(this, "Delete " + customer.FullName + "? Linked devices and repairs prevent deletion.",
                    "Delete customer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _service.Delete(customer.CustomerID);
                    LoadRecords();
                }
            });
        }
    }

    public sealed class CustomerEditForm : EditDialog
    {
        private readonly CustomerService _service;
        private readonly int _id;

        public CustomerEditForm(CustomerService service, Customer customer)
            : base(customer == null ? "Add customer" : "Edit customer", "Enter customer identity and Pakistani mobile number.")
        {
            _service = service;
            customer = customer ?? new Customer();
            _id = customer.CustomerID;
            TextField("FullName", "Full name", customer.FullName);
            MaskedField("Phone", "Mobile number", "0000-0000000", FormatForMask(customer.Phone));
            TextField("Email", "Email (optional)", customer.Email);
            TextField("Address", "Address (optional)", customer.Address, true);
        }

        private static string FormatForMask(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return "";
            var compact = phone.Replace("-", "").Replace(" ", "");
            if (compact.StartsWith("+92") && compact.Length == 13)
                return "0" + compact.Substring(3);
            return compact;
        }

        protected override void SaveRecord()
        {
            _service.Save(new Customer
            {
                CustomerID = _id,
                FullName = Value("FullName"),
                Phone = Value("Phone"),
                Email = Value("Email"),
                Address = Value("Address")
            });
        }
    }
}
