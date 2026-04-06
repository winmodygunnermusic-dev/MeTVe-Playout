using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using MeTVePlayout.Models;
using MeTVePlayout.Services;

namespace MeTVePlayout.UI
{
    public class OverlayPositionChangedEventArgs : System.EventArgs
    {
        public OverlayPositionChangedEventArgs(string target, Point location)
        {
            Target = target;
            Location = location;
        }

        public string Target { get; private set; }
        public Point Location { get; private set; }
    }

    public class PreviewSurface : Control
    {
        private readonly BrandingService _branding;
        private Channel _channel;
        private ChannelRuntimeState _runtime;
        private IList<OverlayActivation> _overlays;
        private TitleEvent _titleEvent;
        private SmsPollSession _poll;
        private IList<ViewerMeter> _meters;
        private SmsMessage _latestSms;
        private IList<SongItem> _topSongs;
        private OutputProfile _outputProfile;
        private string _dragTarget;
        private Point _dragOffset;
        private Rectangle _clockRect;
        private Rectangle _logoRect;
        private Rectangle _graphRect;

        public PreviewSurface(BrandingService branding)
        {
            _branding = branding;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(5, 22, 38);
            ForeColor = Color.White;
            Font = new Font("Tahoma", 9F, FontStyle.Regular);
            _overlays = new List<OverlayActivation>();
            _meters = new List<ViewerMeter>();
            _topSongs = new List<SongItem>();
        }

        public event System.EventHandler<OverlayPositionChangedEventArgs> OverlayPositionChanged;

        public void SetState(Channel channel, ChannelRuntimeState runtime, IList<OverlayActivation> overlays, TitleEvent titleEvent, SmsPollSession poll, IList<ViewerMeter> meters, SmsMessage latestSms, IList<SongItem> topSongs, OutputProfile outputProfile)
        {
            _channel = channel;
            _runtime = runtime;
            _overlays = overlays ?? new List<OverlayActivation>();
            _titleEvent = titleEvent;
            _poll = poll;
            _meters = meters ?? new List<ViewerMeter>();
            _latestSms = latestSms;
            _topSongs = topSongs ?? new List<SongItem>();
            _outputProfile = outputProfile;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (_branding.Background != null)
            {
                e.Graphics.DrawImage(_branding.Background, ClientRectangle);
            }
            else
            {
                using (var gradient = new LinearGradientBrush(ClientRectangle, Color.FromArgb(10, 44, 68), Color.FromArgb(22, 116, 176), 25f))
                {
                    e.Graphics.FillRectangle(gradient, ClientRectangle);
                }
            }

            using (var overlayBrush = new SolidBrush(Color.FromArgb(145, 0, 22, 35)))
            {
                e.Graphics.FillRectangle(overlayBrush, ClientRectangle);
            }

            if (_channel == null || _runtime == null)
            {
                DrawCenteredText(e.Graphics, "Select a channel to preview output", new Rectangle(0, 0, Width, Height));
                return;
            }

            CalculateDragRectangles();

            Rectangle safeArea = GetSafeArea();
            using (var pen = new Pen(Color.FromArgb(180, 255, 255, 255), 2f))
            {
                e.Graphics.DrawRectangle(pen, safeArea);
            }
            using (var pen = new Pen(Color.FromArgb(110, 200, 230, 255), 1f))
            {
                var inner = Rectangle.Inflate(safeArea, -36, -28);
                e.Graphics.DrawRectangle(pen, inner);
            }

            using (var titleBrush = new SolidBrush(Color.White))
            {
                e.Graphics.DrawString(_channel.Name, new Font("Tahoma", 18F, FontStyle.Bold), titleBrush, new PointF(20, 18));
                e.Graphics.DrawString(_channel.Tagline, new Font("Tahoma", 9F, FontStyle.Regular), titleBrush, new PointF(20, 50));
                e.Graphics.DrawString("Aspect " + _channel.AspectMode + "  |  " + _runtime.ChannelClockUtc.ToString("HH:mm:ss"), new Font("Tahoma", 9F, FontStyle.Bold), titleBrush, new PointF(20, 72));
            }

            string badge = _runtime.IsEmergency ? "EMERGENCY" : (_runtime.IsLive ? "LIVE ASSIST" : (_runtime.IsBackup ? "BACKUP" : "AUTOMATED"));
            DrawBadge(e.Graphics, badge, 20, 100, _runtime.IsEmergency ? Color.FromArgb(255, 74, 74) : (_runtime.IsLive ? Color.FromArgb(255, 193, 56) : Color.FromArgb(86, 216, 255)));

            using (var shadow = new SolidBrush(Color.FromArgb(170, 0, 0, 0)))
            {
                e.Graphics.FillRectangle(shadow, new Rectangle(16, Height - 122, Width - 32, 92));
            }

            using (var titleFont = new Font("Tahoma", 16F, FontStyle.Bold))
            using (var bodyFont = new Font("Tahoma", 10F, FontStyle.Regular))
            using (var brush = new SolidBrush(Color.White))
            {
                e.Graphics.DrawString(_runtime.CurrentTitle, titleFont, brush, new RectangleF(28, Height - 114, Width - 56, 28));
                e.Graphics.DrawString("Next: " + _runtime.NextTitle, bodyFont, brush, new RectangleF(28, Height - 82, Width - 56, 20));
                e.Graphics.DrawString("Viewers " + _runtime.Viewers + "  |  Engagement " + _runtime.EngagementScore.ToString("0.0") + "%  |  " + _runtime.OutputLabel, bodyFont, brush, new RectangleF(28, Height - 58, Width - 56, 20));
                e.Graphics.DrawString(_runtime.ActiveInputLabel + "  |  " + _runtime.StreamingStatus, bodyFont, brush, new RectangleF(28, Height - 38, Width - 56, 18));
            }

            DrawProgress(e.Graphics);
            DrawOverlays(e.Graphics);
            DrawMeters(e.Graphics, safeArea);
            DrawPollChart(e.Graphics, safeArea);
            DrawTopSongsChart(e.Graphics, safeArea);
            DrawTitleOverlay(e.Graphics, safeArea);
            DrawSmsCrawl(e.Graphics);
            DrawBannerLine(e.Graphics);
            DrawClockAndLogo(e.Graphics);
            DrawNewSmsIndicator(e.Graphics);
        }

