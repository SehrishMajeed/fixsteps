using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using FixSteps.Helpers;

namespace FixSteps.Controls
{
    public sealed class SearchTextBox : TextBox
    {
        private readonly Timer _timer = new Timer { Interval = 260 };
        private string _placeholder = "Search records…";
        public event EventHandler SearchChanged;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr parameter, string text);

        public string Placeholder
        {
            get { return _placeholder; }
            set
            {
                _placeholder = value ?? "Search records…";
                if (IsHandleCreated) SendMessage(Handle, 0x1501, new IntPtr(1), _placeholder);
            }
        }

        public SearchTextBox()
        {
            Width = 260;
            Font = Theme.BodyFont;
            BorderStyle = BorderStyle.FixedSingle;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            AccessibleName = "Search records";
            _timer.Tick += (s, e) => { _timer.Stop(); SearchChanged?.Invoke(this, EventArgs.Empty); };
            TextChanged += (s, e) => { _timer.Stop(); _timer.Start(); };
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape && TextLength > 0)
                {
                    Clear();
                    _timer.Stop();
                    SearchChanged?.Invoke(this, EventArgs.Empty);
                    e.Handled = true;
                }
            };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SendMessage(Handle, 0x1501, new IntPtr(1), _placeholder);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }
}
