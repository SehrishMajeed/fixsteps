using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using FixSteps.BLL;
using FixSteps.Controls;
using FixSteps.Forms.Shared;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.Forms.PartB
{
    public sealed class ReportsForm : BaseForm
    {
        private readonly BillingService _billing;
        private readonly InventoryService _inventory;
        private readonly DateTimePicker _from = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MMM-yyyy", Value = DateTime.Today.AddDays(-30), Width = 140 };
        private readonly DateTimePicker _to = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MMM-yyyy", Value = DateTime.Today, Width = 140 };
        private readonly TableLayoutPanel _cards = new TableLayoutPanel { Dock = DockStyle.Top, Height = 128, ColumnCount = 4, Padding = new Padding(Theme.SpaceXL, Theme.SpaceMD, Theme.SpaceMD, Theme.SpaceMD) };
        private readonly DataGridView _summaryGrid = Theme.Grid();
        private DataTable _currentSales;

        public ReportsForm(UserSession user)
        {
            _billing = new BillingService(user);
            _inventory = new InventoryService(user);
            Text = "Reports";

            for (int i = 0; i < 4; i++) _cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            var printBtn = Theme.Button("Print summary", PrintSummary, ButtonVariant.Primary);
            var header = Heading("Sales & Inventory Reports", "Date-range billed sales by payment method and low-stock monitoring", printBtn);

            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                Padding = new Padding(Theme.SpaceXL, Theme.SpaceSM, Theme.SpaceXL, Theme.SpaceSM),
                BackColor = Theme.Background
            };
            toolbar.Controls.Add(new Label { Text = "From:", AutoSize = true, Padding = new Padding(0, 7, 4, 0) });
            toolbar.Controls.Add(_from);
            toolbar.Controls.Add(new Label { Text = "To:", AutoSize = true, Padding = new Padding(12, 7, 4, 0) });
            toolbar.Controls.Add(_to);
            toolbar.Controls.Add(Theme.Button("Apply range", () => Run(LoadReport), ButtonVariant.Secondary));

            var host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.SpaceXL, 0, Theme.SpaceXL, Theme.SpaceMD) };
            host.Controls.Add(Theme.Card(_summaryGrid));

            Shown += (s, e) => Run(LoadReport);

            Controls.Add(host);
            Controls.Add(_cards);
            Controls.Add(toolbar);
            Controls.Add(header);
            Controls.Add(Notice);
        }

        private void LoadReport()
        {
            if (_from.Value.Date > _to.Value.Date)
                throw new ValidationException("Date range", "From date must be on or before To date.");
            _currentSales = _billing.SalesList(_from.Value.Date, _to.Value.Date);
            var rows = _currentSales.AsEnumerable().ToList();
            decimal revenue = rows.Sum(r => (decimal)r["Total"]);
            int count = rows.Count;
            decimal avg = count == 0 ? 0m : revenue / count;
            int lowStock = _inventory.LowStockCount();

            foreach (Control c in _cards.Controls.Cast<Control>().ToArray()) c.Dispose();
            _cards.Controls.Add(new StatCard("Billed total", "Rs. " + revenue.ToString("N0"), "Includes unpaid balances", Theme.Primary), 0, 0);
            _cards.Controls.Add(new StatCard("Completed sales", count.ToString(), "Receipts issued", Theme.Success), 1, 0);
            _cards.Controls.Add(new StatCard("Average ticket", "Rs. " + avg.ToString("N0"), "Per receipt", Theme.Warning), 2, 0);
            _cards.Controls.Add(new StatCard("Low-stock items", lowStock.ToString(), "At or below reorder", lowStock > 0 ? Theme.Error : Theme.Success), 3, 0);

            var grouped = rows
                .GroupBy(r => r["PaymentMethod"].ToString())
                .Select(g => new
                {
                    PaymentMethod = g.Key,
                    Receipts = g.Count(),
                    SubTotal = g.Sum(x => (decimal)x["SubTotal"]),
                    Discount = g.Sum(x => (decimal)x["Discount"]),
                    BilledTotal = g.Sum(x => (decimal)x["Total"])
                })
                .ToList();

            _summaryGrid.DataSource = grouped;
            foreach (var column in new[] { "SubTotal", "Discount", "BilledTotal" })
                if (_summaryGrid.Columns[column] != null) _summaryGrid.Columns[column].DefaultCellStyle.Format = "N2";
            foreach (var label in new[] {
                new { Column = "PaymentMethod", Title = "Payment method" },
                new { Column = "SubTotal", Title = "Subtotal (Rs.)" },
                new { Column = "Discount", Title = "Discount (Rs.)" },
                new { Column = "BilledTotal", Title = "Billed total (Rs.)" } })
                if (_summaryGrid.Columns[label.Column] != null) _summaryGrid.Columns[label.Column].HeaderText = label.Title;
            Notice.Text = count + " sales in range · Rs. " + revenue.ToString("N2") + " billed total";
        }

        private void PrintSummary()
        {
            if (_currentSales == null) return;
            int lowStock = _inventory.LowStockCount();
            using (var doc = new PrintDocument { DocumentName = "FixSteps Sales Report" })
            {
                doc.DefaultPageSettings.Margins = new Margins(55, 55, 55, 55);
                doc.PrintPage += (s, e) =>
                {
                    var g = e.Graphics;
                    float y = e.MarginBounds.Top;
                    using (var title = new Font("Segoe UI", 20, FontStyle.Bold))
                    using (var body = new Font("Segoe UI", 11))
                    using (var small = new Font("Segoe UI", 9))
                    using (var bold = new Font("Segoe UI", 9, FontStyle.Bold))
                    using (var blue = new SolidBrush(Theme.Primary))
                    {
                        g.DrawString("FixSteps — Sales Summary Report", title, blue, e.MarginBounds.Left, y); y += 40;
                        g.DrawString("Range: " + _from.Value.ToString("dd-MMM-yyyy") + " to " + _to.Value.ToString("dd-MMM-yyyy"), body, Brushes.Black, e.MarginBounds.Left, y); y += 30;
                        var rows = _currentSales.AsEnumerable().ToList();
                        decimal rev = rows.Sum(r => (decimal)r["Total"]);
                        g.DrawString("Receipts: " + rows.Count + "   |   Billed total: Rs. " + rev.ToString("N2"), body, Brushes.Black, e.MarginBounds.Left, y); y += 30;
                        g.DrawString("Billed total includes unpaid balances; payment method is the recorded method.", small, Brushes.DimGray, e.MarginBounds.Left, y); y += 34;

                        float x = e.MarginBounds.Left;
                        float width = e.MarginBounds.Width;
                        g.DrawLine(Pens.LightGray, x, y - 8, x + width, y - 8);
                        g.DrawString("Payment method", bold, Brushes.Black, x, y);
                        g.DrawString("Receipts", bold, Brushes.Black, x + width * .34f, y);
                        g.DrawString("Subtotal", bold, Brushes.Black, x + width * .49f, y);
                        g.DrawString("Discount", bold, Brushes.Black, x + width * .67f, y);
                        g.DrawString("Billed", bold, Brushes.Black, x + width * .83f, y);
                        y += 24;
                        foreach (var group in rows.GroupBy(r => r["PaymentMethod"].ToString()))
                        {
                            g.DrawString(group.Key, small, Brushes.Black, x, y);
                            g.DrawString(group.Count().ToString(), small, Brushes.Black, x + width * .34f, y);
                            g.DrawString(group.Sum(r => (decimal)r["SubTotal"]).ToString("N2"), small, Brushes.Black, x + width * .49f, y);
                            g.DrawString(group.Sum(r => (decimal)r["Discount"]).ToString("N2"), small, Brushes.Black, x + width * .67f, y);
                            g.DrawString(group.Sum(r => (decimal)r["Total"]).ToString("N2"), small, Brushes.Black, x + width * .83f, y);
                            y += 24;
                        }
                        g.DrawLine(Pens.LightGray, x, y, x + width, y); y += 18;
                        g.DrawString("Low-stock items at report time: " + lowStock, small, Brushes.Black, x, y);
                    }
                };
                using (var preview = new PrintPreviewDialog { Document = doc, Width = 960, Height = 740, UseAntiAlias = true })
                    preview.ShowDialog(this);
            }
        }
    }
}