        private Rectangle GetSafeArea()
        {
            int padding = 36;
            Rectangle baseRect = new Rectangle(padding, 132, Width - (padding * 2), Height - 290);
            if (_channel != null && _channel.AspectMode == "4:3")
            {
                int desiredWidth = (baseRect.Height * 4) / 3;
                if (desiredWidth < baseRect.Width)
                {
                    int x = baseRect.Left + ((baseRect.Width - desiredWidth) / 2);
                    baseRect = new Rectangle(x, baseRect.Top, desiredWidth, baseRect.Height);
                }
            }

            return baseRect;
        }

        private void DrawOverlays(Graphics graphics)
        {
            if (_overlays == null || _overlays.Count == 0)
            {
                return;
            }

            int x = Width - 230;
            int y = 22;
            foreach (var overlay in _overlays.Take(5))
            {
                DrawBadge(graphics, overlay.Text, x, y, Color.FromArgb(125, 228, 255));
                y += 32;
            }
        }

        private void DrawBadge(Graphics graphics, string text, int x, int y, Color color)
        {
            using (var back = new SolidBrush(Color.FromArgb(220, color)))
            using (var textBrush = new SolidBrush(Color.FromArgb(5, 24, 36)))
            {
                SizeF size = graphics.MeasureString(text, new Font("Tahoma", 8.5F, FontStyle.Bold));
                Rectangle rect = new Rectangle(x, y, (int)size.Width + 22, 24);
                graphics.FillRectangle(back, rect);
                graphics.DrawString(text, new Font("Tahoma", 8.5F, FontStyle.Bold), textBrush, new PointF(x + 11, y + 4));
            }
        }

        private void DrawProgress(Graphics graphics)
        {
            if (_runtime == null)
            {
                return;
            }

            int duration = _runtime.DurationSeconds <= 0 ? 1 : _runtime.DurationSeconds;
            float fraction = _runtime.PositionSeconds / (float)duration;
            if (fraction < 0f)
            {
                fraction = 0f;
            }

            if (fraction > 1f)
            {
                fraction = 1f;
            }

            Rectangle bar = new Rectangle(28, Height - 26, Width - 56, 10);
            using (var back = new SolidBrush(Color.FromArgb(70, 255, 255, 255)))
            using (var fill = new SolidBrush(Color.FromArgb(88, 230, 255)))
            {
                graphics.FillRectangle(back, bar);
                graphics.FillRectangle(fill, new Rectangle(bar.Left, bar.Top, (int)(bar.Width * fraction), bar.Height));
            }
        }

