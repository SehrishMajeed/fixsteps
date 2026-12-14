using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FixSteps.BLL;
using FixSteps.Controls;
using FixSteps.Forms.Shared;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.Forms.PartB
{
    public sealed class InventoryForm : BaseForm
    {
        private readonly InventoryService _service;
        private readonly DataGridView _grid = Theme.Grid();
        private readonly DataGridView _historyGrid = Theme.Grid();
        private readonly SearchTextBox _search = new SearchTextBox { Width = 220, Placeholder = "Search SKU, product, category…" };
        private readonly ComboBox _category = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160, DisplayMember = "Name", ValueMember = "CategoryID" };
        private readonly CheckBox _lowOnly = new CheckBox { Text = "Low stock only", AutoSize = true, Padding = new Padding(6, 7, 6, 0) };
        private readonly EmptyStatePanel _empty;
        private readonly Button _editBtn;
        private readonly Button _adjustBtn;
        private readonly Button _deleteBtn;

        public InventoryForm(UserSession user)
        {
            _service = new InventoryService(user);
            Text = "Inventory";
            bool canWrite = user.Role != "Technician";

            var primaryAdd = canWrite ? Theme.Button("+ Add product", () => EditProduct(false), ButtonVariant.Primary) : null;
            var header = Heading("Inventory", "Manage spare parts, accessories, stock levels, and reorder alerts", primaryAdd);

            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                Padding = new Padding(Theme.SpaceXL, Theme.SpaceSM, Theme.SpaceXL, Theme.SpaceSM),
                BackColor = Theme.Background
            };
            toolbar.Controls.Add(_search);
            toolbar.Controls.Add(_category);
            toolbar.Controls.Add(_lowOnly);
            if (canWrite)
            {
                _editBtn = Theme.Button("Edit", () => EditProduct(true), ButtonVariant.Secondary);
                _adjustBtn = Theme.Button("Adjust stock", AdjustStock, ButtonVariant.Secondary);
                _deleteBtn = Theme.Button("Delete", DeleteProduct, ButtonVariant.Danger);
                _editBtn.Enabled = false;
                _adjustBtn.Enabled = false;
                _deleteBtn.Enabled = false;
                toolbar.Controls.Add(_editBtn);
                toolbar.Controls.Add(_adjustBtn);
                toolbar.Controls.Add(_deleteBtn);
            }
            toolbar.Controls.Add(Theme.Button("Refresh", LoadData, ButtonVariant.Secondary));

            _empty = new EmptyStatePanel("No products found", "Add spare parts or accessories to track stock and billing.",
                canWrite ? "+ Add product" : null, canWrite ? (Action)(() => EditProduct(false)) : null);

            var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 6) };
            var productsTab = new TabPage("Products & Stock") { BackColor = Theme.Background, Padding = new Padding(Theme.SpaceMD) };
            var prodCard = Theme.Card(_grid);
            prodCard.Controls.Add(_empty);
            productsTab.Controls.Add(prodCard);

            var historyTab = new TabPage("Stock Movement Log") { BackColor = Theme.Background, Padding = new Padding(Theme.SpaceMD) };
            historyTab.Controls.Add(Theme.Card(_historyGrid));

            tabs.TabPages.Add(productsTab);
            tabs.TabPages.Add(historyTab);

            var host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.SpaceXL, 0, Theme.SpaceXL, Theme.SpaceMD) };
            host.Controls.Add(tabs);

            _grid.CellFormatting += (s, e) =>
            {
                if (_grid.Columns[e.ColumnIndex].Name == "StockStatus" && e.Value != null)
                {
                    string st = e.Value.ToString();
                    e.CellStyle.ForeColor = st == "Out of Stock" ? Theme.Error : (st == "Low Stock" ? Theme.Warning : Theme.Success);
                    e.CellStyle.Font = Theme.BoldFont;
                }
            };
            _grid.SelectionChanged += (s, e) => UpdateActions();
            _search.SearchChanged += (s, e) => LoadProducts();
            _category.SelectedIndexChanged += (s, e) => LoadProducts();
            _lowOnly.CheckedChanged += (s, e) => LoadProducts();

            Shown += (s, e) => Run(() =>
            {
                var cats = _service.Categories();
                var all = cats.NewRow();
                all["CategoryID"] = 0;
                all["Name"] = "All categories";
                cats.Rows.InsertAt(all, 0);
                _category.DataSource = cats;
                LoadData();
            });

            Controls.Add(host);
            Controls.Add(toolbar);
            Controls.Add(header);
            Controls.Add(Notice);
        }

        private void UpdateActions()
        {
            bool has = _grid.CurrentRow != null;
            if (_editBtn != null) _editBtn.Enabled = has;
            if (_adjustBtn != null) _adjustBtn.Enabled = has;
            if (_deleteBtn != null) _deleteBtn.Enabled = has;
        }

        private DataRow Selected()
        {
            if (_grid.CurrentRow == null) throw new ValidationException("ProductID", "Select a product first.");
            return ((DataRowView)_grid.CurrentRow.DataBoundItem).Row;
        }

        private void LoadData()
        {
            LoadProducts();
            Run(() =>
            {
                _historyGrid.DataSource = _service.StockHistory();
                if (_historyGrid.Columns["StockLogID"] != null) _historyGrid.Columns["StockLogID"].Visible = false;
                if (_historyGrid.Columns["ChangedAt"] != null) _historyGrid.Columns["ChangedAt"].DefaultCellStyle.Format = "dd-MMM-yyyy HH:mm";
            });
        }

        private void LoadProducts()
        {
            Run(() =>
            {
                int catId = _category.SelectedValue is int ? (int)_category.SelectedValue : 0;
                var rows = _service.Products(_search.Text, catId == 0 ? (int?)null : catId, _lowOnly.Checked);
                _grid.DataSource = rows;
                foreach (var h in new[] { "ProductID", "CategoryID", "SupplierID", "Supplier" })
                    if (_grid.Columns[h] != null) _grid.Columns[h].Visible = false;
                foreach (var dec in new[] { "CostPrice", "SalePrice" })
                    if (_grid.Columns[dec] != null) _grid.Columns[dec].DefaultCellStyle.Format = "N2";
                foreach (var label in new[] {
                    new { Column = "CostPrice", Title = "Cost (Rs.)" },
                    new { Column = "SalePrice", Title = "Price (Rs.)" },
                    new { Column = "QtyInStock", Title = "In stock" },
                    new { Column = "ReorderLevel", Title = "Reorder at" } })
                    if (_grid.Columns[label.Column] != null) _grid.Columns[label.Column].HeaderText = label.Title;
                if (_grid.Columns["StockStatus"] != null) _grid.Columns["StockStatus"].HeaderText = "Status";

                // Give the product name room before secondary identifiers and amounts.
                foreach (var width in new[] {
                    new { Column = "SKU", Weight = 105f },
                    new { Column = "Name", Weight = 185f },
                    new { Column = "Category", Weight = 85f },
                    new { Column = "CostPrice", Weight = 90f },
                    new { Column = "SalePrice", Weight = 90f },
                    new { Column = "QtyInStock", Weight = 90f },
                    new { Column = "ReorderLevel", Weight = 95f },
                    new { Column = "StockStatus", Weight = 130f } })
                    if (_grid.Columns[width.Column] != null) _grid.Columns[width.Column].FillWeight = width.Weight;

                _empty.Visible = rows.Rows.Count == 0;
                if (_empty.Visible) _empty.BringToFront();
                UpdateActions();
                Notice.Text = rows.Rows.Count + " products · " + _service.LowStockCount() + " low-stock alert(s)";
            });
        }

        private void EditProduct(bool existing)
        {
            Run(() =>
            {
                DataRow row = existing ? Selected() : null;
                using (var dlg = new ProductEditForm(_service, row))
                    if (dlg.ShowDialog(this) == DialogResult.OK) LoadData();
            });
        }

        private void AdjustStock()
        {
            Run(() =>
            {
                var row = Selected();
                using (var dlg = new StockAdjustDialog(_service, (int)row["ProductID"], row["Name"].ToString(), (int)row["QtyInStock"]))
                    if (dlg.ShowDialog(this) == DialogResult.OK) LoadData();
            });
        }

        private void DeleteProduct()
        {
            Run(() =>
            {
                var row = Selected();
                if (MessageBox.Show(this, "Delete " + row["Name"] + "? Referenced products are protected.",
                    "Delete product", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _service.DeleteProduct((int)row["ProductID"]);
                    LoadData();
                }
            });
        }
    }

    public sealed class ProductEditForm : EditDialog
    {
        private readonly InventoryService _service;
        private readonly int _id;
        private readonly ComboBox _cat = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Name", ValueMember = "CategoryID" };
        private readonly ComboBox _sup = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Name", ValueMember = "SupplierID" };
        private readonly NumericUpDown _cost = new NumericUpDown { Maximum = 999999.99m, DecimalPlaces = 2, ThousandsSeparator = true };
        private readonly NumericUpDown _sell = new NumericUpDown { Maximum = 999999.99m, DecimalPlaces = 2, ThousandsSeparator = true };
        private readonly NumericUpDown _qty = new NumericUpDown { Maximum = 100000 };
        private readonly NumericUpDown _reorder = new NumericUpDown { Maximum = 10000, Value = 5 };

        public ProductEditForm(InventoryService service, DataRow row)
            : base(row == null ? "Add product" : "Edit product", "Enter SKU, pricing, and stock thresholds.")
        {
            _service = service;
            _id = row == null ? 0 : (int)row["ProductID"];
            Height = 700;

            _cat.DataSource = _service.Categories();
            _sup.DataSource = _service.Suppliers();

            TextField("SKU", "SKU", row == null ? "" : row["SKU"].ToString());
            TextField("Name", "Product name", row == null ? "" : row["Name"].ToString());
            Field("CategoryID", "Category", _cat);
            Field("SupplierID", "Supplier", _sup);
            Field("CostPrice", "Cost price (Rs.)", _cost);
            Field("SalePrice", "Selling price (Rs.)", _sell);
            Field("QtyInStock", "Initial stock", _qty);
            Field("ReorderLevel", "Reorder level", _reorder);

            if (row != null)
            {
                _cat.SelectedValue = (int)row["CategoryID"];
                if (row["SupplierID"] != DBNull.Value) _sup.SelectedValue = (int)row["SupplierID"];
                _cost.Value = (decimal)row["CostPrice"];
                _sell.Value = (decimal)row["SalePrice"];
                _qty.Value = (int)row["QtyInStock"];
                _qty.Enabled = false;
                _reorder.Value = (int)row["ReorderLevel"];
            }
        }

        protected override void SaveRecord()
        {
            _service.SaveProduct(
                _id,
                Value("SKU"),
                Value("Name"),
                _cat.SelectedValue == null ? 0 : (int)_cat.SelectedValue,
                _sup.SelectedValue == null ? (int?)null : (int)_sup.SelectedValue,
                _cost.Value,
                _sell.Value,
                (int)_qty.Value,
                (int)_reorder.Value);
        }
    }

    public sealed class StockAdjustDialog : EditDialog
    {
        private readonly InventoryService _service;
        private readonly int _productId;
        private readonly NumericUpDown _delta = new NumericUpDown { Minimum = -10000, Maximum = 10000, Value = 1 };

        public StockAdjustDialog(InventoryService service, int productId, string name, int currentQty)
            : base("Adjust stock", name + " · Current stock: " + currentQty)
        {
            _service = service;
            _productId = productId;
            Height = 420;
            Field("ChangeQty", "Quantity (+/-)", _delta);
            TextField("Reason", "Reason (e.g. Restock, Audit)", "Restock");
        }

        protected override void SaveRecord()
        {
            _service.AdjustStock(_productId, (int)_delta.Value, Value("Reason"), null, Guid.NewGuid());
        }
    }
}
