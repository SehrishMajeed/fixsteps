using System;
using System.Drawing;
using System.Windows.Forms;
using FixSteps.BLL;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.Forms.Shared
{
    public sealed class LoginForm : BaseForm
    {
        private readonly TextBox _username = new TextBox { Dock = DockStyle.Top, AccessibleName = "Username", BorderStyle = BorderStyle.FixedSingle, Font = Theme.BodyFont };
        private readonly TextBox _password = new TextBox { Dock = DockStyle.Top, UseSystemPasswordChar = true, AccessibleName = "Password", BorderStyle = BorderStyle.FixedSingle, Font = Theme.BodyFont };
        private readonly Label _message = new Label { Dock = DockStyle.Fill, ForeColor = Theme.Error, Font = Theme.CaptionFont };
        public UserSession Session { get; private set; }

        public LoginForm()
        {
            Text = "FixSteps — Sign in";
            MinimumSize = Size.Empty;
            Size = new Size(460, 480);
            MinimumSize = Size;
            MaximumSize = Size;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Padding = new Padding(Theme.SpaceXL);

            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Surface,
                Padding = new Padding(Theme.Space2XL, Theme.SpaceXL, Theme.Space2XL, Theme.SpaceXL)
            };
            card.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            var brand = new Panel { Dock = DockStyle.Top, Height = 64 };
            brand.Paint += (s, e) =>
            {
                Theme.DrawLogoSymbol(e.Graphics, new Rectangle(0, 6, 40, 40));
                TextRenderer.DrawText(e.Graphics, "FixSteps", new Font("Segoe UI", 18f, FontStyle.Bold),
                    new Point(52, 4), Theme.Text);
                TextRenderer.DrawText(e.Graphics, "From broken to fixed.", Theme.CaptionFont,
                    new Point(54, 34), Theme.Secondary);
            };

            var form = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 7,
                Padding = new Padding(0, Theme.SpaceLG, 0, 0)
            };
            foreach (int h in new[] { 24, 38, 24, 38, 48, 44 })
                form.RowStyles.Add(new RowStyle(SizeType.Absolute, h));

            var userLbl = new Label { Text = "Username", AutoSize = true, Font = Theme.BoldFont, ForeColor = Theme.Text, Margin = new Padding(0, 4, 0, 0) };
            var passLbl = new Label { Text = "Password", AutoSize = true, Font = Theme.BoldFont, ForeColor = Theme.Text, Margin = new Padding(0, 4, 0, 0) };
            var login = Theme.Button("Sign &in", SignIn, ButtonVariant.Primary);
            login.Dock = DockStyle.Top;
            login.Height = 38;
            login.Margin = new Padding(0, Theme.SpaceSM, 0, 0);

            form.Controls.Add(userLbl, 0, 0);
            form.Controls.Add(_username, 0, 1);
            form.Controls.Add(passLbl, 0, 2);
            form.Controls.Add(_password, 0, 3);
            form.Controls.Add(login, 0, 4);
            form.Controls.Add(_message, 0, 5);

            card.Controls.Add(form);
            card.Controls.Add(brand);
            Controls.Add(card);
            AcceptButton = login;
        }

        private void SignIn()
        {
            _message.Text = "";
            try
            {
                Session = new AuthService().Login(_username.Text, _password.Text);
                if (Session == null)
                {
                    _message.Text = "Username or password is incorrect.";
                    _password.Clear();
                    _password.Focus();
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception error)
            {
                _message.Text = Errors.Friendly(error);
            }
        }
    }
}