        private void DrawTitleOverlay(Graphics graphics, Rectangle safeArea)
        {
            if (_titleEvent == null || !_titleEvent.Active)
            {
                return;
            }

            Rectangle box = new Rectangle(safeArea.Left + 18, safeArea.Bottom - 86, safeArea.Width - 36, 62);
            using (var back = new SolidBrush(Color.FromArgb(188, 6, 25, 38)))
            using (var edge = new Pen(Color.FromArgb(140, 86, 216, 255), 1f))
            using (var headlineBrush = new SolidBrush(Color.White))
            using (var subBrush = new SolidBrush(Color.FromArgb(221, 242, 255)))
            {
                graphics.FillRectangle(back, box);
                graphics.DrawRectangle(edge, box);
                graphics.DrawString(_titleEvent.Headline, new Font("Tahoma", 12F, FontStyle.Bold), headlineBrush, new RectangleF(box.Left + 12, box.Top + 8, box.Width - 24, 20));
                graphics.DrawString(_titleEvent.SubHeadline, new Font("Tahoma", 9F, FontStyle.Regular), subBrush, new RectangleF(box.Left + 12, box.Top + 31, box.Width - 24, 18));
            }
        }

        private void DrawPollChart(Graphics graphics, Rectangle safeArea)
        {
            if (_poll == null || !_poll.Active || !_poll.ShowChartOverlay || _poll.Options == null || _poll.Options.Count == 0)
            {
                return;
            }

            Rectangle chart = new Rectangle(safeArea.Right - 230, safeArea.Top + 18, 200, 118);
            using (var back = new SolidBrush(Color.FromArgb(200, 8, 27, 42)))
            using (var edge = new Pen(Color.FromArgb(140, 255, 255, 255), 1f))
            using (var textBrush = new SolidBrush(Color.White))
            {
                graphics.FillRectangle(back, chart);
                graphics.DrawRectangle(edge, chart);
                graphics.DrawString(_poll.Title, new Font("Tahoma", 8.5F, FontStyle.Bold), textBrush, new RectangleF(chart.Left + 8, chart.Top + 6, chart.Width - 16, 14));
                int totalVotes = _poll.Options.Sum(o => o.Votes);
                int y = chart.Top + 28;
                for (int i = 0; i < _poll.Options.Count; i++)
                {
                    var option = _poll.Options[i];
                    int width = totalVotes > 0 ? (int)((chart.Width - 74) * (option.Votes / (float)totalVotes)) : 0;
                    Rectangle bar = new Rectangle(chart.Left + 66, y + 2, width, 14);
                    using (var barBrush = new SolidBrush(GetChartColor(i)))
                    {
                        graphics.FillRectangle(barBrush, bar);
                    }
                    graphics.DrawString(option.Caption, new Font("Tahoma", 7.5F, FontStyle.Bold), textBrush, new PointF(chart.Left + 8, y));
                    graphics.DrawString(option.Votes.ToString(), new Font("Tahoma", 7.5F, FontStyle.Regular), textBrush, new PointF(chart.Right - 28, y));
                    y += 24;
                }
            }
        }

        private void DrawMeters(Graphics graphics, Rectangle safeArea)
        {
            if (_meters == null || _meters.Count == 0)
            {
                return;
            }

            int y = safeArea.Top + 18;
            foreach (var meter in _meters.Where(m => m.Active).Take(2))
            {
                Rectangle meterRect = new Rectangle(safeArea.Left + 16, y, 240, 42);
                using (var back = new SolidBrush(Color.FromArgb(190, 10, 32, 46)))
                using (var edge = new Pen(Color.FromArgb(120, 255, 255, 255), 1f))
                using (var leftBrush = new SolidBrush(Color.FromArgb(255, 109, 182)))
                using (var rightBrush = new SolidBrush(Color.FromArgb(112, 224, 255)))
                using (var textBrush = new SolidBrush(Color.White))
                {
                    graphics.FillRectangle(back, meterRect);
                    graphics.DrawRectangle(edge, meterRect);
                    graphics.DrawString(meter.Name, new Font("Tahoma", 8F, FontStyle.Bold), textBrush, new RectangleF(meterRect.Left + 8, meterRect.Top + 4, meterRect.Width - 16, 12));

                    Rectangle leftBar = new Rectangle(meterRect.Left + 8, meterRect.Top + 20, (meterRect.Width - 16) * meter.LeftScore / 100, 12);
                    Rectangle rightBar = new Rectangle(meterRect.Left + 8, meterRect.Top + 20, meterRect.Width - 16, 12);
                    graphics.FillRectangle(rightBrush, rightBar);
                    graphics.FillRectangle(leftBrush, leftBar);
                    graphics.DrawString(meter.LeftLabel + " " + meter.LeftScore + "%", new Font("Tahoma", 7F, FontStyle.Bold), textBrush, new PointF(meterRect.Left + 10, meterRect.Top + 21));
                    graphics.DrawString(meter.RightLabel + " " + meter.RightScore + "%", new Font("Tahoma", 7F, FontStyle.Bold), textBrush, new PointF(meterRect.Right - 82, meterRect.Top + 21));
                }

                y += 48;
            }
        }

