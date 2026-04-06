using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MeTVePlayout.Models;
using MeTVePlayout.Services;

namespace MeTVePlayout.UI
{
    public class AccountLoginForm : Form
    {
        private readonly AccountService _accountService;
        private readonly BrandingService _branding;
        private readonly string _windowsUserName;

        private ListView _accountList;
        private Label _statusLabel;
        private TextBox _signInLoginText;
        private TextBox _signInPasswordText;
        private TextBox _signUpDisplayText;
        private TextBox _signUpUserText;
        private TextBox _signUpEmailText;
        private TextBox _signUpPasswordText;
        private TextBox _signUpConfirmText;
        private CheckBox _linkWindowsCheck;
        private CheckBox _proEditionCheck;

        public AccountLoginForm(AccountService accountService, BrandingService branding, string windowsUserName)
        {
            _accountService = accountService;
            _branding = branding;
            _windowsUserName = windowsUserName;

            AuthenticatedAccount = null;

            Font = new Font("Tahoma", 9F, FontStyle.Regular);
            Text = "MeTVe Pro Accounts";
            Width = 980;
            Height = 660;
            MinimumSize = new Size(900, 620);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(8, 24, 38);
            ForeColor = Color.White;

            BuildInterface();
            LoadAccounts();
        }

        public OperatorAccount AuthenticatedAccount { get; private set; }

        private void BuildInterface()
        {
            var root = new SplitContainer();
            root.Dock = DockStyle.Fill;
            root.SplitterDistance = 360;
            Controls.Add(root);

            var left = new Panel();
            left.Dock = DockStyle.Fill;
            left.Padding = new Padding(12);
            root.Panel1.Controls.Add(left);

            var banner = new PictureBox();
            banner.Dock = DockStyle.Top;
            banner.Height = 138;
            banner.SizeMode = PictureBoxSizeMode.Zoom;
            banner.Image = _branding.Banner;
            left.Controls.Add(banner);

            var intro = new Label();
            intro.Dock = DockStyle.Top;
            intro.Height = 110;
            intro.Padding = new Padding(2, 12, 2, 8);
            intro.Text = "MeTVe Pro Accounts\r\nSign in, create a new account, or use your Windows user to open the full-version demo console.\r\n\r\nWindows user detected: " + (_windowsUserName ?? "Unavailable");
            left.Controls.Add(intro);

            _accountList = new ListView();
            _accountList.View = View.Details;
            _accountList.FullRowSelect = true;
            _accountList.GridLines = true;
            _accountList.HideSelection = false;
            _accountList.Dock = DockStyle.Fill;
            _accountList.BackColor = Color.FromArgb(12, 40, 60);
            _accountList.ForeColor = Color.White;
            _accountList.Columns.Add("User", 110);
            _accountList.Columns.Add("Edition", 110);
            _accountList.Columns.Add("Windows", 75);
            _accountList.Columns.Add("Roles", 230);
            _accountList.DoubleClick += delegate { PopulateSignInFromSelection(); };
            left.Controls.Add(_accountList);

            var right = new Panel();
            right.Dock = DockStyle.Fill;
            right.Padding = new Padding(12);
            root.Panel2.Controls.Add(right);

            var tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            right.Controls.Add(tabs);

            var signInPage = new TabPage("Sign In");
            signInPage.BackColor = Color.FromArgb(8, 24, 38);
            signInPage.ForeColor = Color.White;
            signInPage.Controls.Add(BuildSignInPanel());
            tabs.TabPages.Add(signInPage);

            var signUpPage = new TabPage("Sign Up");
            signUpPage.BackColor = Color.FromArgb(8, 24, 38);
            signUpPage.ForeColor = Color.White;
            signUpPage.Controls.Add(BuildSignUpPanel());
            tabs.TabPages.Add(signUpPage);

            _statusLabel = new Label();
            _statusLabel.Dock = DockStyle.Bottom;
            _statusLabel.Height = 48;
            _statusLabel.Padding = new Padding(8);
            _statusLabel.ForeColor = Color.FromArgb(226, 247, 255);
            _statusLabel.Text = "Demo sign-in: metvepro / metvepro or Windows Login for a linked MeTVe Pro full-version account.";
            Controls.Add(_statusLabel);
        }

        private Control BuildSignInPanel()
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;

            panel.Controls.Add(CreateFieldLabel("Username or Email", 18, 24));
            _signInLoginText = CreateTextBox(18, 48, 360, false);
            panel.Controls.Add(_signInLoginText);

            panel.Controls.Add(CreateFieldLabel("Password", 18, 92));
            _signInPasswordText = CreateTextBox(18, 116, 360, true);
            panel.Controls.Add(_signInPasswordText);

            panel.Controls.Add(CreateButton("Sign In", 18, 170, delegate { SignInAccount(); }));
            panel.Controls.Add(CreateButton("Windows Login", 120, 170, delegate { SignInWindowsUser(); }));
            panel.Controls.Add(CreateButton("Cancel", 252, 170, delegate { Close(); }));

            var help = new Label();
            help.Left = 18;
            help.Top = 224;
            help.Width = 470;
            help.Height = 150;
            help.Text = "Use a seeded demo account, sign in with a linked Windows user, or double-click any account on the left to load it into the sign-in form.\r\n\r\nBuilt-in full-version demo accounts:\r\n- metvepro / metvepro\r\n- windowsdemo / windowsdemo";
            panel.Controls.Add(help);

            return panel;
        }

        private Control BuildSignUpPanel()
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;

