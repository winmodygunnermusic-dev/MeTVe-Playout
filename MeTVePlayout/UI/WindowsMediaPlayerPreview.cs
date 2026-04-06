using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using MeTVePlayout.Models;

namespace MeTVePlayout.UI
{
    public class WindowsMediaPlayerPreview : UserControl
    {
        private Label _titleLabel;
        private Label _statusLabel;
        private Panel _surfacePanel;
        private Label _placeholderLabel;
        private WindowsMediaPlayerOcxHost _playerHost;

        public WindowsMediaPlayerPreview()
        {
            BackColor = Color.FromArgb(5, 22, 38);
            BuildInterface();
            InitializePlayerHost();
        }

        public bool IsSdkAvailable
        {
            get { return _playerHost != null && _playerHost.IsSdkAvailable; }
        }

        public void SetPlayback(PlaybackSourceInfo info)
        {
            if (info == null)
            {
                info = new PlaybackSourceInfo
                {
                    PlaybackEngine = "Windows Media Player SDK",
                    StatusText = "No playback source queued."
                };
            }

            string engineLabel = string.IsNullOrEmpty(info.PlaybackEngine) ? "Windows Media Player SDK" : info.PlaybackEngine;
            string title = string.IsNullOrEmpty(info.Title) ? "Windows Media Player SDK Monitor" : info.Title;
            _titleLabel.Text = title + " | " + engineLabel;
            _statusLabel.Text = string.IsNullOrEmpty(info.StatusText) ? "Standby" : info.StatusText;

            if (_playerHost == null || !info.SupportsWindowsMediaPlayer || string.IsNullOrEmpty(info.SourcePath))
            {
                if (_playerHost != null)
                {
                    _playerHost.StopPlayback();
                }

                ShowPlaceholder(BuildPlaceholderText(info));
                return;
            }

            _playerHost.SyncSource(info.SourcePath, true);
            if (_playerHost.CurrentSourceActive)
            {
                _placeholderLabel.Visible = false;
                _statusLabel.Text = _playerHost.StatusText;
            }
            else
            {
                ShowPlaceholder(_playerHost.StatusText);
                _statusLabel.Text = _playerHost.StatusText;
            }
        }

        public void StopPlayback()
        {
            if (_playerHost != null)
            {
                _playerHost.StopPlayback();
            }

            ShowPlaceholder("Windows Media Player SDK monitor is standing by.");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                StopPlayback();
            }

            base.Dispose(disposing);
        }

        private void BuildInterface()
        {
            _titleLabel = new Label();
            _titleLabel.Dock = DockStyle.Top;
            _titleLabel.Height = 24;
            _titleLabel.Padding = new Padding(8, 6, 8, 0);
            _titleLabel.ForeColor = Color.White;
            _titleLabel.Text = "Windows Media Player SDK Monitor";
            Controls.Add(_titleLabel);

            _statusLabel = new Label();
            _statusLabel.Dock = DockStyle.Top;
            _statusLabel.Height = 40;
            _statusLabel.Padding = new Padding(8, 2, 8, 4);
            _statusLabel.ForeColor = Color.FromArgb(196, 228, 245);
            _statusLabel.Text = "Initializing Windows Media Player SDK...";
            Controls.Add(_statusLabel);

            _surfacePanel = new Panel();
            _surfacePanel.Dock = DockStyle.Fill;
            _surfacePanel.Padding = new Padding(6);
            _surfacePanel.BackColor = Color.FromArgb(2, 12, 20);
            Controls.Add(_surfacePanel);

            _placeholderLabel = new Label();
            _placeholderLabel.Dock = DockStyle.Fill;
            _placeholderLabel.TextAlign = ContentAlignment.MiddleCenter;
            _placeholderLabel.ForeColor = Color.FromArgb(196, 228, 245);
            _placeholderLabel.BackColor = Color.FromArgb(18, 18, 18);
            _placeholderLabel.Text = "Windows Media Player SDK monitor is standing by.";
            _surfacePanel.Controls.Add(_placeholderLabel);
        }

