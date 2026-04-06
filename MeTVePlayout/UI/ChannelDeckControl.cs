using System;
using System.Drawing;
using System.Windows.Forms;
using MeTVePlayout.Models;

namespace MeTVePlayout.UI
{
    public class ChannelActionEventArgs : EventArgs
    {
        public ChannelActionEventArgs(string channelId, string actionName)
        {
            ChannelId = channelId;
            ActionName = actionName;
        }

        public string ChannelId { get; private set; }
        public string ActionName { get; private set; }
    }

    public class ChannelDeckControl : UserControl
    {
        private readonly Label _titleLabel;
        private readonly Label _tagLabel;
        private readonly Label _currentLabel;
        private readonly Label _nextLabel;
        private readonly Label _modeLabel;
        private readonly Label _metricsLabel;
        private readonly Label _outputLabel;
        private readonly ProgressBar _progressBar;
        private readonly Button _liveButton;
        private readonly Button _newsButton;
        private readonly Button _backupButton;
        private readonly Panel _accentPanel;
        private bool _selected;
        private string _channelId;

        public ChannelDeckControl()
        {
            Width = 330;
            Height = 208;
            Margin = new Padding(10);
            Padding = new Padding(10);
            BackColor = Color.FromArgb(14, 39, 58);
            ForeColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;

            _accentPanel = new Panel();
            _accentPanel.Dock = DockStyle.Top;
            _accentPanel.Height = 5;
            _accentPanel.BackColor = Color.FromArgb(86, 216, 255);
            Controls.Add(_accentPanel);

            _titleLabel = CreateLabel(new Font("Tahoma", 12F, FontStyle.Bold), 18, 18, 280, 24);
            _tagLabel = CreateLabel(new Font("Tahoma", 8.5F, FontStyle.Regular), 18, 46, 300, 18);
            _modeLabel = CreateLabel(new Font("Tahoma", 8.25F, FontStyle.Bold), 18, 69, 180, 18);
            _currentLabel = CreateLabel(new Font("Tahoma", 9F, FontStyle.Bold), 18, 94, 290, 18);
            _nextLabel = CreateLabel(new Font("Tahoma", 8.25F, FontStyle.Regular), 18, 117, 290, 18);
            _metricsLabel = CreateLabel(new Font("Tahoma", 8.25F, FontStyle.Regular), 18, 140, 290, 18);
            _outputLabel = CreateLabel(new Font("Tahoma", 7.5F, FontStyle.Regular), 18, 160, 290, 18);

            _progressBar = new ProgressBar();
            _progressBar.Left = 18;
            _progressBar.Top = 182;
            _progressBar.Width = 185;
            _progressBar.Height = 14;
            Controls.Add(_progressBar);

            _liveButton = CreateButton("Live", 214, 178, 34);
            _newsButton = CreateButton("News", 252, 178, 34);
            _backupButton = CreateButton("Backup", 290, 178, 34);

            _liveButton.Click += delegate { RaiseAction("live"); };
            _newsButton.Click += delegate { RaiseAction("emergency"); };
            _backupButton.Click += delegate { RaiseAction("backup"); };

            RegisterSelectRelay(this);
        }

        public event EventHandler SelectedCard;
        public event EventHandler<ChannelActionEventArgs> ActionRequested;

        public bool Selected
        {
            get { return _selected; }
            set
            {
                _selected = value;
                Invalidate();
            }
        }

        public string ChannelId
        {
            get { return _channelId; }
        }

        public void SetState(Channel channel, ChannelRuntimeState state)
        {
            _channelId = channel.Id;
            _titleLabel.Text = channel.Name;
            _tagLabel.Text = channel.Tagline;
            _currentLabel.Text = "Now: " + state.CurrentTitle;
            _nextLabel.Text = "Next: " + state.NextTitle;
            _metricsLabel.Text = "Viewers " + state.Viewers + " | Peak " + state.PeakViewers + " | Engage " + state.EngagementScore.ToString("0.0") + "%";
            _outputLabel.Text = state.OutputLabel;
            _modeLabel.Text = BuildModeText(channel, state);

            int duration = state.DurationSeconds <= 0 ? 1 : state.DurationSeconds;
            int progress = state.PositionSeconds < 0 ? 0 : state.PositionSeconds;
            if (progress > duration)
            {
                progress = duration;
            }

            _progressBar.Maximum = duration;
            _progressBar.Value = progress;

            if (state.IsEmergency)
            {
                _accentPanel.BackColor = Color.FromArgb(255, 95, 90);
            }
            else if (state.IsLive)
            {
                _accentPanel.BackColor = Color.FromArgb(255, 204, 76);
            }
            else if (state.IsBackup)
            {
                _accentPanel.BackColor = Color.FromArgb(180, 200, 220);
            }
            else
            {
                _accentPanel.BackColor = Color.FromArgb(86, 216, 255);
            }

            _backupButton.BackColor = state.IsBackup ? Color.FromArgb(198, 225, 242) : Color.FromArgb(224, 245, 255);
            _newsButton.BackColor = state.IsEmergency ? Color.FromArgb(255, 221, 221) : Color.FromArgb(224, 245, 255);
            _liveButton.BackColor = state.IsLive ? Color.FromArgb(255, 241, 199) : Color.FromArgb(224, 245, 255);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var brush = new SolidBrush(Color.FromArgb(18, 54, 77)))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }

            Color borderColor = _selected ? Color.White : Color.FromArgb(62, 126, 165);
            ControlPaint.DrawBorder(e.Graphics, ClientRectangle, borderColor, ButtonBorderStyle.Solid);
        }

        private string BuildModeText(Channel channel, ChannelRuntimeState state)
        {
            string prefix = state.ChannelClockUtc.ToString("HH:mm:ss") + " | " + channel.AspectMode + " | ";
            if (state.IsEmergency)
            {
                return prefix + "EMERGENCY";
            }

            if (state.IsLive)
            {
                return prefix + "LIVE ASSIST";
            }

            if (state.IsBackup)
            {
                return prefix + "BACKUP";
            }

            if (state.UsingFiller)
            {
                return prefix + "FILLER SAFE";
            }

            return prefix + "AUTOMATED";
        }

        private Label CreateLabel(Font font, int x, int y, int width, int height)
        {
            var label = new Label();
            label.Font = font;
            label.Left = x;
            label.Top = y;
            label.Width = width;
            label.Height = height;
            label.ForeColor = Color.White;
            label.BackColor = Color.Transparent;
            Controls.Add(label);
            RegisterSelectRelay(label);
            return label;
        }

        private Button CreateButton(string text, int left, int top, int width)
        {
            var button = new Button();
            button.Text = text;
            button.Left = left;
            button.Top = top;
            button.Width = width;
            button.Height = 20;
            button.Font = new Font("Tahoma", 7F, FontStyle.Bold);
            Controls.Add(button);
            return button;
        }

        private void RegisterSelectRelay(Control control)
        {
            control.Click += delegate
            {
                if (SelectedCard != null)
                {
                    SelectedCard(this, EventArgs.Empty);
                }
            };

            foreach (Control child in control.Controls)
            {
                RegisterSelectRelay(child);
            }
        }

        private void RaiseAction(string actionName)
        {
            if (ActionRequested != null)
            {
                ActionRequested(this, new ChannelActionEventArgs(_channelId, actionName));
            }
        }
    }
}