            panel.Controls.Add(CreateFieldLabel("Display Name", 18, 18));
            _signUpDisplayText = CreateTextBox(18, 42, 360, false);
            panel.Controls.Add(_signUpDisplayText);

            panel.Controls.Add(CreateFieldLabel("Username", 18, 80));
            _signUpUserText = CreateTextBox(18, 104, 220, false);
            panel.Controls.Add(_signUpUserText);

            panel.Controls.Add(CreateFieldLabel("Email", 18, 142));
            _signUpEmailText = CreateTextBox(18, 166, 320, false);
            panel.Controls.Add(_signUpEmailText);

            panel.Controls.Add(CreateFieldLabel("Password", 18, 204));
            _signUpPasswordText = CreateTextBox(18, 228, 220, true);
            panel.Controls.Add(_signUpPasswordText);

            panel.Controls.Add(CreateFieldLabel("Confirm Password", 18, 266));
            _signUpConfirmText = CreateTextBox(18, 290, 220, true);
            panel.Controls.Add(_signUpConfirmText);

            _linkWindowsCheck = new CheckBox();
            _linkWindowsCheck.Left = 18;
            _linkWindowsCheck.Top = 334;
            _linkWindowsCheck.Width = 360;
            _linkWindowsCheck.ForeColor = Color.White;
            _linkWindowsCheck.Text = "Link this account to Windows user: " + (_windowsUserName ?? "Unavailable");
            _linkWindowsCheck.Checked = !string.IsNullOrEmpty(_windowsUserName);
            panel.Controls.Add(_linkWindowsCheck);

            _proEditionCheck = new CheckBox();
            _proEditionCheck.Left = 18;
            _proEditionCheck.Top = 362;
            _proEditionCheck.Width = 280;
            _proEditionCheck.ForeColor = Color.White;
            _proEditionCheck.Text = "Create MeTVe Pro Full account";
            _proEditionCheck.Checked = true;
            panel.Controls.Add(_proEditionCheck);

            panel.Controls.Add(CreateButton("Create Account", 18, 410, delegate { SignUpAccount(); }));
            panel.Controls.Add(CreateButton("Windows Pro", 152, 410, delegate { SignInWindowsUser(); }));

            return panel;
        }

        private Label CreateFieldLabel(string text, int left, int top)
        {
            var label = new Label();
            label.Text = text;
            label.Left = left;
            label.Top = top;
            label.Width = 220;
            label.ForeColor = Color.White;
            return label;
        }

        private TextBox CreateTextBox(int left, int top, int width, bool password)
        {
            var box = new TextBox();
            box.Left = left;
            box.Top = top;
            box.Width = width;
            if (password)
            {
                box.PasswordChar = '*';
            }

            return box;
        }

        private Button CreateButton(string text, int left, int top, EventHandler click)
        {
            var button = new Button();
            button.Text = text;
            button.Left = left;
            button.Top = top;
            button.Width = 108;
            button.Height = 28;
            button.Click += click;
            return button;
        }

        private void LoadAccounts()
        {
            _accountList.BeginUpdate();
            _accountList.Items.Clear();
            foreach (var account in _accountService.GetAccounts())
            {
                var item = new ListViewItem(account.UserName);
                item.SubItems.Add(account.Edition);
                item.SubItems.Add(account.WindowsLinked ? "Yes" : "No");
                item.SubItems.Add(account.Roles);
                item.Tag = account.UserName;
                if (account.IsBuiltIn)
                {
                    item.BackColor = Color.FromArgb(80, 20, 62, 86);
                }

                _accountList.Items.Add(item);
            }

            _accountList.EndUpdate();

            if (string.IsNullOrEmpty(_signInLoginText.Text))
            {
                _signInLoginText.Text = "metvepro";
            }

            if (string.IsNullOrEmpty(_signUpDisplayText.Text) && !string.IsNullOrEmpty(_windowsUserName))
            {
                _signUpDisplayText.Text = _windowsUserName;
                _signUpUserText.Text = new string((_windowsUserName ?? string.Empty).Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
                _signUpEmailText.Text = _signUpUserText.Text + "@metve.local";
            }
        }

        private void PopulateSignInFromSelection()
        {
            if (_accountList.SelectedItems.Count == 0)
            {
                return;
            }

            _signInLoginText.Text = Convert.ToString(_accountList.SelectedItems[0].Tag);
            _signInPasswordText.Focus();
        }

        private void SignInAccount()
        {
            OperatorAccount account;
            string message;
            if (_accountService.TrySignIn(_signInLoginText.Text, _signInPasswordText.Text, out account, out message))
            {
                AuthenticatedAccount = account;
                _statusLabel.Text = message;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            _statusLabel.Text = message;
        }

        private void SignInWindowsUser()
        {
            OperatorAccount account;
            string message;
            if (_accountService.TrySignInWindowsUser(_windowsUserName, out account, out message))
            {
                AuthenticatedAccount = account;
                _statusLabel.Text = message;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            _statusLabel.Text = message;
        }

        private void SignUpAccount()
        {
            if (!string.Equals(_signUpPasswordText.Text, _signUpConfirmText.Text, StringComparison.Ordinal))
            {
                _statusLabel.Text = "Password confirmation does not match.";
                return;
            }

            OperatorAccount account;
            string message;
            if (_accountService.SignUp(_signUpDisplayText.Text, _signUpUserText.Text, _signUpEmailText.Text, _signUpPasswordText.Text, _linkWindowsCheck.Checked, _windowsUserName, _proEditionCheck.Checked, out account, out message))
            {
                AuthenticatedAccount = account;
                _statusLabel.Text = message;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            _statusLabel.Text = message;
        }
    }
}