        private void InitializePlayerHost()
        {
            try
            {
                _playerHost = new WindowsMediaPlayerOcxHost();
                _playerHost.Dock = DockStyle.Fill;
                _playerHost.BackColor = Color.Black;
                _surfacePanel.Controls.Add(_playerHost);
                _playerHost.SendToBack();
                _playerHost.CreateControl();
                _statusLabel.Text = _playerHost.StatusText;

                if (!_playerHost.IsSdkAvailable)
                {
                    ShowPlaceholder(_playerHost.StatusText);
                }
            }
            catch (Exception ex)
            {
                _playerHost = null;
                ShowPlaceholder("Windows Media Player SDK is unavailable on this system.\r\n" + ex.Message);
                _statusLabel.Text = "Windows Media Player SDK unavailable.";
            }
        }

        private void ShowPlaceholder(string text)
        {
            _placeholderLabel.Text = string.IsNullOrEmpty(text) ? "Windows Media Player SDK monitor is standing by." : text;
            _placeholderLabel.Visible = true;
            _placeholderLabel.BringToFront();
        }

        private string BuildPlaceholderText(PlaybackSourceInfo info)
        {
            if (_playerHost == null || !_playerHost.IsSdkAvailable)
            {
                return "Windows Media Player SDK is unavailable on this system.";
            }

            if (info == null)
            {
                return "No playback source queued.";
            }

            if (string.IsNullOrEmpty(info.SourcePath))
            {
                return string.IsNullOrEmpty(info.StatusText) ? "No playback source queued." : info.StatusText;
            }

            if (!info.SupportsWindowsMediaPlayer)
            {
                return info.Title + "\r\nThis item stays on the simulated preview because it is outside the embedded WMP playback profile.";
            }

            if (!info.IsStreamSource && !File.Exists(info.SourcePath))
            {
                return info.Title + "\r\nMapped source not found: " + info.SourcePath;
            }

            return string.IsNullOrEmpty(info.StatusText) ? "Windows Media Player SDK monitor is standing by." : info.StatusText;
        }

        private sealed class WindowsMediaPlayerOcxHost : AxHost
        {
            private object _player;
            private string _loadedSource;
            private string _statusText;
            private bool _sdkAvailable;
            private bool _currentSourceActive;

            public WindowsMediaPlayerOcxHost()
                : base("6BF52A52-394A-11d3-B153-00C04F79FAA6")
            {
            }

            public bool IsSdkAvailable
            {
                get { return _sdkAvailable; }
            }

            public bool CurrentSourceActive
            {
                get { return _currentSourceActive; }
            }

            public string StatusText
            {
                get { return _statusText ?? string.Empty; }
            }

            protected override void AttachInterfaces()
            {
                try
                {
                    _player = GetOcx();
                    _sdkAvailable = _player != null;
                    ConfigurePlayer();
                    _statusText = _sdkAvailable ? "Windows Media Player SDK ready." : "Windows Media Player SDK unavailable.";
                }
                catch (Exception ex)
                {
                    _player = null;
                    _sdkAvailable = false;
                    _currentSourceActive = false;
                    _statusText = "Windows Media Player SDK unavailable: " + ex.Message;
                }
            }

            protected override void CreateSink()
            {
            }

            protected override void DetachSink()
            {
            }

            protected override void OnHandleCreated(EventArgs e)
            {
                try
                {
                    base.OnHandleCreated(e);
                }
                catch (Exception ex)
                {
                    _player = null;
                    _sdkAvailable = false;
                    _currentSourceActive = false;
                    _statusText = "Windows Media Player SDK unavailable: " + ex.Message;
                }
            }

