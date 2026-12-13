using System.Drawing;
using System.Windows.Forms;

namespace FixSteps.Helpers
{
    public static class Theme
    {
        public static readonly Color Primary = ColorTranslator.FromHtml("#2563EB");
        public static readonly Color Text = ColorTranslator.FromHtml("#18181B");
        public static readonly Color Secondary = ColorTranslator.FromHtml("#64748B");
        public static readonly Color Background = ColorTranslator.FromHtml("#F7F8FA");
        public static readonly Color Border = ColorTranslator.FromHtml("#E4E4E7");
        public static Button Button(string text, System.Action action, bool primary = false)
        {
            var button = new Button { Text = text, AutoSize = true, Height = 38, MinimumSize = new Size(110,38), Padding = new Padding(12,3,12,3), FlatStyle = FlatStyle.Flat, BackColor = primary ? Primary : Color.White, ForeColor = primary ? Color.White : Text, Margin = new Padding(0,0,8,0), Cursor = Cursors.Hand };
            button.FlatAppearance.BorderColor = primary ? Primary : Border;
            button.Click += (s,e) => action();
            return button;
        }
        public static DataGridView Grid()
        {
            var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, EnableHeadersVisualStyles = false, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, GridColor = Border, AutoGenerateColumns = true };
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Background, ForeColor = Secondary, Font = new Font("Segoe UI",9,FontStyle.Bold), Padding = new Padding(8) };
            grid.ColumnHeadersHeight = 44;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI",10), ForeColor = Text, BackColor = Color.White, SelectionBackColor = Color.FromArgb(219,234,254), SelectionForeColor = Text, Padding = new Padding(8,3,8,3), NullValue = "—" };
            grid.RowTemplate.Height = 44;
            return grid;
        }
    }
}