        private void DrawSmsCrawl(Graphics graphics)
        {
            string line1 = _runtime != null ? _runtime.CurrentScrollLine1 : null;
            string line2 = _runtime != null ? _runtime.CurrentScrollLine2 : null;

            if (string.IsNullOrEmpty(line1) && _titleEvent != null && !string.IsNullOrEmpty(_titleEvent.CrawlText) && _titleEvent.Active)
            {
                line1 = _titleEvent.CrawlText;
            }

            if (string.IsNullOrEmpty(line2) && _latestSms != null)
            {
                line2 = _latestSms.SenderName + ": " + _latestSms.MessageText;
            }

            if (string.IsNullOrEmpty(line1) && string.IsNullOrEmpty(line2))
            {
                return;
            }

            Rectangle crawlRect = new Rectangle(20, Height - 170, Width - 40, 42);
            using (var back = new SolidBrush(Color.FromArgb(205, 11, 36, 54)))
            using (var textBrush = new SolidBrush(Color.FromArgb(242, 252, 255)))
            {
                graphics.FillRectangle(back, crawlRect);
                graphics.DrawString(line1 ?? string.Empty, new Font("Tahoma", 8F, FontStyle.Bold), textBrush, new RectangleF(crawlRect.Left + 8, crawlRect.Top + 3, crawlRect.Width - 16, 16));
                graphics.DrawString(line2 ?? string.Empty, new Font("Tahoma", 8F, FontStyle.Regular), textBrush, new RectangleF(crawlRect.Left + 8, crawlRect.Top + 21, crawlRect.Width - 16, 16));
            }
        }

        private void DrawTopSongsChart(Graphics graphics, Rectangle safeArea)
        {
            if (_topSongs == null || _topSongs.Count == 0)
            {
                return;
            }

            Rectangle chart = _graphRect;
            using (var back = new SolidBrush(Color.FromArgb(195, 7, 26, 39)))
            using (var edge = new Pen(Color.FromArgb(140, 255, 255, 255), 1f))
            using (var textBrush = new SolidBrush(Color.White))
            {
                graphics.FillRectangle(back, chart);
                graphics.DrawRectangle(edge, chart);
                graphics.DrawString("Top 3 Songs", new Font("Tahoma", 8.5F, FontStyle.Bold), textBrush, new RectangleF(chart.Left + 8, chart.Top + 6, chart.Width - 16, 14));
                int maxVotes = _topSongs.Max(s => s.Votes);
                int y = chart.Top + 28;
                for (int i = 0; i < _topSongs.Count && i < 3; i++)
                {
                    var song = _topSongs[i];
                    int width = maxVotes > 0 ? (song.Votes * (chart.Width - 80) / maxVotes) : 0;
                    using (var barBrush = new SolidBrush(GetChartColor(i)))
                    {
                        graphics.FillRectangle(barBrush, new Rectangle(chart.Left + 68, y + 2, width, 12));
                    }
                    graphics.DrawString(song.Title, new Font("Tahoma", 7F, FontStyle.Bold), textBrush, new PointF(chart.Left + 8, y));
                    graphics.DrawString(song.Votes.ToString(), new Font("Tahoma", 7F, FontStyle.Regular), textBrush, new PointF(chart.Right - 24, y));
                    y += 22;
                }
            }
        }

        private void DrawBannerLine(Graphics graphics)
        {
            if (_runtime == null || string.IsNullOrEmpty(_runtime.CurrentBannerText))
            {
                return;
            }

            Rectangle bannerRect = new Rectangle(20, 100, Width - 40, 20);
            using (var back = new SolidBrush(Color.FromArgb(185, 18, 60, 82)))
            using (var textBrush = new SolidBrush(Color.White))
            {
                graphics.FillRectangle(back, bannerRect);
                graphics.DrawString("Banner: " + _runtime.CurrentBannerText, new Font("Tahoma", 8F, FontStyle.Bold), textBrush, new RectangleF(bannerRect.Left + 8, bannerRect.Top + 2, bannerRect.Width - 16, 16));
            }
        }