            public void SyncSource(string sourcePath, bool autoPlay)
            {
                if (!_sdkAvailable || _player == null)
                {
                    _currentSourceActive = false;
                    _statusText = "Windows Media Player SDK is unavailable.";
                    return;
                }

                string normalized = (sourcePath ?? string.Empty).Trim();
                if (string.Equals(_loadedSource, normalized, StringComparison.OrdinalIgnoreCase))
                {
                    if (_currentSourceActive && autoPlay)
                    {
                        Play();
                    }

                    return;
                }

                if (string.IsNullOrEmpty(normalized))
                {
                    StopPlayback();
                    _loadedSource = string.Empty;
                    _statusText = "No playback source queued.";
                    return;
                }

                bool streamSource = LooksLikeStreamSource(normalized);
                if (!streamSource && !File.Exists(normalized))
                {
                    StopPlayback();
                    _loadedSource = normalized;
                    _currentSourceActive = false;
                    _statusText = "Local media file not found: " + normalized;
                    return;
                }

                try
                {
                    SetProperty(_player, "URL", normalized);
                    _loadedSource = normalized;
                    _currentSourceActive = true;
                    _statusText = streamSource ? "Streaming source attached to Windows Media Player SDK." : "Local source attached to Windows Media Player SDK.";
                    if (autoPlay)
                    {
                        Play();
                    }
                }
                catch (Exception ex)
                {
                    _currentSourceActive = false;
                    _statusText = "Unable to load source in Windows Media Player SDK: " + ex.Message;
                }
            }

            public void StopPlayback()
            {
                if (_player == null)
                {
                    _currentSourceActive = false;
                    return;
                }

                try
                {
                    object controls = GetProperty(_player, "Ctlcontrols");
                    InvokeMethod(controls, "stop");
                }
                catch
                {
                }

                try
                {
                    SetProperty(_player, "URL", string.Empty);
                }
                catch
                {
                }

                _currentSourceActive = false;
            }

            private void Play()
            {
                try
                {
                    object controls = GetProperty(_player, "Ctlcontrols");
                    InvokeMethod(controls, "play");
                }
                catch (Exception ex)
                {
                    _currentSourceActive = false;
                    _statusText = "Windows Media Player SDK playback error: " + ex.Message;
                }
            }

            private void ConfigurePlayer()
            {
                if (_player == null)
                {
                    return;
                }

                TrySetProperty(_player, "uiMode", "none");
                TrySetProperty(_player, "stretchToFit", true);
                TrySetProperty(_player, "enableContextMenu", false);

                object settings = TryGetProperty(_player, "settings");
                if (settings != null)
                {
                    TrySetProperty(settings, "autoStart", false);
                    TrySetProperty(settings, "mute", true);
                    TrySetProperty(settings, "volume", 0);
                }
            }

            private bool LooksLikeStreamSource(string sourcePath)
            {
                string lower = sourcePath.ToLowerInvariant();
                return lower.StartsWith("http://") ||
                       lower.StartsWith("https://") ||
                       lower.StartsWith("mms://") ||
                       lower.StartsWith("rtsp://");
            }

            private static object TryGetProperty(object target, string name)
            {
                try
                {
                    return GetProperty(target, name);
                }
                catch
                {
                    return null;
                }
            }

            private static void TrySetProperty(object target, string name, object value)
            {
                try
                {
                    SetProperty(target, name, value);
                }
                catch
                {
                }
            }

            private static object GetProperty(object target, string name)
            {
                return target.GetType().InvokeMember(name, BindingFlags.GetProperty, null, target, null);
            }

            private static void SetProperty(object target, string name, object value)
            {
                target.GetType().InvokeMember(name, BindingFlags.SetProperty, null, target, new object[] { value });
            }

            private static void InvokeMethod(object target, string name)
            {
                if (target == null)
                {
                    return;
                }

                target.GetType().InvokeMember(name, BindingFlags.InvokeMethod, null, target, null);
            }
        }
    }
}
