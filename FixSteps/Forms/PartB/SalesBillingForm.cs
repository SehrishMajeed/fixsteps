using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FixSteps.BLL;
using FixSteps.DAL;
using FixSteps.Forms.Shared;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.Forms.PartB
{
    public sealed class SalesBillingForm : BaseForm
    {
        private readonly UserSession _user;
        private readonly BillingService _billing;
        private readonly InventoryService _inventory;
        private readonly CustomerService _customers;
        private readonly RepairService _repairs;
        private readonly int? _jobId;

        private readonly ComboBox _productBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280, DisplayMember = "Name", ValueMember = "ProductID" };
        private readonly NumericUpDown _qtyBox = new NumericUpDown { Minimum = 1, Maximum = 100, Value = 1, Width = 70 };
        private readonly ComboBox _customerBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240, DisplayMember = "FullName", ValueMember = "CustomerID" };
        private readonly DataGridView _cartGrid = Theme.Grid();
        private readonly DataGridView _salesGrid = Theme.Grid();
        private readonly List<SaleLineItem> _cart = new List<SaleLineItem>();

        private readonly NumericUpDown _laborBox = new NumericUpDown { Maximum = 999999.99m, DecimalPlaces = 2, Width = 140 };
        private readonly NumericUpDown _discountBox = new NumericUpDown { Maximum = 999999.99m, DecimalPlaces = 2, Width = 140 };
        private readonly NumericUpDown _paidBox = new NumericUpDown { Maximum = 999999.99m, DecimalPlaces = 2, Width = 140 };
        private readonly ComboBox _methodBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
        private readonly Label _totalsLabel = new Label { AutoSize = true, Font = Theme.BoldFont, ForeColor = Theme.Text };

        private DataRow _repairJob;
        private decimal _partsTotal;

        public SalesBillingForm(UserSession user, int? jobId = null)
        {
            _user = user;
            _jobId = jobId;
            _billing = new BillingService(user);
            _inventory = new InventoryService(user);
            _customers = new CustomerService(user);
            _repairs = new RepairService(user);
            Text = jobId.HasValue ? "Repair Billing" : "Sales & Billing";

            var header = Heading(jobId.HasValue ? "Repair Job Billing" : "Sales & Billing",
                jobId.HasValue ? "Finalize labor, parts, advance, and print official receipt" : "Accessories POS checkout and receipt history");

            var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 6) };
            var posTab = new TabPage("Checkout") { BackColor = Theme.Background, Padding = new Padding(Theme.SpaceMD) };
            var historyTab = new TabPage("Receipt History") { BackColor = Theme.Background, Padding = new Padding(Theme.SpaceMD) };

            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));

            // Left: Cart or Repair Parts
            var leftPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, Theme.SpaceMD, 0) };
            if (!jobId.HasValue)
            {
                var addBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, BackColor = Theme.Surface, Padding = new Padding(Theme.SpaceMD, 8, Theme.SpaceMD, 4) };
                addBar.Controls.Add(_productBox);
                addBar.Controls.Add(_qtyBox);
                addBar.Controls.Add(Theme.Button("+ Add to cart", AddToCart, ButtonVariant.Primary));
                leftPanel.Controls.Add(Theme.Card(_cartGrid));
                leftPanel.Controls.Add(addBar);
            }
            else
            {
                leftPanel.Controls.Add(Theme.Card(_cartGrid));
            }

            // Right: Summary & Payment
            var summary = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(Theme.SpaceLG), BackColor = Theme.Surface };
            summary.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 7; i++) summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            summary.RowStyles[4] = new RowStyle(SizeType.Absolute, 64);

            _methodBox.Items.AddRange(new object[] { "Cash", "Card", "Bank Transfer" });
            _methodBox.SelectedIndex = 0;

            int r = 0;
            if (!jobId.HasValue)
            {
                summary.Controls.Add(new Label { Text = "Customer:", AutoSize = true, Font = Theme.BoldFont, Padding = new Padding(0, 6, 0, 0) }, 0, r);
                summary.Controls.Add(_customerBox, 1, r++);
            }
            else
            {
                summary.Controls.Add(new Label { Text = "Labor (Rs.):", AutoSize = true, Font = Theme.BoldFont, Padding = new Padding(0, 6, 0, 0) }, 0, r);
                summary.Controls.Add(_laborBox, 1, r++);
            }
            summary.Controls.Add(new Label { Text = "Discount (Rs.):", AutoSize = true, Font = Theme.BoldFont, Padding = new Padding(0, 6, 0, 0) }, 0, r);
            summary.Controls.Add(_discountBox, 1, r++);
            summary.Controls.Add(new Label { Text = "Amount Paid:", AutoSize = true, Font = Theme.BoldFont, Padding = new Padding(0, 6, 0, 0) }, 0, r);
            summary.Controls.Add(_paidBox, 1, r++);
            summary.Controls.Add(new Label { Text = "Method:", AutoSize = true, Font = Theme.BoldFont, Padding = new Padding(0, 6, 0, 0) }, 0, r);
            summary.Controls.Add(_methodBox, 1, r++);
            summary.Controls.Add(_totalsLabel, 0, r);
            summary.SetColumnSpan(_totalsLabel, 2);
            r++;
            var completeBtn = Theme.Button("Save sale & preview receipt", CompleteSale, ButtonVariant.Primary);
            summary.Controls.Add(completeBtn, 0, r);
            summary.SetColumnSpan(completeBtn, 2);
            if (!jobId.HasValue)
            {
                r++;
                var clearBtn = Theme.Button("Clear cart", () => { _cart.Clear(); RefreshCart(); }, ButtonVariant.Secondary);
                summary.Controls.Add(clearBtn, 0, r);
                summary.SetColumnSpan(clearBtn, 2);
            }

            split.Controls.Add(leftPanel, 0, 0);
            split.Controls.Add(Theme.Card(summary), 1, 0);
            posTab.Controls.Add(split);

            // Receipt History Tab
            var histBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(0, 4, 0, 8) };
            histBar.Controls.Add(Theme.Button("Reprint selected receipt", ReprintSelected, ButtonVariant.Primary));
            if (_user.Role == "Admin" || _user.Role == "Counter")
                histBar.Controls.Add(Theme.Button("Collect remaining balance", SettleSelected, ButtonVariant.Secondary));
            histBar.Controls.Add(Theme.Button("Refresh", LoadHistory, ButtonVariant.Secondary));
            historyTab.Controls.Add(Theme.Card(_salesGrid));
            historyTab.Controls.Add(histBar);

            tabs.TabPages.Add(posTab);
            tabs.TabPages.Add(historyTab);

            var host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.SpaceXL, 0, Theme.SpaceXL, Theme.SpaceMD) };
            host.Controls.Add(tabs);

            _laborBox.ValueChanged += (s, e) => UpdateTotals();
            _discountBox.ValueChanged += (s, e) => UpdateTotals();
            _paidBox.ValueChanged += (s, e) => UpdateTotals();

            Shown += (s, e) => Run(InitData);

            Controls.Add(host);
            Controls.Add(header);
            Controls.Add(Notice);
        }

        private void InitData()
        {
            if (_jobId.HasValue)
            {
                _repairJob = _repairs.Get(_jobId.Value);
                var parts = _repairs.Parts(_jobId.Value);
                _cartGrid.DataSource = parts;
                _partsTotal = parts.AsEnumerable().Sum(row => Convert.ToDecimal(row["Qty"]) * Convert.ToDecimal(row["UnitPrice"]));
                _laborBox.Value = Math.Max(0, (decimal)_repairJob["EstimatedCost"] - _partsTotal);
            }
            else
            {
                _productBox.DataSource = _inventory.Products("");
                var custs = _customers.Search("");
                custs.Insert(0, new Customer { CustomerID = 0, FullName = "Walk-in Customer" });
                _customerBox.DataSource = custs;
                RefreshCart();
            }
            UpdateTotals();
            LoadHistory();
        }

        private void AddToCart()
        {
            if (_productBox.SelectedItem == null) return;
            var row = ((DataRowView)_productBox.SelectedItem).Row;
            int id = (int)row["ProductID"];
            int qty = (int)_qtyBox.Value;
            var existing = _cart.FirstOrDefault(x => x.ProductID == id);
            if (existing != null) existing.Qty += qty;
            else _cart.Add(new SaleLineItem { ProductID = id, Name = row["Name"].ToString(), Qty = qty, UnitPrice = (decimal)row["SalePrice"] });
            RefreshCart();
        }

        private void RefreshCart()
        {
            _cartGrid.DataSource = null;
            _cartGrid.DataSource = _cart.ToList();
            if (_cartGrid.Columns["ProductID"] != null) _cartGrid.Columns["ProductID"].Visible = false;
            if (_cartGrid.Columns["UnitPrice"] != null) _cartGrid.Columns["UnitPrice"].HeaderText = "Unit price (Rs.)";
            if (_cartGrid.Columns["LineTotal"] != null) _cartGrid.Columns["LineTotal"].HeaderText = "Line total (Rs.)";
            if (_cartGrid.Columns["Name"] != null) _cartGrid.Columns["Name"].FillWeight = 230;
            if (_cartGrid.Columns["Qty"] != null) _cartGrid.Columns["Qty"].FillWeight = 55;
            if (_cartGrid.Columns["UnitPrice"] != null) _cartGrid.Columns["UnitPrice"].FillWeight = 105;
            if (_cartGrid.Columns["LineTotal"] != null) _cartGrid.Columns["LineTotal"].FillWeight = 105;
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            decimal sub = _jobId.HasValue ? (_laborBox.Value + _partsTotal) : _cart.Sum(x => x.LineTotal);
            decimal tot = Math.Max(0, sub - _discountBox.Value);
            decimal adv = _repairJob != null ? Math.Min((decimal)_repairJob["AdvancePaid"], tot) : 0m;
            decimal bal = Math.Max(0, tot - adv - _paidBox.Value);
            _totalsLabel.Text = string.Format("Total: Rs. {0:N2}{3}Advance: Rs. {1:N2}  |  Balance: Rs. {2:N2}", tot, adv, bal, Environment.NewLine);
        }

        private void CompleteSale()
        {
            Run(() =>
            {
                int saleId;
                if (_jobId.HasValue)
                {
                    saleId = _billing.CreateRepairBill(_jobId.Value, _laborBox.Value, _discountBox.Value, _paidBox.Value, _methodBox.Text);
                }
                else
                {
                    int custId = _customerBox.SelectedValue is int ? (int)_customerBox.SelectedValue : 0;
                    saleId = _billing.CreateAccessorySale(custId == 0 ? (int?)null : custId, _discountBox.Value, _paidBox.Value, _methodBox.Text, _cart, Guid.NewGuid());
                    _cart.Clear();
                    RefreshCart();
                }
                LoadHistory();
                var sale = _billing.GetSale(saleId);
                var items = _billing.SaleItems(saleId);
                ReceiptPrinter.Preview(this, sale, items);
                Notice.Text = "Completed receipt " + sale["ReceiptNo"];
            });
        }

        private void LoadHistory()
        {
            Run(() =>
            {
                _salesGrid.DataSource = _billing.SalesList();
                if (_salesGrid.Columns["SaleID"] != null) _salesGrid.Columns["SaleID"].Visible = false;
                if (_salesGrid.Columns["SaleDate"] != null) _salesGrid.Columns["SaleDate"].DefaultCellStyle.Format = "dd-MMM-yyyy HH:mm";
                foreach (var column in new[] { "SubTotal", "Discount", "AdvanceApplied", "AmountPaid" })
                    if (_salesGrid.Columns[column] != null) _salesGrid.Columns[column].Visible = false;
                foreach (var column in new[] { "Total", "BalanceDue" })
                    if (_salesGrid.Columns[column] != null) _salesGrid.Columns[column].DefaultCellStyle.Format = "N2";
                foreach (var label in new[] {
                    new { Column = "ReceiptNo", Title = "Receipt #" },
                    new { Column = "SaleDate", Title = "Date" },
                    new { Column = "JobNo", Title = "Job #" },
                    new { Column = "Total", Title = "Total (Rs.)" },
                    new { Column = "BalanceDue", Title = "Balance (Rs.)" },
                    new { Column = "PaymentMethod", Title = "Payment method" } })
                    if (_salesGrid.Columns[label.Column] != null) _salesGrid.Columns[label.Column].HeaderText = label.Title;
            });
        }

        private void ReprintSelected()
        {
            Run(() =>
            {
                if (_salesGrid.CurrentRow == null) throw new ValidationException("SaleID", "Select a receipt first.");
                int saleId = (int)((DataRowView)_salesGrid.CurrentRow.DataBoundItem)["SaleID"];
                ReceiptPrinter.Preview(this, _billing.GetSale(saleId), _billing.SaleItems(saleId));
            });
        }

        private void SettleSelected()
        {
            Run(() =>
            {
                if (_salesGrid.CurrentRow == null) throw new ValidationException("SaleID", "Select a receipt first.");
                int saleId = (int)((DataRowView)_salesGrid.CurrentRow.DataBoundItem)["SaleID"];
                var sale = _billing.GetSale(saleId);
                decimal balance = (decimal)sale["Total"] - (decimal)sale["AdvanceApplied"] - (decimal)sale["AmountPaid"];
                if (balance <= 0) throw new ValidationException("SaleID", "This receipt is already fully paid.");
                string method = sale["PaymentMethod"].ToString();
                string message = string.Format("Confirm that Rs. {0:N2} was received by {1} for receipt {2}?", balance, method, sale["ReceiptNo"]);
                if (MessageBox.Show(this, message, "Collect remaining balance", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                _billing.SettleBalance(saleId);
                LoadHistory();
                ReceiptPrinter.Preview(this, _billing.GetSale(saleId), _billing.SaleItems(saleId));
                Notice.Text = "Balance collected for " + sale["ReceiptNo"];
            });
        }
    }
}
