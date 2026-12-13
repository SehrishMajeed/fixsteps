using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FixSteps.Helpers;

namespace FixSteps.Forms.Shared
{
    public class EditDialog : BaseForm
    {
        protected readonly TableLayoutPanel Fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            AutoScroll = true,
            Padding = new Padding(Theme.SpaceXL, Theme.SpaceLG, Theme.SpaceXL, Theme.SpaceMD),
            BackColor = Theme.Surface
        };
        protected readonly Dictionary<string, Control> Inputs = new Dictionary<string, Control>();
        private readonly ErrorProvider _errors;
        private readonly Label _error = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 44,
            Padding = new Padding(Theme.SpaceXL, Theme.SpaceXS, Theme.SpaceXL, Theme.SpaceXS),
            ForeColor = Theme.Error,
            BackColor = Theme.Surface,
            Font = Theme.CaptionFont
        };

        public EditDialog(string title, string subtitle = "Complete the fields below and save your changes.")
        {
            Text = title;
            Size = new Size(640, 620);
            MinimumSize = new Size(560, 480);
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Theme.Surface;

            Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
            Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _errors = new ErrorProvider { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };

            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Theme.Background,
                Padding = new Padding(Theme.SpaceXL, 12, Theme.SpaceXL, 12)
            };
            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent
            };
            var save = Theme.Button("&Save", SaveClicked, ButtonVariant.Primary);
            var cancel = Theme.Button("Cancel", () => Close(), ButtonVariant.Secondary);
            save.Margin = new Padding(0);
            cancel.Margin = new Padding(0, 0, Theme.SpaceSM, 0);
            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);
            footer.Controls.Add(buttons);

            AcceptButton = save;
            CancelButton = cancel;

            Controls.Add(Fields);
            Controls.Add(_error);
            Controls.Add(footer);
            Controls.Add(Heading(title, subtitle));
        }

        protected void Field(string key, string label, Control input)
        {
            int row = Fields.RowCount++;
            bool multi = input is TextBox && ((TextBox)input).Multiline;
            Fields.RowStyles.Add(new RowStyle(SizeType.Absolute, multi ? 84 : 44));
            Fields.Controls.Add(new Label
            {
                Text = label,
                AutoSize = true,
                Font = Theme.BoldFont,
                ForeColor = Theme.Text,
                Padding = new Padding(0, 6, 0, 0)
            }, 0, row);

            input.Dock = DockStyle.Top;
            input.Font = Theme.BodyFont;
            input.Margin = new Padding(0, 2, Theme.SpaceMD, 2);
            input.AccessibleName = label;
            input.TabIndex = row;
            Fields.Controls.Add(input, 1, row);
            Inputs[key] = input;
        }

        protected TextBox TextField(string key, string label, string value = "", bool multiline = false)
        {
            var input = new TextBox
            {
                Text = value ?? "",
                Multiline = multiline,
                Height = multiline ? 68 : 28,
                BorderStyle = BorderStyle.FixedSingle
            };
            Field(key, label, input);
            return input;
        }

        protected MaskedTextBox MaskedField(string key, string label, string mask, string value = "")
        {
            var input = new MaskedTextBox
            {
                Mask = mask,
                Text = value ?? "",
                Height = 28,
                BorderStyle = BorderStyle.FixedSingle,
                PromptChar = '_'
            };
            Field(key, label, input);
            return input;
        }

        protected string Value(string key) { return Inputs[key].Text; }
        protected virtual void SaveRecord() { }

        private void SaveClicked()
        {
            _errors.Clear();
            _error.Text = "";
            try
            {
                SaveRecord();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception error)
            {
                _error.Text = Errors.Friendly(error);
                var validation = error as ValidationException;
                if (validation != null && Inputs.ContainsKey(validation.Field))
                {
                    var control = Inputs[validation.Field];
                    _errors.SetError(control, error.Message);
                    control.Focus();
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _errors.Dispose();
            base.Dispose(disposing);
        }
    }
}