        private void DrawClockAndLogo(Graphics graphics)
        {
            if (_runtime == null)
            {
                return;
            }

            using (var back = new SolidBrush(Color.FromArgb(205, 8, 28, 42)))
            using (var textBrush = new SolidBrush(Color.White))
            {
                graphics.FillRectangle(back, _clockRect);
                graphics.DrawString(_runtime.DigitalClockText, new Font("Tahoma", 10F, FontStyle.Bold), textBrush, new PointF(_clockRect.Left + 12, _clockRect.Top + 5));
            }

            if (_branding.Banner != null)
            {
                graphics.DrawImage(_branding.Banner, _logoRect);
            }
        }

        private void DrawNewSmsIndicator(Graphics graphics)
        {
            if (_runtime == null || string.IsNullOrEmpty(_runtime.NewSmsIndicatorText))
            {
                return;
            }

            DrawBadge(graphics, _runtime.NewSmsIndicatorText, Width - 120, 84, Color.FromArgb(255, 119, 119));
        }

        private Color GetChartColor(int index)
        {
            if (index == 0) return Color.FromArgb(86, 216, 255);
            if (index == 1) return Color.FromArgb(255, 204, 76);
            if (index == 2) return Color.FromArgb(121, 230, 164);
            return Color.FromArgb(255, 145, 145);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (_clockRect.Contains(e.Location))
            {
                _dragTarget = "clock";
                _dragOffset = new Point(e.X - _clockRect.X, e.Y - _clockRect.Y);
            }
            else if (_logoRect.Contains(e.Location))
            {
                _dragTarget = "logo";
                _dragOffset = new Point(e.X - _logoRect.X, e.Y - _logoRect.Y);
            }
            else if (_graphRect.Contains(e.Location))
            {
                _dragTarget = "graph";
                _dragOffset = new Point(e.X - _graphRect.X, e.Y - _graphRect.Y);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (string.IsNullOrEmpty(_dragTarget) || e.Button != MouseButtons.Left)
            {
                return;
            }

            Point newLocation = new Point(e.X - _dragOffset.X, e.Y - _dragOffset.Y);
            if (_dragTarget == "clock")
            {
                _clockRect = new Rectangle(newLocation, _clockRect.Size);
            }
            else if (_dragTarget == "logo")
            {
                _logoRect = new Rectangle(newLocation, _logoRect.Size);
            }
            else if (_dragTarget == "graph")
            {
                _graphRect = new Rectangle(newLocation, _graphRect.Size);
            }

            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (string.IsNullOrEmpty(_dragTarget))
            {
                return;
            }

            if (OverlayPositionChanged != null)
            {
                Point location = _dragTarget == "clock" ? _clockRect.Location : (_dragTarget == "logo" ? _logoRect.Location : _graphRect.Location);
                OverlayPositionChanged(this, new OverlayPositionChangedEventArgs(_dragTarget, location));
            }

            _dragTarget = null;
        }

        private void CalculateDragRectangles()
        {
            _clockRect = new Rectangle(ParseLocation(_outputProfile != null ? _outputProfile.ClockPosition : null, Width - 130, Height - 196), new Size(102, 28));
            _logoRect = new Rectangle(ParseLocation(_outputProfile != null ? _outputProfile.LogoPosition : null, Width - 228, 16), new Size(140, 54));
            _graphRect = new Rectangle(ParseLocation(_outputProfile != null ? _outputProfile.GraphPosition : null, Width - 230, 278), new Size(200, 96));
        }

        private Point ParseLocation(string value, int defaultX, int defaultY)
        {
            if (!string.IsNullOrEmpty(value))
            {
                string[] parts = value.Split(',');
                int x;
                int y;
                if (parts.Length == 2 && int.TryParse(parts[0], out x) && int.TryParse(parts[1], out y))
                {
                    return new Point(x, y);
                }

                if (value == "Top Left") return new Point(20, 20);
                if (value == "Top Right") return new Point(Width - 228, 16);
                if (value == "Upper Right") return new Point(Width - 230, 278);
                if (value == "Bottom Right") return new Point(Width - 230, Height - 230);
            }

            return new Point(defaultX, defaultY);
        }

        private void DrawCenteredText(Graphics graphics, string text, Rectangle area)
        {
            using (var brush = new SolidBrush(Color.White))
            {
                var size = graphics.MeasureString(text, Font);
                graphics.DrawString(text, Font, brush, new PointF(area.Left + ((area.Width - size.Width) / 2), area.Top + ((area.Height - size.Height) / 2)));
            }
        }
    }
}
