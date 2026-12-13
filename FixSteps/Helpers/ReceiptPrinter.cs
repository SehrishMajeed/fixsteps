using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace FixSteps.Helpers
{
    public static class ReceiptPrinter
    {
        public static void Preview(IWin32Window owner, DataRow sale, DataTable items)
        {
            using (var doc = new PrintDocument { DocumentName = "FixSteps Receipt " + sale["ReceiptNo"] })
            {
                doc.DefaultPageSettings.Margins = new Margins(55, 55, 55, 55);
                doc.PrintPage += (s, e) => Render(e.Graphics, e.MarginBounds, sale, items);
                using (var preview = new PrintPreviewDialog { Document = doc, Width = 960, Height = 740, UseAntiAlias = true })
                    preview.ShowDialog(owner);
            }
        }

        public static void Render(Graphics g, Rectangle bounds, DataRow sale, DataTable items)
        {
            using (var title = new Font("Segoe UI", 22, FontStyle.Bold))
            using (var heading = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var body = new Font("Segoe UI", 10))
            using (var blue = new SolidBrush(Theme.Primary))
            using (var grey = new SolidBrush(Theme.Secondary))
            using (var line = new Pen(Theme.Border))
            {
                float y = bounds.Top;
                g.DrawString("FixSteps", title, blue, bounds.Left, y); y += 38;
                g.DrawString("From broken to fixed.  |  OFFICIAL RECEIPT", body, grey, bounds.Left, y); y += 34;

                g.DrawString("Receipt #: " + sale["ReceiptNo"], heading, Brushes.Black, bounds.Left, y);
                g.DrawString("Date: " + ((DateTime)sale["SaleDate"]).ToString("dd-MMM-yyyy HH:mm"), body, Brushes.Black, bounds.Left + 300, y); y += 26;
                g.DrawString("Customer: " + sale["Customer"] + " (" + sale["Phone"] + ")", body, Brushes.Black, bounds.Left, y); y += 22;

                string jobNo = sale["JobNo"].ToString();
                if (!string.IsNullOrWhiteSpace(jobNo))
                {
                    g.DrawString("Repair Job: " + jobNo + "  |  Device: " + sale["Device"], body, Brushes.Black, bounds.Left, y);
                    y += 24;
                }

                y += 8;
                g.DrawLine(line, bounds.Left, y, bounds.Right, y); y += 14;

                if (items != null && items.Rows.Count > 0)
                {
                    g.DrawString("Item", heading, Brushes.Black, bounds.Left, y);
                    g.DrawString("Qty", heading, Brushes.Black, bounds.Left + 340, y);
                    g.DrawString("Price", heading, Brushes.Black, bounds.Left + 410, y);
                    g.DrawString("Total", heading, Brushes.Black, bounds.Left + 520, y);
                    y += 26;

                    foreach (DataRow r in items.Rows)
                    {
                        g.DrawString(r["Item"].ToString(), body, Brushes.Black, new RectangleF(bounds.Left, y, 330, 22));
                        g.DrawString(r["Qty"].ToString(), body, Brushes.Black, bounds.Left + 340, y);
                        g.DrawString("Rs. " + ((decimal)r["UnitPrice"]).ToString("N2"), body, Brushes.Black, bounds.Left + 410, y);
                        g.DrawString("Rs. " + ((decimal)r["LineTotal"]).ToString("N2"), body, Brushes.Black, bounds.Left + 520, y);
                        y += 22;
                    }
                    y += 10;
                    g.DrawLine(line, bounds.Left, y, bounds.Right, y); y += 14;
                }

                decimal sub = (decimal)sale["SubTotal"];
                decimal disc = (decimal)sale["Discount"];
                decimal tot = (decimal)sale["Total"];
                decimal adv = (decimal)sale["AdvanceApplied"];
                decimal paid = (decimal)sale["AmountPaid"];
                decimal bal = tot - adv - paid;

                foreach (var row in new[]
                {
                    Tuple.Create("Subtotal:", "Rs. " + sub.ToString("N2")),
                    Tuple.Create("Discount:", "Rs. " + disc.ToString("N2")),
                    Tuple.Create("Total:", "Rs. " + tot.ToString("N2")),
                    Tuple.Create("Advance Applied:", "Rs. " + adv.ToString("N2")),
                    Tuple.Create("Amount Paid (" + sale["PaymentMethod"] + "):", "Rs. " + paid.ToString("N2")),
                    Tuple.Create("Balance Due:", "Rs. " + bal.ToString("N2"))
                })
                {
                    g.DrawString(row.Item1, heading, Brushes.Black, bounds.Left + 260, y);
                    g.DrawString(row.Item2, heading, Brushes.Black, bounds.Left + 500, y);
                    y += 24;
                }

                y += 20;
                g.DrawLine(line, bounds.Left, y, bounds.Right, y); y += 16;
                g.DrawString("Thank you for choosing FixSteps.", body, grey, bounds.Left, y);
            }
        }
    }
}
