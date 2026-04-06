using System;
using System.Drawing;
using System.Windows.Forms;

namespace MeTVePlayout.UI
{
    public class OnScreenKeyboardForm : Form
    {
        private readonly TextBox _inputText;

        public OnScreenKeyboardForm(string initialText)
        {
            Text = "On Screen Keyboard";
            Width = 780;
            Height = 440;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Tahoma", 9F, FontStyle.Regular);

            _inputText = new TextBox();
            _inputText.Dock = DockStyle.Top;
            _inputText.Height = 28;
            _inputText.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            _inputText.Text = initialText ?? string.Empty;
            Controls.Add(_inputText);

            var tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            tabs.TabPages.Add(BuildKeyboardPage("English", new[]
            {
                "1234567890",
                "QWERTYUIOP",
                "ASDFGHJKL",
                "ZXCVBNM"
            }));
            tabs.TabPages.Add(BuildKeyboardPage("Arabic", new[]
            {
                "١٢٣٤٥٦٧٨٩٠",
                "ضصثقفغعهخحج",
                "شسيبلاتنمكط",
                "ئءؤرلاىةوزظ"
            }));
            Controls.Add(tabs);

            var actions = new Panel();
            actions.Dock = DockStyle.Bottom;
            actions.Height = 44;

            actions.Controls.Add(CreateActionButton("Space", 12, delegate { _inputText.SelectedText = " "; }));
            actions.Controls.Add(CreateActionButton("Backspace", 102, delegate
            {
                if (_inputText.TextLength > 0 && _inputText.SelectionStart > 0)
                {
                    int index = _inputText.SelectionStart - 1;
                    _inputText.Text = _inputText.Text.Remove(index, 1);
                    _inputText.SelectionStart = index;
                }
            }));
            actions.Controls.Add(CreateActionButton("Clear", 212, delegate { _inputText.Clear(); }));
            actions.Controls.Add(CreateActionButton("OK", 302, delegate { ResultText = _inputText.Text; DialogResult = DialogResult.OK; Close(); }));
            actions.Controls.Add(CreateActionButton("Cancel", 392, delegate { DialogResult = DialogResult.Cancel; Close(); }));
            Controls.Add(actions);
        }

        public string ResultText { get; private set; }

        private TabPage BuildKeyboardPage(string title, string[] rows)
        {
            var page = new TabPage(title);
            page.BackColor = Color.FromArgb(235, 244, 249);

            int y = 18;
            foreach (string row in rows)
            {
                int x = 18;
                foreach (char value in row)
                {
                    var button = new Button();
                    string keyText = value.ToString();
                    button.Text = keyText;
                    button.Left = x;
                    button.Top = y;
                    button.Width = 50;
                    button.Height = 44;
                    button.Font = new Font("Tahoma", 11F, FontStyle.Bold);
                    button.Click += delegate { _inputText.SelectedText = keyText; };
                    page.Controls.Add(button);
                    x += 54;
                }
                y += 52;
            }

            return page;
        }

        private Control CreateActionButton(string text, int left, EventHandler click)
        {
            var button = new Button();
            button.Text = text;
            button.Left = left;
            button.Top = 8;
            button.Width = 90;
            button.Height = 26;
            button.Click += click;
            return button;
        }
    }
}
