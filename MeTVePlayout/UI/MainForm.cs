using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using MeTVePlayout.Models;
using MeTVePlayout.Services;

namespace MeTVePlayout.UI
{
    public class MainForm : Form
    {
        private readonly PlayoutEngine _engine;
        private readonly DataStore _store;
        private readonly BrandingService _branding;
        private readonly OperatorAccount _currentAccount;
        private readonly Dictionary<string, ChannelDeckControl> _channelCards;

        private ToolStripComboBox _channelSelector;
        private ToolStripStatusLabel _statusLabel;
        private Label _networkSummaryLabel;
        private Label _healthSummaryLabel;
        private WindowsMediaPlayerPreview _wmpPreview;
        private PreviewSurface _previewSurface;
        private FlowLayoutPanel _deckPanel;
        private ListView _alertsList;
        private ListView _asRunList;
        private ListView _scheduleList;
        private ListBox _scheduleInsights;
        private DateTimePicker _scheduleDatePicker;
        private Label _scheduleHintLabel;
        private ListView _programList;
        private Label _programSummaryLabel;
        private ListView _onlineScheduleList;
        private Label _onlineScheduleSummaryLabel;
        private ListView _epgList;
        private ListView _deviceStreamList;
        private ListView _customChannelList;
        private Label _personalTvSummaryLabel;
        private Label _personalTvProfileLabel;
        private ListView _smsInboxList;
        private ListView _pollList;
        private ListView _meterList;
        private ListView _titleTemplateList;
        private ListView _titleEventList;
        private Label _titlerSummaryLabel;
        private TextBox _manualTitleHeadlineText;
        private TextBox _manualTitleSubHeadlineText;
        private ListView _songList;
        private ListView _spotAdList;
        private ListView _bannerList;
        private ListView _scrollList;
        private ListView _snapshotList;
        private ListView _smsReplyList;
        private Label _musicSummaryLabel;
        private Label _modemSummaryLabel;
        private Label _outputSummaryLabel;
        private TextBox _songTitleEditText;
        private TextBox _songPathEditText;
        private TextBox _songSnapshotEditText;
        private ListView _libraryList;
        private ListView _mediaServerList;
        private Label _librarySummaryLabel;
        private ListView _graphicsTemplateList;
        private ListView _graphicsActiveList;
        private Label _graphicsSummaryLabel;
        private ListView _interactiveList;
        private ListView _iptvInputList;
        private ListView _liveStreamOutputList;
        private ListView _transcodeList;
        private Label _liveSummaryLabel;
        private Label _iptvSummaryLabel;
        private Label _liveDistributionSummaryLabel;
        private Label _virtualPlayoutSummaryLabel;
        private ListView _virtualPlayoutScheduleList;
        private ListView _virtualPlayoutRssList;
        private ListView _virtualPlayoutSecondaryList;
        private ListView _virtualPlayoutApplicationList;
        private ListView _virtualPlayoutDeviceList;
        private ListView _campaignList;
        private Label _revenueSummaryLabel;
        private Label _accountSummaryLabel;
        private ListView _accountList;
        private ListView _channelAdminList;
        private ListView _auditList;

        private string _selectedChannelId;
        private string _draggedScheduleItemId;

        public MainForm(PlayoutEngine engine, DataStore store, BrandingService branding, OperatorAccount currentAccount)
        {
            _engine = engine;
            _store = store;
            _branding = branding;
            _currentAccount = currentAccount;
            _channelCards = new Dictionary<string, ChannelDeckControl>();

            Font = new Font("Tahoma", 9F, FontStyle.Regular);
            Text = "MeTVe Playout Suite - " + (_currentAccount != null ? _currentAccount.DisplayName + " [" + _currentAccount.Edition + "]" : "Operator");
            Width = 1480;
            Height = 980;
            MinimumSize = new Size(1220, 820);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(8, 24, 38);
            ForeColor = Color.White;

            _selectedChannelId = _engine.Snapshot.Channels.Count > 0 ? _engine.Snapshot.Channels[0].Id : string.Empty;

            BuildInterface();
            BindEvents();
            RefreshAll();
            _engine.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            _engine.Stop();
            if (_wmpPreview != null)
            {
                _wmpPreview.StopPlayback();
            }
            _store.Save(_engine.Snapshot);
        }

        private void BuildInterface()
        {
            var menu = BuildMenu();
            MainMenuStrip = menu;
            Controls.Add(menu);

            var toolStrip = BuildToolStrip();
            Controls.Add(toolStrip);

            var hero = BuildHeroPanel();
            Controls.Add(hero);

            var tabs = BuildTabs();
            Controls.Add(tabs);

            var statusStrip = new StatusStrip();
            statusStrip.BackColor = Color.FromArgb(13, 36, 54);
            statusStrip.ForeColor = Color.White;
            _statusLabel = new ToolStripStatusLabel();
            _statusLabel.Text = "Ready";
            statusStrip.Items.Add(_statusLabel);
            Controls.Add(statusStrip);
        }

        private MenuStrip BuildMenu()
        {
            var menu = new MenuStrip();
            menu.BackColor = Color.FromArgb(12, 44, 67);
            menu.ForeColor = Color.White;

            var fileMenu = new ToolStripMenuItem("File");
            fileMenu.DropDownItems.Add("Save Snapshot", null, delegate { SaveSnapshot(); });
            fileMenu.DropDownItems.Add("Reload Demo Data", null, delegate { ReloadDemoData(); });
            fileMenu.DropDownItems.Add("-");
            fileMenu.DropDownItems.Add("Exit", null, delegate { Close(); });

            var channelMenu = new ToolStripMenuItem("Channel");
            channelMenu.DropDownItems.Add("Insert Live Assist", null, delegate { InsertLiveAssist(); });
            channelMenu.DropDownItems.Add("Trigger Breaking News", null, delegate { TriggerEmergency(); });
            channelMenu.DropDownItems.Add("Fill Gaps with Filler", null, delegate { FillGaps(); });
            channelMenu.DropDownItems.Add("Clone Selected Channel", null, delegate { CloneChannel(); });
            channelMenu.DropDownItems.Add("Build Custom TV Channel", null, delegate { BuildCustomChannelFromLibrary(); });
            channelMenu.DropDownItems.Add("Toggle Backup Playout", null, delegate { ToggleBackup(); });
            channelMenu.DropDownItems.Add("Sync RSS Blocks", null, delegate { SyncVirtualPlayoutRss(); });
            channelMenu.DropDownItems.Add("Promote Vote Winner", null, delegate { PromoteVirtualVoteWinner(); });
            channelMenu.DropDownItems.Add("Toggle PIP Layout", null, delegate { ToggleVirtualPip(); });

            var graphicsMenu = new ToolStripMenuItem("Graphics");
            graphicsMenu.DropDownItems.Add("Trigger Lower Third", null, delegate { TriggerOverlay("lower-third", "LOWER THIRD"); });
            graphicsMenu.DropDownItems.Add("Trigger Ticker", null, delegate { TriggerOverlay("ticker", "SCHEDULE UPDATE"); });
            graphicsMenu.DropDownItems.Add("Trigger Countdown", null, delegate { TriggerOverlay("countdown", "00:03:00"); });
            graphicsMenu.DropDownItems.Add("Clear Overlays", null, delegate { ClearOverlays(); });

            var titlerMenu = new ToolStripMenuItem("Titler");
            titlerMenu.DropDownItems.Add("Send Selected SMS To Air", null, delegate { PushSelectedSms(); });
            titlerMenu.DropDownItems.Add("Activate Selected Poll Chart", null, delegate { ActivateSelectedPoll(); });
            titlerMenu.DropDownItems.Add("Trigger Love Meter", null, delegate { TriggerMeterByKind(MeterKind.Love); });
            titlerMenu.DropDownItems.Add("Trigger Friends Meter", null, delegate { TriggerMeterByKind(MeterKind.Friends); });
            titlerMenu.DropDownItems.Add("Sync ForAir-16", null, delegate { SyncForAir(); });
            titlerMenu.DropDownItems.Add("Publish Online Schedule", null, delegate { PublishOnlineSchedule(); });

            menu.Items.Add(fileMenu);
            menu.Items.Add(channelMenu);
            menu.Items.Add(graphicsMenu);
            menu.Items.Add(titlerMenu);
            return menu;
        }

        private ToolStrip BuildToolStrip()
        {
            var strip = new ToolStrip();
            strip.Dock = DockStyle.Top;
            strip.BackColor = Color.FromArgb(16, 53, 80);
            strip.ForeColor = Color.White;
            strip.GripStyle = ToolStripGripStyle.Hidden;
            strip.Padding = new Padding(6, 5, 6, 5);

            strip.Items.Add(new ToolStripLabel("Selected Channel"));
            _channelSelector = new ToolStripComboBox();
            _channelSelector.DropDownStyle = ComboBoxStyle.DropDownList;
            _channelSelector.Width = 220;
            strip.Items.Add(_channelSelector);
            strip.Items.Add(new ToolStripSeparator());
            strip.Items.Add(CreateToolButton("Save", delegate { SaveSnapshot(); }));
            strip.Items.Add(CreateToolButton("Live Assist", delegate { InsertLiveAssist(); }));
            strip.Items.Add(CreateToolButton("Breaking News", delegate { TriggerEmergency(); }));
            strip.Items.Add(CreateToolButton("Fill Gaps", delegate { FillGaps(); }));
            strip.Items.Add(CreateToolButton("Clone", delegate { CloneChannel(); }));
            strip.Items.Add(CreateToolButton("Build TV", delegate { BuildCustomChannelFromLibrary(); }));
            strip.Items.Add(CreateToolButton("Backup", delegate { ToggleBackup(); }));
            strip.Items.Add(CreateToolButton("Lower Third", delegate { TriggerOverlay("lower-third", "LIVE LOWER THIRD"); }));
            strip.Items.Add(CreateToolButton("SMS To Air", delegate { PushSelectedSms(); }));
            strip.Items.Add(CreateToolButton("Poll Chart", delegate { ActivateSelectedPoll(); }));
            strip.Items.Add(CreateToolButton("Love Meter", delegate { TriggerMeterByKind(MeterKind.Love); }));
            strip.Items.Add(CreateToolButton("Friends Meter", delegate { TriggerMeterByKind(MeterKind.Friends); }));
            strip.Items.Add(CreateToolButton("ForAir Sync", delegate { SyncForAir(); }));
            strip.Items.Add(CreateToolButton("RSS Sync", delegate { SyncVirtualPlayoutRss(); }));
            strip.Items.Add(CreateToolButton("PIP", delegate { ToggleVirtualPip(); }));
            return strip;
        }

        private ToolStripButton CreateToolButton(string text, EventHandler click)
        {
            var button = new ToolStripButton(text);
            button.DisplayStyle = ToolStripItemDisplayStyle.Text;
            button.Click += click;
            return button;
        }

        private Button CreateComposerButton(string text, int left, int top, EventHandler click)
        {
            var button = new Button();
            button.Text = text;
            button.Left = left;
            button.Top = top;
            button.Width = 84;
            button.Height = 24;
            button.Click += click;
            return button;
        }

        private Control BuildHeroPanel()
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Top;
            panel.Height = 146;
            panel.Padding = new Padding(12, 10, 12, 10);
            panel.BackColor = Color.FromArgb(8, 28, 43);

            var bannerBox = new PictureBox();
            bannerBox.Dock = DockStyle.Left;
            bannerBox.Width = 760;
            bannerBox.SizeMode = PictureBoxSizeMode.Zoom;
            bannerBox.Image = _branding.Banner;
            panel.Controls.Add(bannerBox);

            var summaryPanel = new Panel();
            summaryPanel.Dock = DockStyle.Fill;
            summaryPanel.Padding = new Padding(18, 8, 8, 8);

            _networkSummaryLabel = new Label();
            _networkSummaryLabel.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            _networkSummaryLabel.ForeColor = Color.White;
            _networkSummaryLabel.Dock = DockStyle.Top;
            _networkSummaryLabel.Height = 30;
            summaryPanel.Controls.Add(_networkSummaryLabel);

            _healthSummaryLabel = new Label();
            _healthSummaryLabel.Font = new Font("Tahoma", 9F, FontStyle.Regular);
            _healthSummaryLabel.ForeColor = Color.FromArgb(226, 247, 255);
            _healthSummaryLabel.Dock = DockStyle.Top;
            _healthSummaryLabel.Height = 80;
            _healthSummaryLabel.TextAlign = ContentAlignment.TopLeft;
            summaryPanel.Controls.Add(_healthSummaryLabel);

            panel.Controls.Add(summaryPanel);
            return panel;
        }

        private Control BuildTabs()
        {
            var tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;

            var dashboard = new TabPage("MeTVe MAIN SCREEN");
            dashboard.BackColor = Color.FromArgb(8, 24, 38);
            dashboard.Controls.Add(BuildDashboardPage());
            tabs.TabPages.Add(dashboard);

            var program = new TabPage("MeTVe PROGRAM SCREEN");
            program.BackColor = Color.FromArgb(8, 24, 38);
            program.Controls.Add(BuildProgramPage());
            tabs.TabPages.Add(program);

            var schedule = new TabPage("MeTVe SCHEDULE SCREEN");
            schedule.BackColor = Color.FromArgb(8, 24, 38);
            schedule.Controls.Add(BuildSchedulePage());
            tabs.TabPages.Add(schedule);

            var online = new TabPage("MeTVe ONLINE SCHEDULE SCREEN");
            online.BackColor = Color.FromArgb(8, 24, 38);
            online.Controls.Add(BuildOnlineSchedulePage());
            tabs.TabPages.Add(online);

            var personal = new TabPage("MeTVe PERSONAL TV SCREEN");
            personal.BackColor = Color.FromArgb(8, 24, 38);
            personal.Controls.Add(BuildPersonalTvPage());
            tabs.TabPages.Add(personal);

            var titler = new TabPage("MeTVe VIDEO TITLER SCREEN");
            titler.BackColor = Color.FromArgb(8, 24, 38);
            titler.Controls.Add(BuildVideoTitlerPage());
            tabs.TabPages.Add(titler);

            var music = new TabPage("MeTVe JUKEBOX SCREEN");
            music.BackColor = Color.FromArgb(8, 24, 38);
            music.Controls.Add(BuildMusicStudioPage());
            tabs.TabPages.Add(music);

            var library = new TabPage("Media Library");
            library.BackColor = Color.FromArgb(8, 24, 38);
            library.Controls.Add(BuildLibraryPage());
            tabs.TabPages.Add(library);

            var graphics = new TabPage("Graphics");
            graphics.BackColor = Color.FromArgb(8, 24, 38);
            graphics.Controls.Add(BuildGraphicsPage());
            tabs.TabPages.Add(graphics);

            var live = new TabPage("Live Studio");
            live.BackColor = Color.FromArgb(8, 24, 38);
            live.Controls.Add(BuildLivePage());
            tabs.TabPages.Add(live);

            var virtualPlayout = new TabPage("MeTVe VIRTUAL PLAYOUT SCREEN");
            virtualPlayout.BackColor = Color.FromArgb(8, 24, 38);
            virtualPlayout.Controls.Add(BuildVirtualPlayoutPage());
            tabs.TabPages.Add(virtualPlayout);

            var revenue = new TabPage("Monetization");
            revenue.BackColor = Color.FromArgb(8, 24, 38);
            revenue.Controls.Add(BuildRevenuePage());
            tabs.TabPages.Add(revenue);

            var admin = new TabPage("Admin");
            admin.BackColor = Color.FromArgb(8, 24, 38);
            admin.Controls.Add(BuildAdminPage());
            tabs.TabPages.Add(admin);

            return tabs;
        }

        private Control BuildDashboardPage()
        {
            var split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.Orientation = Orientation.Horizontal;
            split.SplitterDistance = 360;

            _deckPanel = new FlowLayoutPanel();
            _deckPanel.Dock = DockStyle.Fill;
            _deckPanel.AutoScroll = true;
            _deckPanel.Padding = new Padding(8);
            _deckPanel.BackColor = Color.FromArgb(8, 24, 38);
            split.Panel1.Controls.Add(_deckPanel);

            var lowerSplit = new SplitContainer();
            lowerSplit.Dock = DockStyle.Fill;
            lowerSplit.SplitterDistance = 760;

            var previewSplit = new SplitContainer();
            previewSplit.Dock = DockStyle.Fill;
            previewSplit.SplitterDistance = 360;

            _wmpPreview = new WindowsMediaPlayerPreview();
            previewSplit.Panel1.Controls.Add(WrapPanel("Windows Media Player SDK", _wmpPreview));

            _previewSurface = new PreviewSurface(_branding);
            _previewSurface.Dock = DockStyle.Fill;
            _previewSurface.OverlayPositionChanged += PreviewSurfaceOverlayPositionChanged;
            previewSplit.Panel2.Controls.Add(WrapPanel("Overlay Output Preview", _previewSurface));
            lowerSplit.Panel1.Controls.Add(previewSplit);

            var logsSplit = new SplitContainer();
            logsSplit.Dock = DockStyle.Fill;
            logsSplit.Orientation = Orientation.Horizontal;
            logsSplit.SplitterDistance = 214;

            _alertsList = CreateListView("Time", 88, "Level", 70, "Channel", 110, "Source", 110, "Message", 350);
            _asRunList = CreateListView("Time", 88, "Channel", 110, "Title", 200, "Type", 70, "Result", 110, "Dur", 60);
            logsSplit.Panel1.Controls.Add(WrapPanel("Alerts", _alertsList));
            logsSplit.Panel2.Controls.Add(WrapPanel("As-Run Log", _asRunList));
            lowerSplit.Panel2.Controls.Add(logsSplit);

            split.Panel2.Controls.Add(lowerSplit);
            return split;
        }

        private Control BuildProgramPage()
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;

            _programSummaryLabel = new Label();
            _programSummaryLabel.Dock = DockStyle.Top;
            _programSummaryLabel.Height = 64;
            _programSummaryLabel.ForeColor = Color.White;
            _programSummaryLabel.Padding = new Padding(12);
            panel.Controls.Add(_programSummaryLabel);

            _programList = CreateListView("Slot", 110, "Dur", 70, "Title", 280, "Kind", 90, "Flags", 120, "Notes", 260);
            panel.Controls.Add(WrapPanel("Current Program Rundown", _programList));
            return panel;
        }

        private Control BuildSchedulePage()
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;

            var topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 48;
            topPanel.Padding = new Padding(10, 10, 10, 6);
            topPanel.BackColor = Color.FromArgb(11, 33, 51);

            var label = new Label();
            label.Text = "Channel rundown editor. Drag items to reorder the selected local day.";
            label.ForeColor = Color.White;
            label.Dock = DockStyle.Left;
            label.Width = 520;
            topPanel.Controls.Add(label);

            _scheduleDatePicker = new DateTimePicker();
            _scheduleDatePicker.Width = 150;
            _scheduleDatePicker.Value = DateTime.Now.Date;
            _scheduleDatePicker.MinDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            _scheduleDatePicker.MaxDate = DateTime.Now.Date.AddYears(5);
            _scheduleDatePicker.Left = 700;
            _scheduleDatePicker.Top = 10;
            topPanel.Controls.Add(_scheduleDatePicker);

            panel.Controls.Add(topPanel);

            var split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.SplitterDistance = 930;

            _scheduleList = CreateListView("Start", 110, "Dur", 60, "Title", 280, "Kind", 90, "Transition", 85, "Flags", 180, "Notes", 200);
            _scheduleList.AllowDrop = true;
            _scheduleList.ItemDrag += ScheduleListItemDrag;
            _scheduleList.DragEnter += ScheduleListDragEnter;
            _scheduleList.DragDrop += ScheduleListDragDrop;
            split.Panel1.Controls.Add(WrapPanel("24/7 Playlist", _scheduleList));

            var side = new Panel();
            side.Dock = DockStyle.Fill;

            _scheduleHintLabel = new Label();
            _scheduleHintLabel.Dock = DockStyle.Top;
            _scheduleHintLabel.Height = 60;
            _scheduleHintLabel.ForeColor = Color.White;
            _scheduleHintLabel.Padding = new Padding(10);
            side.Controls.Add(_scheduleHintLabel);

            _scheduleInsights = new ListBox();
            _scheduleInsights.Dock = DockStyle.Fill;
            _scheduleInsights.BackColor = Color.FromArgb(12, 40, 60);
            _scheduleInsights.ForeColor = Color.White;
            side.Controls.Add(_scheduleInsights);

            split.Panel2.Controls.Add(WrapPanel("Rundown Insights", side));
            panel.Controls.Add(split);
            return panel;
        }

        private Control BuildOnlineSchedulePage()
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;

            _onlineScheduleSummaryLabel = new Label();
            _onlineScheduleSummaryLabel.Dock = DockStyle.Top;
            _onlineScheduleSummaryLabel.Height = 68;
            _onlineScheduleSummaryLabel.ForeColor = Color.White;
            _onlineScheduleSummaryLabel.Padding = new Padding(12);
            panel.Controls.Add(_onlineScheduleSummaryLabel);

            _onlineScheduleList = CreateListView("Publish Time", 110, "Path", 260, "Status", 90, "Day", 90, "Now", 220, "Next", 220, "Summary", 260);
            panel.Controls.Add(WrapPanel("Published Online Schedules", _onlineScheduleList));
            return panel;
        }

        private Control BuildPersonalTvPage()
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;

            _personalTvSummaryLabel = new Label();
            _personalTvSummaryLabel.Dock = DockStyle.Top;
            _personalTvSummaryLabel.Height = 72;
            _personalTvSummaryLabel.ForeColor = Color.White;
            _personalTvSummaryLabel.Padding = new Padding(12);
            panel.Controls.Add(_personalTvSummaryLabel);

            var actionPanel = new Panel();
            actionPanel.Dock = DockStyle.Top;
            actionPanel.Height = 42;
            actionPanel.BackColor = Color.FromArgb(11, 33, 51);
            actionPanel.Controls.Add(CreateComposerButton("Curate TV", 12, 9, delegate { CuratePersonalTv(); }));
            actionPanel.Controls.Add(CreateComposerButton("Publish EPG", 104, 9, delegate { PublishPersonalEpg(); }));
            actionPanel.Controls.Add(CreateComposerButton("Sync Device", 196, 9, delegate { SyncPersonalDevices(); }));
            actionPanel.Controls.Add(CreateComposerButton("Build TV", 288, 9, delegate { BuildCustomChannelFromLibrary(); }));
            panel.Controls.Add(actionPanel);

            _personalTvProfileLabel = new Label();
            _personalTvProfileLabel.Dock = DockStyle.Top;
            _personalTvProfileLabel.Height = 50;
            _personalTvProfileLabel.ForeColor = Color.FromArgb(216, 239, 250);
            _personalTvProfileLabel.Padding = new Padding(12, 8, 12, 4);
            panel.Controls.Add(_personalTvProfileLabel);

            var split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.Orientation = Orientation.Horizontal;
            split.SplitterDistance = 300;

            _epgList = CreateListView("Start", 90, "End", 90, "Title", 260, "Category", 120, "Kind", 80, "Synopsis", 360);
            split.Panel1.Controls.Add(WrapPanel("Electronic Program Guide", _epgList));

            var lowerSplit = new SplitContainer();
            lowerSplit.Dock = DockStyle.Fill;
            lowerSplit.SplitterDistance = 760;

            _deviceStreamList = CreateListView("Device", 160, "Class", 110, "Protocol", 90, "Status", 90, "EPG", 55, "Endpoint", 320, "Notes", 260);
            lowerSplit.Panel1.Controls.Add(WrapPanel("All Device Streams", _deviceStreamList));

            _customChannelList = CreateListView("Channel", 170, "Mode", 90, "Schedule", 80, "EPG", 55, "Streams", 60, "Summary", 360);
            lowerSplit.Panel2.Controls.Add(WrapPanel("Custom TV Channels", _customChannelList));

            split.Panel2.Controls.Add(lowerSplit);

            panel.Controls.Add(split);
            return panel;
        }

        private Control BuildVideoTitlerPage()
        {
            var outer = new SplitContainer();
            outer.Dock = DockStyle.Fill;
            outer.SplitterDistance = 860;

            var left = new SplitContainer();
            left.Dock = DockStyle.Fill;
            left.Orientation = Orientation.Horizontal;
            left.SplitterDistance = 210;

            var composerPanel = new Panel();
            composerPanel.Dock = DockStyle.Fill;

            _titlerSummaryLabel = new Label();
            _titlerSummaryLabel.Dock = DockStyle.Top;
            _titlerSummaryLabel.Height = 64;
            _titlerSummaryLabel.ForeColor = Color.White;
            _titlerSummaryLabel.Padding = new Padding(10);
            composerPanel.Controls.Add(_titlerSummaryLabel);

            var headlineLabel = new Label();
            headlineLabel.Text = "Headline";
            headlineLabel.ForeColor = Color.White;
            headlineLabel.Left = 12;
            headlineLabel.Top = 76;
            headlineLabel.Width = 80;
            composerPanel.Controls.Add(headlineLabel);

            _manualTitleHeadlineText = new TextBox();
            _manualTitleHeadlineText.Left = 96;
            _manualTitleHeadlineText.Top = 72;
            _manualTitleHeadlineText.Width = 300;
            _manualTitleHeadlineText.Text = "MeTVe Manual Title";
            composerPanel.Controls.Add(_manualTitleHeadlineText);

            var subLabel = new Label();
            subLabel.Text = "Subline";
            subLabel.ForeColor = Color.White;
            subLabel.Left = 12;
            subLabel.Top = 106;
            subLabel.Width = 80;
            composerPanel.Controls.Add(subLabel);

            _manualTitleSubHeadlineText = new TextBox();
            _manualTitleSubHeadlineText.Left = 96;
            _manualTitleSubHeadlineText.Top = 102;
            _manualTitleSubHeadlineText.Width = 420;
            _manualTitleSubHeadlineText.Text = "Manual titler, SMS greetings, poll chart, and meter overlays";
            composerPanel.Controls.Add(_manualTitleSubHeadlineText);

            int buttonLeft = 12;
            composerPanel.Controls.Add(CreateComposerButton("Run Title", buttonLeft, 140, delegate { TriggerManualTitleFromTemplate(); }));
            buttonLeft += 92;
            composerPanel.Controls.Add(CreateComposerButton("SMS To Air", buttonLeft, 140, delegate { PushSelectedSms(); }));
            buttonLeft += 92;
            composerPanel.Controls.Add(CreateComposerButton("Poll Chart", buttonLeft, 140, delegate { ActivateSelectedPoll(); }));
            buttonLeft += 92;
            composerPanel.Controls.Add(CreateComposerButton("Love Meter", buttonLeft, 140, delegate { TriggerMeterByKind(MeterKind.Love); }));
            buttonLeft += 92;
            composerPanel.Controls.Add(CreateComposerButton("Friends", buttonLeft, 140, delegate { TriggerMeterByKind(MeterKind.Friends); }));
            buttonLeft += 92;
            composerPanel.Controls.Add(CreateComposerButton("Publish", buttonLeft, 140, delegate { PublishOnlineSchedule(); }));
            buttonLeft += 92;
            composerPanel.Controls.Add(CreateComposerButton("ForAir Sync", buttonLeft, 140, delegate { SyncForAir(); }));

            _titleTemplateList = CreateListView("Template", 170, "Category", 90, "Mode", 130, "Permanent", 70, "Example", 280);
            left.Panel1.Controls.Add(WrapPanel("Titler Composer", composerPanel));

            var lower = new SplitContainer();
            lower.Dock = DockStyle.Fill;
            lower.SplitterDistance = 420;

            _smsInboxList = CreateListView("Time", 90, "Sender", 120, "Type", 80, "Approved", 70, "Used", 60, "Message", 420);
            lower.Panel1.Controls.Add(WrapPanel("GSM SMS Inbox", _smsInboxList));

            var innerRight = new SplitContainer();
            innerRight.Dock = DockStyle.Fill;
            innerRight.Orientation = Orientation.Horizontal;
            innerRight.SplitterDistance = 180;

            _pollList = CreateListView("Poll", 180, "Active", 60, "Chart", 60, "Prompt", 300, "Votes", 120);
            innerRight.Panel1.Controls.Add(WrapPanel("SMS Poll and Election Sessions", _pollList));

            var lowerRight = new SplitContainer();
            lowerRight.Dock = DockStyle.Fill;
            lowerRight.SplitterDistance = 260;

            _meterList = CreateListView("Meter", 120, "Left", 120, "Right", 120, "Active", 60, "Updated", 110);
            lowerRight.Panel1.Controls.Add(WrapPanel("Love and Friends Meter", _meterList));

            _titleEventList = CreateListView("Time", 90, "Source", 100, "Headline", 220, "Subline", 260, "Active", 60);
            lowerRight.Panel2.Controls.Add(WrapPanel("Active Title Events", _titleEventList));

            innerRight.Panel2.Controls.Add(lowerRight);
            lower.Panel2.Controls.Add(innerRight);
            left.Panel2.Controls.Add(lower);

            outer.Panel1.Controls.Add(left);
            outer.Panel2.Controls.Add(WrapPanel("Title Templates", _titleTemplateList));
            return outer;
        }

        private Control BuildMusicStudioPage()
        {
            var outer = new SplitContainer();
            outer.Dock = DockStyle.Fill;
            outer.Orientation = Orientation.Horizontal;
            outer.SplitterDistance = 320;

            var upper = new SplitContainer();
            upper.Dock = DockStyle.Fill;
            upper.SplitterDistance = 760;

            var left = new Panel();
            left.Dock = DockStyle.Fill;

            _musicSummaryLabel = new Label();
            _musicSummaryLabel.Dock = DockStyle.Top;
            _musicSummaryLabel.Height = 64;
            _musicSummaryLabel.ForeColor = Color.White;
            _musicSummaryLabel.Padding = new Padding(10);
            left.Controls.Add(_musicSummaryLabel);

            _songList = CreateListView("Song", 170, "Artist", 110, "Film", 110, "#", 40, "Votes", 60, "Format", 70, "Video", 60, "Subs", 110, "Online", 60);
            _songList.MultiSelect = true;
            left.Controls.Add(WrapPanel("Songs Online", _songList));
            upper.Panel1.Controls.Add(left);

            var upperRight = new SplitContainer();
            upperRight.Dock = DockStyle.Fill;
            upperRight.Orientation = Orientation.Horizontal;
            upperRight.SplitterDistance = 155;

            var actionsPanel = new Panel();
            actionsPanel.Dock = DockStyle.Fill;

            _modemSummaryLabel = new Label();
            _modemSummaryLabel.Dock = DockStyle.Top;
            _modemSummaryLabel.Height = 44;
            _modemSummaryLabel.ForeColor = Color.White;
            _modemSummaryLabel.Padding = new Padding(10, 8, 10, 4);
            actionsPanel.Controls.Add(_modemSummaryLabel);

            _outputSummaryLabel = new Label();
            _outputSummaryLabel.Dock = DockStyle.Top;
            _outputSummaryLabel.Height = 44;
            _outputSummaryLabel.ForeColor = Color.White;
            _outputSummaryLabel.Padding = new Padding(10, 0, 10, 4);
            actionsPanel.Controls.Add(_outputSummaryLabel);

            int leftPos = 12;
            actionsPanel.Controls.Add(CreateComposerButton("Queue Songs", leftPos, 98, delegate { QueueSelectedSongs(); }));
            leftPos += 90;
            actionsPanel.Controls.Add(CreateComposerButton("Grab SSG", leftPos, 98, delegate { GrabSelectedSongSnapshot(false); }));
            leftPos += 90;
            actionsPanel.Controls.Add(CreateComposerButton("Auto SSG", leftPos, 98, delegate { GrabSelectedSongSnapshot(true); }));
            leftPos += 90;
            actionsPanel.Controls.Add(CreateComposerButton("Save Song", leftPos, 98, delegate { SaveSelectedSongEdits(); }));
            leftPos += 90;
            actionsPanel.Controls.Add(CreateComposerButton("Keyboard", leftPos, 98, delegate { OpenKeyboardForSong(); }));

            upperRight.Panel1.Controls.Add(WrapPanel("Music Automation Actions", actionsPanel));

            var editPanel = new Panel();
            editPanel.Dock = DockStyle.Fill;

            var titleLabel = new Label();
            titleLabel.Text = "Song Title";
            titleLabel.ForeColor = Color.White;
            titleLabel.Left = 12;
            titleLabel.Top = 16;
            titleLabel.Width = 80;
            editPanel.Controls.Add(titleLabel);

            _songTitleEditText = new TextBox();
            _songTitleEditText.Left = 96;
            _songTitleEditText.Top = 12;
            _songTitleEditText.Width = 280;
            editPanel.Controls.Add(_songTitleEditText);

            var pathLabel = new Label();
            pathLabel.Text = "Song Path";
            pathLabel.ForeColor = Color.White;
            pathLabel.Left = 12;
            pathLabel.Top = 46;
            pathLabel.Width = 80;
            editPanel.Controls.Add(pathLabel);

            _songPathEditText = new TextBox();
            _songPathEditText.Left = 96;
            _songPathEditText.Top = 42;
            _songPathEditText.Width = 520;
            editPanel.Controls.Add(_songPathEditText);

            var snapLabel = new Label();
            snapLabel.Text = "Snapshot";
            snapLabel.ForeColor = Color.White;
            snapLabel.Left = 12;
            snapLabel.Top = 76;
            snapLabel.Width = 80;
            editPanel.Controls.Add(snapLabel);

            _songSnapshotEditText = new TextBox();
            _songSnapshotEditText.Left = 96;
            _songSnapshotEditText.Top = 72;
            _songSnapshotEditText.Width = 520;
            editPanel.Controls.Add(_songSnapshotEditText);

            upperRight.Panel2.Controls.Add(WrapPanel("Live Song Edit", editPanel));
            upper.Panel2.Controls.Add(upperRight);

            var lower = new SplitContainer();
            lower.Dock = DockStyle.Fill;
            lower.SplitterDistance = 480;

            var lowerLeft = new SplitContainer();
            lowerLeft.Dock = DockStyle.Fill;
            lowerLeft.Orientation = Orientation.Horizontal;
            lowerLeft.SplitterDistance = 150;

            _spotAdList = CreateListView("SpotAd", 160, "Duration", 70, "Mode", 100, "Options", 240, "Online", 60);
            _spotAdList.MultiSelect = true;
            lowerLeft.Panel1.Controls.Add(WrapPanel("SpotAds Between Songs", _spotAdList));

            var lowerLeftBottom = new SplitContainer();
            lowerLeftBottom.Dock = DockStyle.Fill;
            lowerLeftBottom.SplitterDistance = 300;

            _bannerList = CreateListView("Banner", 130, "Sponsor", 120, "Format", 70, "Transition", 110, "Online", 60);
            lowerLeftBottom.Panel1.Controls.Add(WrapPanel("Banner Ads Online", _bannerList));

            _scrollList = CreateListView("Kind", 90, "Line 1", 250, "Line 2", 250, "Active", 60, "Speed", 60);
            lowerLeftBottom.Panel2.Controls.Add(WrapPanel("Smooth Scroll Control", _scrollList));
            lowerLeft.Panel2.Controls.Add(lowerLeftBottom);

            var lowerRight = new SplitContainer();
            lowerRight.Dock = DockStyle.Fill;
            lowerRight.Orientation = Orientation.Horizontal;
            lowerRight.SplitterDistance = 145;

            _snapshotList = CreateListView("Time", 90, "Title", 170, "Path", 260, "Auto", 50);
            lowerRight.Panel1.Controls.Add(WrapPanel("SSG Snapshot Grabber", _snapshotList));

            _smsReplyList = CreateListView("Time", 90, "Recipient", 120, "Reply", 320);
            lowerRight.Panel2.Controls.Add(WrapPanel("SMS Auto Reply Log", _smsReplyList));

            lower.Panel1.Controls.Add(lowerLeft);
            lower.Panel2.Controls.Add(lowerRight);

            outer.Panel1.Controls.Add(upper);
            outer.Panel2.Controls.Add(lower);
            return outer;
        }

        private Control BuildLibraryPage()
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;

            _librarySummaryLabel = new Label();
            _librarySummaryLabel.Dock = DockStyle.Top;
            _librarySummaryLabel.Height = 68;
            _librarySummaryLabel.ForeColor = Color.White;
            _librarySummaryLabel.Padding = new Padding(12);
            panel.Controls.Add(_librarySummaryLabel);

            var split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.SplitterDistance = 960;

            _libraryList = CreateListView("Title", 220, "Kind", 90, "Format", 70, "Res", 70, "Duration", 70, "Scope", 120, "Version", 70, "Status", 90, "Source", 130);
            split.Panel1.Controls.Add(WrapPanel("Global Media Library", _libraryList));

            _mediaServerList = CreateListView("Connection", 150, "Platform", 90, "Library", 140, "Status", 90, "Items", 60, "Last Sync", 100, "URL", 220);
            split.Panel2.Controls.Add(WrapPanel("Media Server Integrations", _mediaServerList));

            panel.Controls.Add(split);
            return panel;
        }

        private Control BuildGraphicsPage()
        {
            var split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.SplitterDistance = 690;

            _graphicsTemplateList = CreateListView("Template", 180, "Trigger", 150, "Layer", 120, "Animated", 80, "Mode", 80, "Preview", 220);
            split.Panel1.Controls.Add(WrapPanel("Overlay Templates", _graphicsTemplateList));

            var right = new Panel();
            right.Dock = DockStyle.Fill;

            _graphicsSummaryLabel = new Label();
            _graphicsSummaryLabel.Dock = DockStyle.Top;
            _graphicsSummaryLabel.Height = 72;
            _graphicsSummaryLabel.ForeColor = Color.White;
            _graphicsSummaryLabel.Padding = new Padding(10);
            right.Controls.Add(_graphicsSummaryLabel);

            _graphicsActiveList = CreateListView("Template", 140, "Text", 180, "Ends", 90);
            right.Controls.Add(WrapPanel("Active Layers", _graphicsActiveList));
            split.Panel2.Controls.Add(right);
            return split;
        }

        private Control BuildLivePage()
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;

            _liveSummaryLabel = new Label();
            _liveSummaryLabel.Dock = DockStyle.Top;
            _liveSummaryLabel.Height = 70;
            _liveSummaryLabel.ForeColor = Color.White;
            _liveSummaryLabel.Padding = new Padding(12);
            panel.Controls.Add(_liveSummaryLabel);

            var outer = new SplitContainer();
            outer.Dock = DockStyle.Fill;
            outer.Orientation = Orientation.Horizontal;
            outer.SplitterDistance = 255;

            var upper = new SplitContainer();
            upper.Dock = DockStyle.Fill;
            upper.SplitterDistance = 640;

            var iptvPanel = new Panel();
            iptvPanel.Dock = DockStyle.Fill;

            _iptvSummaryLabel = new Label();
            _iptvSummaryLabel.Dock = DockStyle.Top;
            _iptvSummaryLabel.Height = 56;
            _iptvSummaryLabel.ForeColor = Color.White;
            _iptvSummaryLabel.Padding = new Padding(10, 8, 10, 4);
            iptvPanel.Controls.Add(_iptvSummaryLabel);

            var iptvActions = new Panel();
            iptvActions.Dock = DockStyle.Top;
            iptvActions.Height = 40;
            iptvActions.BackColor = Color.FromArgb(11, 33, 51);
            iptvActions.Controls.Add(CreateComposerButton("Use IPTV", 12, 8, delegate { RouteSelectedIptvInput(); }));
            iptvActions.Controls.Add(CreateComposerButton("Release", 104, 8, delegate { ReleaseActiveIptvInput(); }));
            iptvPanel.Controls.Add(iptvActions);

            _iptvInputList = CreateListView("Input", 160, "Protocol", 70, "Status", 90, "Latency", 100, "Reconnect", 75, "URL", 300);
            iptvPanel.Controls.Add(_iptvInputList);

            var outputPanel = new Panel();
            outputPanel.Dock = DockStyle.Fill;

            _liveDistributionSummaryLabel = new Label();
            _liveDistributionSummaryLabel.Dock = DockStyle.Top;
            _liveDistributionSummaryLabel.Height = 56;
            _liveDistributionSummaryLabel.ForeColor = Color.White;
            _liveDistributionSummaryLabel.Padding = new Padding(10, 8, 10, 4);
            outputPanel.Controls.Add(_liveDistributionSummaryLabel);

            var outputActions = new Panel();
            outputActions.Dock = DockStyle.Top;
            outputActions.Height = 40;
            outputActions.BackColor = Color.FromArgb(11, 33, 51);
            outputActions.Controls.Add(CreateComposerButton("Start", 12, 8, delegate { StartSelectedLiveStreamOutput(); }));
            outputActions.Controls.Add(CreateComposerButton("Stop", 104, 8, delegate { StopSelectedLiveStreamOutput(); }));
            outputPanel.Controls.Add(outputActions);

            _liveStreamOutputList = CreateListView("Output", 160, "Destination", 120, "Protocol", 70, "Active", 60, "Health", 90, "Viewers", 70, "URL", 260);
            outputPanel.Controls.Add(_liveStreamOutputList);

            upper.Panel1.Controls.Add(WrapPanel("IPTV Input Desk", iptvPanel));
            upper.Panel2.Controls.Add(WrapPanel("Live Stream Outputs", outputPanel));
            outer.Panel1.Controls.Add(upper);

            var lower = new SplitContainer();
            lower.Dock = DockStyle.Fill;
            lower.SplitterDistance = 520;

            _transcodeList = CreateListView("Engine", 150, "Accel", 100, "Device", 160, "Outputs", 180, "CPU", 55, "GPU", 55, "Latency", 70);
            lower.Panel1.Controls.Add(WrapPanel("Hardware Transcoding", _transcodeList));

            _interactiveList = CreateListView("Kind", 70, "Prompt", 240, "Responses", 90, "Moderated", 80, "Leaderboard / Status", 260);
            lower.Panel2.Controls.Add(WrapPanel("Viewer Interaction Desk", _interactiveList));

            outer.Panel2.Controls.Add(lower);
            panel.Controls.Add(outer);
            return panel;
        }

        private Control BuildVirtualPlayoutPage()
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;

            _virtualPlayoutSummaryLabel = new Label();
            _virtualPlayoutSummaryLabel.Dock = DockStyle.Top;
            _virtualPlayoutSummaryLabel.Height = 70;
            _virtualPlayoutSummaryLabel.ForeColor = Color.White;
            _virtualPlayoutSummaryLabel.Padding = new Padding(12);
            panel.Controls.Add(_virtualPlayoutSummaryLabel);

            var actionPanel = new Panel();
            actionPanel.Dock = DockStyle.Top;
            actionPanel.Height = 40;
            actionPanel.BackColor = Color.FromArgb(11, 33, 51);
            actionPanel.Controls.Add(CreateComposerButton("RSS Sync", 12, 8, delegate { SyncVirtualPlayoutRss(); }));
            actionPanel.Controls.Add(CreateComposerButton("Vote Win", 104, 8, delegate { PromoteVirtualVoteWinner(); }));
            actionPanel.Controls.Add(CreateComposerButton("PIP", 196, 8, delegate { ToggleVirtualPip(); }));
            actionPanel.Controls.Add(CreateComposerButton("Run App", 288, 8, delegate { RunSelectedVirtualApp(); }));
            panel.Controls.Add(actionPanel);

            var outer = new SplitContainer();
            outer.Dock = DockStyle.Fill;
            outer.Orientation = Orientation.Horizontal;
            outer.SplitterDistance = 280;

            var upper = new SplitContainer();
            upper.Dock = DockStyle.Fill;
            upper.SplitterDistance = 770;

            _virtualPlayoutScheduleList = CreateListView("Start", 90, "Title", 220, "Trigger", 120, "Source", 110, "Flags", 140, "Secondary", 140, "Subtitles", 120);
            upper.Panel1.Controls.Add(WrapPanel("24/7 Automation Schedule", _virtualPlayoutScheduleList));

            _virtualPlayoutRssList = CreateListView("Feed", 150, "Block", 130, "Stories", 55, "Updated", 70, "Mode", 160, "Headline", 260);
            upper.Panel2.Controls.Add(WrapPanel("RSS and Automatic Blocks", _virtualPlayoutRssList));

            outer.Panel1.Controls.Add(upper);

            var lower = new SplitContainer();
            lower.Dock = DockStyle.Fill;
            lower.SplitterDistance = 770;

            _virtualPlayoutSecondaryList = CreateListView("Secondary Event", 170, "Type", 110, "Layer", 120, "Trigger", 120, "Timing", 95, "Active", 60, "Content", 260);
            lower.Panel1.Controls.Add(WrapPanel("Graphics, Titles, Crawls and PIP", _virtualPlayoutSecondaryList));

            var right = new SplitContainer();
            right.Dock = DockStyle.Fill;
            right.Orientation = Orientation.Horizontal;
            right.SplitterDistance = 190;

            _virtualPlayoutApplicationList = CreateListView("Application", 150, "Language", 110, "Scope", 150, "Last Run", 80, "Entry Point", 230);
            right.Panel1.Controls.Add(WrapPanel("Built-In Script and App Hooks", _virtualPlayoutApplicationList));

            _virtualPlayoutDeviceList = CreateListView("Device", 160, "Interface", 120, "Role", 150, "Status", 80, "Trigger", 110, "Notes", 230);
            right.Panel2.Controls.Add(WrapPanel("External Devices and Broadcast I/O", _virtualPlayoutDeviceList));

            lower.Panel2.Controls.Add(right);
            outer.Panel2.Controls.Add(lower);

            panel.Controls.Add(outer);
            return panel;
        }

        private Control BuildRevenuePage()
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;

            _revenueSummaryLabel = new Label();
            _revenueSummaryLabel.Dock = DockStyle.Top;
            _revenueSummaryLabel.Height = 60;
            _revenueSummaryLabel.ForeColor = Color.White;
            _revenueSummaryLabel.Padding = new Padding(12);
            panel.Controls.Add(_revenueSummaryLabel);

            _campaignList = CreateListView("Campaign", 180, "Sponsor", 140, "Placement", 140, "Budget", 80, "Today", 80, "Impr.", 80, "Completion", 90, "Active", 60);
            panel.Controls.Add(WrapPanel("Advertising and Subscription Dashboard", _campaignList));
            return panel;
        }

        private Control BuildAdminPage()
        {
            var split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.SplitterDistance = 580;

            _channelAdminList = CreateListView("Channel", 180, "Mode", 90, "Visibility", 90, "Aspect", 70, "Timezone", 70, "Primary Output", 260);
            split.Panel1.Controls.Add(WrapPanel("Channel Management", _channelAdminList));

            var right = new SplitContainer();
            right.Dock = DockStyle.Fill;
            right.Orientation = Orientation.Horizontal;
            right.SplitterDistance = 220;

            var accountPanel = new Panel();
            accountPanel.Dock = DockStyle.Fill;
            _accountSummaryLabel = new Label();
            _accountSummaryLabel.Dock = DockStyle.Top;
            _accountSummaryLabel.Height = 52;
            _accountSummaryLabel.ForeColor = Color.White;
            _accountSummaryLabel.Padding = new Padding(10, 8, 10, 4);
            accountPanel.Controls.Add(_accountSummaryLabel);

            _accountList = CreateListView("User", 120, "Edition", 120, "Windows", 70, "Roles", 190, "Last Login", 95);
            accountPanel.Controls.Add(_accountList);
            right.Panel1.Controls.Add(WrapPanel("Windows Users and MeTVe Pro Accounts", accountPanel));

            _auditList = CreateListView("Time", 90, "User", 90, "Action", 160, "Detail", 360);
            right.Panel2.Controls.Add(WrapPanel("Audit Trail", _auditList));
            split.Panel2.Controls.Add(right);
            return split;
        }

        private GroupBox WrapPanel(string title, Control control)
        {
            var box = new GroupBox();
            box.Text = title;
            box.Dock = DockStyle.Fill;
            box.Padding = new Padding(8);
            box.ForeColor = Color.White;
            box.BackColor = Color.FromArgb(8, 24, 38);

            control.Dock = DockStyle.Fill;
            box.Controls.Add(control);
            return box;
        }

        private ListView CreateListView(params object[] columns)
        {
            var list = new ListView();
            list.View = View.Details;
            list.FullRowSelect = true;
            list.GridLines = true;
            list.HideSelection = false;
            list.BackColor = Color.FromArgb(12, 40, 60);
            list.ForeColor = Color.White;
            list.Dock = DockStyle.Fill;
            list.MultiSelect = false;
            list.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            SetDoubleBuffered(list);

            for (int i = 0; i < columns.Length; i += 2)
            {
                list.Columns.Add(Convert.ToString(columns[i]), Convert.ToInt32(columns[i + 1]));
            }

            return list;
        }

        private void BindEvents()
        {
            _engine.StateChanged += delegate { RefreshAll(); };
            _channelSelector.SelectedIndexChanged += delegate { SelectedChannelChanged(); };
            _scheduleDatePicker.ValueChanged += delegate { RefreshSchedulePage(); };
            _graphicsTemplateList.DoubleClick += delegate { TriggerSelectedOverlay(); };
            _channelAdminList.Click += delegate { SyncChannelFromAdminList(); };
            _smsInboxList.DoubleClick += delegate { PushSelectedSms(); };
            _pollList.DoubleClick += delegate { ActivateSelectedPoll(); };
            _meterList.DoubleClick += delegate { ActivateSelectedMeter(); };
            _titleTemplateList.DoubleClick += delegate { TriggerManualTitleFromTemplate(); };
            _songList.Click += delegate { PopulateSongEditor(); };
            _songList.DoubleClick += delegate { PopulateSongEditor(); };
            _iptvInputList.DoubleClick += delegate { RouteSelectedIptvInput(); };
            _liveStreamOutputList.DoubleClick += delegate { StartSelectedLiveStreamOutput(); };
            _customChannelList.DoubleClick += delegate { SelectCustomChannelFromPersonalTv(); };
            _virtualPlayoutApplicationList.DoubleClick += delegate { RunSelectedVirtualApp(); };
        }

        private void SelectedChannelChanged()
        {
            if (_channelSelector.SelectedItem == null)
            {
                return;
            }

            _selectedChannelId = Convert.ToString(((SelectorItem)_channelSelector.SelectedItem).Value);
            HighlightSelectedChannel();
            RefreshAll();
        }

        private void ScheduleListItemDrag(object sender, ItemDragEventArgs e)
        {
            if (_scheduleList.SelectedItems.Count == 0)
            {
                return;
            }

            _draggedScheduleItemId = Convert.ToString(_scheduleList.SelectedItems[0].Tag);
            _scheduleList.DoDragDrop(e.Item, DragDropEffects.Move);
        }

        private void ScheduleListDragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }

        private void ScheduleListDragDrop(object sender, DragEventArgs e)
        {
            if (string.IsNullOrEmpty(_draggedScheduleItemId))
            {
                return;
            }

            Point clientPoint = _scheduleList.PointToClient(new Point(e.X, e.Y));
            var target = _scheduleList.GetItemAt(clientPoint.X, clientPoint.Y);
            string targetId = target != null ? Convert.ToString(target.Tag) : string.Empty;
            var channel = GetSelectedChannel();
            if (channel == null)
            {
                return;
            }

            _engine.ReorderDayScheduleByIds(channel.Id, _scheduleDatePicker.Value.Date, channel.UtcOffsetHours, _draggedScheduleItemId, targetId);
            _draggedScheduleItemId = null;
        }

        private void RefreshAll()
        {
            PopulateChannelSelector();
            RefreshHeader();
            RefreshDashboard();
            RefreshProgramPage();
            RefreshSchedulePage();
            RefreshOnlineSchedulePage();
            RefreshPersonalTvPage();
            RefreshVideoTitlerPage();
            RefreshMusicStudioPage();
            RefreshLibraryPage();
            RefreshGraphicsPage();
            RefreshLivePage();
            RefreshVirtualPlayoutPage();
            RefreshRevenuePage();
            RefreshAdminPage();
            UpdateStatusBar();
        }

        private void RefreshHeader()
        {
            int channelCount = _engine.Snapshot.Channels.Count;
            int liveCount = _engine.GetRuntimeStates().Count(s => s.IsLive);
            int alertCount = _engine.Snapshot.Alerts.Count(a => a.Severity == AlertSeverity.Critical || a.Severity == AlertSeverity.Warning);
            int viewerTotal = _engine.Snapshot.ViewerMetrics.Sum(v => v.CurrentViewers);
            int smsPending = _engine.Snapshot.SmsInbox.Count(s => s.Approved && !s.UsedOnAir);
            int activeStreams = _engine.Snapshot.LiveStreamOutputs.Count(o => o.Active);
            int customChannelCount = _engine.Snapshot.Channels.Count(c => c.Id.IndexOf("-custom-", StringComparison.OrdinalIgnoreCase) >= 0);
            int rssCount = _engine.Snapshot.RssFeeds.Count(r => r.Active);
            _networkSummaryLabel.Text = "Network at a glance: " + channelCount + " channels | " + customChannelCount + " custom TV channels | " + liveCount + " live assist output(s) | " + activeStreams + " live stream output(s) | " + viewerTotal + " viewers | " + _engine.Snapshot.Campaigns.Count + " ad campaigns | " + smsPending + " SMS pending" +
                                        (_currentAccount != null ? " | Signed in: " + _currentAccount.DisplayName : string.Empty);
            _healthSummaryLabel.Text = "Legacy-ready open-source TV platform with simulated automation, personal media library curation, custom channel building, EPG publishing, Windows Media Player SDK preview, IPTV ingest, DVB-S style routing, hardware transcoding, media-server integration, mixed-mode scripting, RSS blocks, external-device control, filler continuity, failover, graphics, titling, GSM SMS overlays, music-video subtitle support, ForAir-16 traffic sync, monetization, and a five-year demo showcase window.\r\n" +
                                       "Warnings/Critical alerts: " + alertCount + " | Active RSS blocks: " + rssCount + " | Account edition: " + (_currentAccount != null ? _currentAccount.Edition : "Demo") + " | Snapshot clock: " + _engine.Snapshot.SimulatedUtc.ToLocalTime().ToString("dddd dd MMM yyyy HH:mm:ss");
        }

        private void RefreshDashboard()
        {
            var states = _engine.GetRuntimeStates();
            foreach (var channel in _engine.Snapshot.Channels.OrderBy(c => c.Name))
            {
                var runtime = states.FirstOrDefault(s => s.ChannelId == channel.Id);
                if (!_channelCards.ContainsKey(channel.Id))
                {
                    var card = new ChannelDeckControl();
                    card.SelectedCard += ChannelCardSelected;
                    card.ActionRequested += ChannelCardActionRequested;
                    _channelCards[channel.Id] = card;
                    _deckPanel.Controls.Add(card);
                }

                _channelCards[channel.Id].SetState(channel, runtime);
            }

            HighlightSelectedChannel();
            PopulateAlerts();
            PopulateAsRun();

            var selectedChannel = GetSelectedChannel();
            var selectedState = states.FirstOrDefault(s => s.ChannelId == _selectedChannelId);
            var latestSms = _engine.GetSmsInbox(_selectedChannelId).FirstOrDefault();
            _previewSurface.SetState(selectedChannel, selectedState, _engine.GetActiveOverlays(_selectedChannelId), _engine.GetPrimaryTitle(_selectedChannelId), _engine.GetActivePoll(_selectedChannelId), _engine.GetViewerMeters(_selectedChannelId), latestSms, _engine.GetTopSongs(_selectedChannelId, 3), _engine.GetOutputProfile(_selectedChannelId));
            if (_wmpPreview != null)
            {
                if (selectedChannel == null)
                {
                    _wmpPreview.StopPlayback();
                }
                else
                {
                    _wmpPreview.SetPlayback(_engine.GetPlaybackSource(_selectedChannelId));
                }
            }
        }

        private void RefreshProgramPage()
        {
            var channel = GetSelectedChannel();
            if (channel == null)
            {
                return;
            }

            var items = _engine.GetProgramWindow(channel.Id, 2, 5);
            var runtime = _engine.GetRuntimeStates().FirstOrDefault(s => s.ChannelId == channel.Id);
            _programList.BeginUpdate();
            _programList.Items.Clear();
            foreach (var item in items)
            {
                var localStart = item.StartUtc.AddHours(channel.UtcOffsetHours);
                var row = new ListViewItem(localStart.ToString("ddd HH:mm:ss"));
                row.SubItems.Add(FormatDuration(item.DurationSeconds));
                row.SubItems.Add(item.Title);
                row.SubItems.Add(item.Kind.ToString());
                row.SubItems.Add(BuildFlags(item));
                row.SubItems.Add(item.Notes ?? string.Empty);
                if (runtime != null && runtime.CurrentItemId == item.Id)
                {
                    row.BackColor = Color.FromArgb(110, 20, 82, 46);
                }
                _programList.Items.Add(row);
            }
            _programList.EndUpdate();

            if (runtime != null)
            {
                _programSummaryLabel.Text = channel.Name + " program window\r\n" +
                                            "Now: " + runtime.CurrentTitle + " | Next: " + runtime.NextTitle +
                                            "\r\nForAir-16 automation, permanent titles, now/next templates, music and weather titler hooks are available on this channel.";
            }
        }

        private void PopulateAlerts()
        {
            _alertsList.BeginUpdate();
            _alertsList.Items.Clear();
            foreach (var alert in _engine.Snapshot.Alerts.Take(18))
            {
                var item = new ListViewItem(alert.TimeUtc.ToLocalTime().ToString("HH:mm:ss"));
                item.SubItems.Add(alert.Severity.ToString());
                item.SubItems.Add(GetChannelName(alert.ChannelId));
                item.SubItems.Add(alert.Source);
                item.SubItems.Add(alert.Message);
                if (alert.Severity == AlertSeverity.Critical)
                {
                    item.BackColor = Color.FromArgb(120, 76, 20, 20);
                }
                else if (alert.Severity == AlertSeverity.Warning)
                {
                    item.BackColor = Color.FromArgb(120, 74, 56, 18);
                }
                _alertsList.Items.Add(item);
            }
            _alertsList.EndUpdate();
        }

        private void PopulateAsRun()
        {
            _asRunList.BeginUpdate();
            _asRunList.Items.Clear();
            foreach (var entry in _engine.Snapshot.AsRunLog.Take(18))
            {
                var item = new ListViewItem(entry.TimeUtc.ToLocalTime().ToString("HH:mm:ss"));
                item.SubItems.Add(GetChannelName(entry.ChannelId));
                item.SubItems.Add(entry.Title);
                item.SubItems.Add(entry.Kind.ToString());
                item.SubItems.Add(entry.Result);
                item.SubItems.Add(FormatDuration(entry.DurationSeconds));
                _asRunList.Items.Add(item);
            }
            _asRunList.EndUpdate();
        }

        private void RefreshSchedulePage()
        {
            var channel = GetSelectedChannel();
            if (channel == null)
            {
                return;
            }

            var items = _engine.GetScheduleForChannelDay(channel.Id, _scheduleDatePicker.Value.Date, channel.UtcOffsetHours);
            _scheduleList.BeginUpdate();
            _scheduleList.Items.Clear();
            foreach (var item in items)
            {
                var listItem = new ListViewItem(item.StartUtc.AddHours(channel.UtcOffsetHours).ToString("HH:mm:ss"));
                listItem.SubItems.Add(FormatDuration(item.DurationSeconds));
                listItem.SubItems.Add(item.Title);
                listItem.SubItems.Add(item.Kind.ToString());
                listItem.SubItems.Add(item.Transition.ToString());
                listItem.SubItems.Add(BuildFlags(item));
                listItem.SubItems.Add(item.Notes ?? string.Empty);
                listItem.Tag = item.Id;
                if (item.EmergencyOverride)
                {
                    listItem.BackColor = Color.FromArgb(110, 85, 22, 22);
                }
                else if (item.Kind == ScheduleKind.Live)
                {
                    listItem.BackColor = Color.FromArgb(110, 78, 62, 16);
                }
                else if (item.Kind == ScheduleKind.Filler)
                {
                    listItem.BackColor = Color.FromArgb(110, 20, 54, 76);
                }
                _scheduleList.Items.Add(listItem);
            }
            _scheduleList.EndUpdate();

            _scheduleInsights.Items.Clear();
            foreach (string insight in BuildScheduleInsights(items))
            {
                _scheduleInsights.Items.Add(insight);
            }

            _scheduleHintLabel.Text = channel.Name + " local day " + _scheduleDatePicker.Value.ToShortDateString() + "\r\n" +
                                      "Timezone UTC" + (channel.UtcOffsetHours >= 0 ? "+" : string.Empty) + channel.UtcOffsetHours +
                                      " | Five-year demo showcase window active. Drag items to resequence the rundown. Fixed-start events stay visible, GPI/hot-key capable items keep their trigger profiles, and filler loops can be inserted automatically.";
        }

        private void RefreshOnlineSchedulePage()
        {
            var channel = GetSelectedChannel();
            if (channel == null)
            {
                return;
            }

            var published = _engine.GetPublishedSchedule(channel.Id);
            _onlineScheduleList.BeginUpdate();
            _onlineScheduleList.Items.Clear();
            foreach (var item in _engine.Snapshot.PublishedSchedules.OrderBy(p => p.ChannelId))
            {
                var row = new ListViewItem(item.PublishedUtc.ToLocalTime().ToString("HH:mm:ss"));
                row.SubItems.Add(item.PublicPath);
                row.SubItems.Add(item.Status);
                row.SubItems.Add(item.DayLabel);
                row.SubItems.Add(item.NowLine);
                row.SubItems.Add(item.NextLine);
                row.SubItems.Add(item.Summary);
                if (item.ChannelId == channel.Id)
                {
                    row.BackColor = Color.FromArgb(95, 16, 72, 102);
                }
                _onlineScheduleList.Items.Add(row);
            }
            _onlineScheduleList.EndUpdate();

            if (published != null)
            {
                var personalProfile = _engine.GetPersonalTvProfile(channel.Id);
                _onlineScheduleSummaryLabel.Text = channel.Name + " online schedule\r\n" +
                                                   "Path: " + published.PublicPath + " | Status: " + published.Status + " | Published: " + published.PublishedUtc.ToLocalTime().ToString("HH:mm:ss") +
                                                   "\r\n" + published.Summary +
                                                   (personalProfile != null ? " | EPG: " + personalProfile.EpgPath : string.Empty);
            }
        }

        private void RefreshPersonalTvPage()
        {
            var channel = GetSelectedChannel();
            if (channel == null)
            {
                return;
            }

            var profile = _engine.GetPersonalTvProfile(channel.Id);
            var epgItems = _engine.GetEpgEntries(channel.Id, _engine.Snapshot.SimulatedUtc.AddHours(channel.UtcOffsetHours).Date, 24);
            var devices = _engine.GetDeviceStreamEndpoints(channel.Id);
            var customChannels = _engine.GetCustomChannelsFromLibrary(channel.Id);
            var runtimes = _engine.GetRuntimeStates();

            _epgList.BeginUpdate();
            _epgList.Items.Clear();
            foreach (var entry in epgItems)
            {
                var row = new ListViewItem(entry.StartLocal.ToString("HH:mm"));
                row.SubItems.Add(entry.EndLocal.ToString("HH:mm"));
                row.SubItems.Add(entry.Title);
                row.SubItems.Add(entry.Category);
                row.SubItems.Add(entry.Kind);
                row.SubItems.Add(entry.Synopsis);
                _epgList.Items.Add(row);
            }
            _epgList.EndUpdate();

            _deviceStreamList.BeginUpdate();
            _deviceStreamList.Items.Clear();
            foreach (var device in devices)
            {
                var row = new ListViewItem(device.DeviceName);
                row.SubItems.Add(device.DeviceClass);
                row.SubItems.Add(device.Protocol);
                row.SubItems.Add(device.Status);
                row.SubItems.Add(device.SupportsEpg ? "Yes" : "No");
                row.SubItems.Add(device.Endpoint);
                row.SubItems.Add(device.Notes);
                _deviceStreamList.Items.Add(row);
            }
            _deviceStreamList.EndUpdate();

            _customChannelList.BeginUpdate();
            _customChannelList.Items.Clear();
            foreach (var customChannel in customChannels)
            {
                var customProfile = _engine.GetPersonalTvProfile(customChannel.Id);
                var runtime = runtimes.FirstOrDefault(r => r.ChannelId == customChannel.Id);
                var row = new ListViewItem(customChannel.Name);
                row.Tag = customChannel.Id;
                row.SubItems.Add(customChannel.Mode.ToString());
                row.SubItems.Add(customProfile != null && customProfile.ClassicTvMode ? "Classic" : "Flexible");
                row.SubItems.Add(customProfile != null && !string.IsNullOrEmpty(customProfile.EpgPath) ? "Yes" : "No");
                row.SubItems.Add(runtime != null ? runtime.ActiveStreamCount.ToString() : "0");
                row.SubItems.Add(customProfile != null ? customProfile.Summary : customChannel.Tagline);
                _customChannelList.Items.Add(row);
            }
            _customChannelList.EndUpdate();

            _personalTvSummaryLabel.Text = "MeTVe transforms your personal media library into live, custom TV channels\r\n" +
                                           channel.Name + " can be curated into a classic TV experience with EPG, channel scheduling, media-server linked libraries, seamless hardware-accelerated streaming paths for desktop, browser, mobile, tablet, and smart-TV playback, plus a five-year demo showcase timeline." +
                                           (customChannels.Count > 0 ? "\r\nCustom channels already generated from this library: " + customChannels.Count : string.Empty);

            if (profile != null)
            {
                _personalTvProfileLabel.Text = profile.ExperienceName + " | Favorites: " + profile.FavoriteCategories + " | Device focus: " + profile.DeviceFocus +
                                               "\r\nEPG: " + profile.EpgPath + " | Open-source: " + (profile.OpenSourceEdition ? "Yes" : "No") + " | Last curated: " + profile.LastCuratedUtc.ToLocalTime().ToString("HH:mm:ss") + " | " + profile.Summary;
            }
            else
            {
                _personalTvProfileLabel.Text = channel.Name + " personal TV profile is ready to be created from the media library. Use Build TV to generate a dedicated live custom channel.";
            }
        }

        private void RefreshVideoTitlerPage()
        {
            var channel = GetSelectedChannel();
            if (channel == null)
            {
                return;
            }

            string selectedSmsId = _smsInboxList.SelectedItems.Count > 0 ? Convert.ToString(_smsInboxList.SelectedItems[0].Tag) : string.Empty;
            string selectedPollId = _pollList.SelectedItems.Count > 0 ? Convert.ToString(_pollList.SelectedItems[0].Tag) : string.Empty;
            string selectedMeterId = _meterList.SelectedItems.Count > 0 ? Convert.ToString(_meterList.SelectedItems[0].Tag) : string.Empty;
            string selectedTemplateId = _titleTemplateList.SelectedItems.Count > 0 ? Convert.ToString(_titleTemplateList.SelectedItems[0].Tag) : string.Empty;

            var smsItems = _engine.GetSmsInbox(channel.Id);
            _smsInboxList.BeginUpdate();
            _smsInboxList.Items.Clear();
            foreach (var sms in smsItems)
            {
                var row = new ListViewItem(sms.ReceivedUtc.ToLocalTime().ToString("HH:mm:ss"));
                row.SubItems.Add(sms.SenderName);
                row.SubItems.Add(sms.Kind.ToString());
                row.SubItems.Add(sms.Approved ? "Yes" : "No");
                row.SubItems.Add(sms.UsedOnAir ? "Yes" : "No");
                row.SubItems.Add(sms.MessageText);
                row.Tag = sms.Id;
                if (!sms.UsedOnAir && sms.Approved)
                {
                    row.BackColor = Color.FromArgb(80, 24, 78, 50);
                }
                _smsInboxList.Items.Add(row);
                if (sms.Id == selectedSmsId)
                {
                    row.Selected = true;
                }
            }
            _smsInboxList.EndUpdate();

            _pollList.BeginUpdate();
            _pollList.Items.Clear();
            foreach (var poll in _engine.GetPollSessions(channel.Id))
            {
                var row = new ListViewItem(poll.Title);
                row.SubItems.Add(poll.Active ? "Yes" : "No");
                row.SubItems.Add(poll.ShowChartOverlay ? "Yes" : "No");
                row.SubItems.Add(poll.Prompt);
                row.SubItems.Add(poll.Options.Sum(o => o.Votes).ToString());
                row.Tag = poll.Id;
                if (poll.Active)
                {
                    row.BackColor = Color.FromArgb(80, 80, 62, 16);
                }
                _pollList.Items.Add(row);
                if (poll.Id == selectedPollId)
                {
                    row.Selected = true;
                }
            }
            _pollList.EndUpdate();

            _meterList.BeginUpdate();
            _meterList.Items.Clear();
            foreach (var meter in _engine.GetViewerMeters(channel.Id))
            {
                var row = new ListViewItem(meter.Name);
                row.SubItems.Add(meter.LeftLabel + " " + meter.LeftScore + "%");
                row.SubItems.Add(meter.RightLabel + " " + meter.RightScore + "%");
                row.SubItems.Add(meter.Active ? "Yes" : "No");
                row.SubItems.Add(meter.UpdatedUtc.ToLocalTime().ToString("HH:mm:ss"));
                row.Tag = meter.Id;
                if (meter.Active)
                {
                    row.BackColor = Color.FromArgb(80, 72, 30, 86);
                }
                _meterList.Items.Add(row);
                if (meter.Id == selectedMeterId)
                {
                    row.Selected = true;
                }
            }
            _meterList.EndUpdate();

            _titleTemplateList.BeginUpdate();
            _titleTemplateList.Items.Clear();
            foreach (var template in _engine.GetTitleTemplates())
            {
                var row = new ListViewItem(template.Name);
                row.SubItems.Add(template.Category);
                row.SubItems.Add(template.Mode);
                row.SubItems.Add(template.Permanent ? "Yes" : "No");
                row.SubItems.Add(template.ExampleHeadline);
                row.Tag = template.Id;
                _titleTemplateList.Items.Add(row);
                if (template.Id == selectedTemplateId)
                {
                    row.Selected = true;
                }
            }
            _titleTemplateList.EndUpdate();

            _titleEventList.BeginUpdate();
            _titleEventList.Items.Clear();
            foreach (var title in _engine.GetTitleEvents(channel.Id).Take(20))
            {
                var row = new ListViewItem(title.ActivatedUtc.ToLocalTime().ToString("HH:mm:ss"));
                row.SubItems.Add(title.Source);
                row.SubItems.Add(title.Headline);
                row.SubItems.Add(title.SubHeadline);
                row.SubItems.Add(title.Active ? "Yes" : "No");
                if (title.Active)
                {
                    row.BackColor = Color.FromArgb(70, 16, 64, 90);
                }
                _titleEventList.Items.Add(row);
            }
            _titleEventList.EndUpdate();

            var automation = _engine.GetAutomationProfile(channel.Id);
            _titlerSummaryLabel.Text = channel.Name + " video titler and GSM automation\r\n" +
                                       "SMS inbox, chat crawl, election poll chart, Love Meter, Friends Meter, permanent titles, and ForAir-16 traffic sync are active." +
                                       (automation != null ? "\r\nTraffic: " + automation.TrafficSystem + " | Playout: " + automation.PlayoutSystem + " | Last sync: " + automation.LastPlaylistSyncUtc.ToLocalTime().ToString("HH:mm:ss") : string.Empty);
        }

        private void RefreshMusicStudioPage()
        {
            var channel = GetSelectedChannel();
            if (channel == null)
            {
                return;
            }

            string selectedSongId = _songList.SelectedItems.Count > 0 ? Convert.ToString(_songList.SelectedItems[0].Tag) : string.Empty;
            string selectedSpotId = _spotAdList.SelectedItems.Count > 0 ? Convert.ToString(_spotAdList.SelectedItems[0].Tag) : string.Empty;

            var songs = _engine.GetSongs(channel.Id);
            _songList.BeginUpdate();
            _songList.Items.Clear();
            foreach (var song in songs)
            {
                var row = new ListViewItem(song.Title);
                row.SubItems.Add(song.Artist);
                row.SubItems.Add(song.FilmName);
                row.SubItems.Add(song.SongNumber.ToString());
                row.SubItems.Add(song.Votes.ToString());
                row.SubItems.Add(song.SourceFormat);
                row.SubItems.Add(song.IsMusicVideo ? "Yes" : "Audio");
                row.SubItems.Add(song.HasSubtitles ? song.SubtitleLanguages : "None");
                row.SubItems.Add(song.Online ? "Yes" : "No");
                row.Tag = song.Id;
                if (song.Id == selectedSongId)
                {
                    row.Selected = true;
                }
                _songList.Items.Add(row);
            }
            _songList.EndUpdate();

            _spotAdList.BeginUpdate();
            _spotAdList.Items.Clear();
            foreach (var ad in _engine.GetSpotAds(channel.Id))
            {
                var row = new ListViewItem(ad.Name);
                row.SubItems.Add(FormatDuration(ad.DurationSeconds));
                row.SubItems.Add(ad.PlayMode);
                row.SubItems.Add(ad.Options);
                row.SubItems.Add(ad.Online ? "Yes" : "No");
                row.Tag = ad.Id;
                if (ad.Id == selectedSpotId)
                {
                    row.Selected = true;
                }
                _spotAdList.Items.Add(row);
            }
            _spotAdList.EndUpdate();

            _bannerList.BeginUpdate();
            _bannerList.Items.Clear();
            foreach (var banner in _engine.GetBannerAds(channel.Id))
            {
                var row = new ListViewItem(banner.Name);
                row.SubItems.Add(banner.Sponsor);
                row.SubItems.Add(banner.ImageFormat);
                row.SubItems.Add(banner.TransitionName);
                row.SubItems.Add(banner.Online ? "Yes" : "No");
                _bannerList.Items.Add(row);
            }
            _bannerList.EndUpdate();

            _scrollList.BeginUpdate();
            _scrollList.Items.Clear();
            foreach (var scroll in _engine.GetScrollMessages(channel.Id))
            {
                var row = new ListViewItem(scroll.Kind.ToString());
                row.SubItems.Add(scroll.Line1);
                row.SubItems.Add(scroll.Line2);
                row.SubItems.Add(scroll.Active ? "Yes" : "No");
                row.SubItems.Add(scroll.Speed.ToString());
                _scrollList.Items.Add(row);
            }
            _scrollList.EndUpdate();

            _snapshotList.BeginUpdate();
            _snapshotList.Items.Clear();
            foreach (var shot in _engine.GetSnapshotGrabs(channel.Id).Take(20))
            {
                var row = new ListViewItem(shot.CapturedUtc.ToLocalTime().ToString("HH:mm:ss"));
                row.SubItems.Add(shot.Title);
                row.SubItems.Add(shot.ImagePath);
                row.SubItems.Add(shot.AutoGrab ? "Yes" : "No");
                _snapshotList.Items.Add(row);
            }
            _snapshotList.EndUpdate();

            _smsReplyList.BeginUpdate();
            _smsReplyList.Items.Clear();
            foreach (var reply in _engine.Snapshot.SmsReplyLog.Where(r => r.ChannelId == channel.Id).Take(20))
            {
                var row = new ListViewItem(reply.SentUtc.ToLocalTime().ToString("HH:mm:ss"));
                row.SubItems.Add(reply.RecipientMasked);
                row.SubItems.Add(reply.ReplyText);
                _smsReplyList.Items.Add(row);
            }
            _smsReplyList.EndUpdate();

            var modem = _engine.GetGsmModem(channel.Id);
            if (modem != null)
            {
                _modemSummaryLabel.Text = "GSM Modem: " + modem.DeviceName + " | Network " + modem.NetworkName + " | Battery " + modem.BatteryLevel + "% | Signal " + modem.SignalLevel + "% | Auto Reply " + (modem.AutoReplyEnabled ? "On" : "Off");
            }

            var output = _engine.GetOutputProfile(channel.Id);
            var transcoding = _engine.GetHardwareTranscodingProfile(channel.Id);
            if (output != null)
            {
                _outputSummaryLabel.Text = "Output: " + output.Resolution + " " + output.ColorDepth + "bit | GPU " + output.PreferredGpu + " | Engine " + output.PlaybackEngine + " | Zoom " + output.ZoomMode + " | Preview " + (output.PreviewEnabled ? "On" : "Off") + " | Drag logo/clock/graph on preview";
                if (transcoding != null)
                {
                    _outputSummaryLabel.Text += "\r\nHardware Transcoding: " + transcoding.AccelerationApi + " on " + transcoding.DeviceName + " | GPU " + transcoding.GpuUsage + "%";
                }
            }

            int musicVideos = songs.Count(s => s.IsMusicVideo);
            int subtitleReady = songs.Count(s => s.HasSubtitles);
            _musicSummaryLabel.Text = channel.Name + " stand-alone music and SMS automation\r\n" +
                                       "Multi-select songs then queue them with spot ads, edit title/path/snapshot live, trigger SSG, and monitor banners, scrollers, modem state, masked caller IDs, and auto-reply sponsor messages." +
                                       "\r\nMusic videos: " + musicVideos + " | Subtitle-ready tracks: " + subtitleReady + " | Open-source jukebox workflow ready for classic TV music blocks.";

            PopulateSongEditor();
        }

        private IEnumerable<string> BuildScheduleInsights(IList<ScheduleItem> items)
        {
            if (items.Count == 0)
            {
                yield return "No items scheduled for this local day.";
                yield break;
            }

            yield return "Fixed starts: " + items.Count(i => i.FixedStart);
            yield return "Live windows: " + items.Count(i => i.Kind == ScheduleKind.Live);
            yield return "Commercial blocks: " + items.Count(i => i.Kind == ScheduleKind.Ad);
            yield return "Filler segments: " + items.Count(i => i.Kind == ScheduleKind.Filler);

            for (int i = 0; i < items.Count - 1; i++)
            {
                int gapSeconds = (int)(items[i + 1].StartUtc - items[i].GetEndUtc()).TotalSeconds;
                if (gapSeconds > 0)
                {
                    yield return "Gap detected after " + items[i].Title + ": " + FormatDuration(gapSeconds);
                }
            }

            var first = items[0];
            var last = items[items.Count - 1];
            yield return "Rundown span: " + first.StartUtc.ToLocalTime().ToString("HH:mm") + " - " + last.GetEndUtc().ToLocalTime().ToString("HH:mm");
        }

        private void RefreshLibraryPage()
        {
            string channelId = !string.IsNullOrEmpty(_selectedChannelId) ? _selectedChannelId : "shared";
            var mediaServers = _engine.GetMediaServerConnections(channelId);

            _libraryList.BeginUpdate();
            _libraryList.Items.Clear();
            foreach (var asset in _engine.Snapshot.Assets.OrderBy(a => a.Category).ThenBy(a => a.Title))
            {
                var item = new ListViewItem(asset.Title);
                item.SubItems.Add(asset.Kind.ToString());
                item.SubItems.Add(asset.Format);
                item.SubItems.Add(asset.Resolution);
                item.SubItems.Add(FormatDuration(asset.DurationSeconds));
                item.SubItems.Add(asset.ChannelScope);
                item.SubItems.Add("v" + asset.Version);
                item.SubItems.Add(asset.Status);
                item.SubItems.Add(asset.Source);
                if (!asset.IsPlayable)
                {
                    item.BackColor = Color.FromArgb(110, 92, 26, 26);
                }
                else if (asset.Shared)
                {
                    item.BackColor = Color.FromArgb(70, 18, 58, 74);
                }
                _libraryList.Items.Add(item);
            }
            _libraryList.EndUpdate();

            _mediaServerList.BeginUpdate();
            _mediaServerList.Items.Clear();
            foreach (var server in mediaServers)
            {
                var row = new ListViewItem(server.Name);
                row.SubItems.Add(server.Platform);
                row.SubItems.Add(server.LibraryName);
                row.SubItems.Add(server.SyncStatus);
                row.SubItems.Add(server.SyncedItems.ToString());
                row.SubItems.Add(server.LastSyncUtc.ToLocalTime().ToString("HH:mm"));
                row.SubItems.Add(server.BaseUrl);
                if (!server.Reachable)
                {
                    row.BackColor = Color.FromArgb(110, 92, 26, 26);
                }
                else if (server.ChannelScope == "shared")
                {
                    row.BackColor = Color.FromArgb(70, 18, 58, 74);
                }
                _mediaServerList.Items.Add(row);
            }
            _mediaServerList.EndUpdate();

            int external = _engine.Snapshot.Assets.Count(a => a.IsExternal);
            int archive = _engine.Snapshot.Assets.Count(a => a.Kind == MediaKind.Archive);
            int shared = _engine.Snapshot.Assets.Count(a => a.Shared);
            int serverTotal = _engine.Snapshot.MediaServerConnections.Count;
            _librarySummaryLabel.Text = "Assets " + _engine.Snapshot.Assets.Count + " | Shared " + shared + " | External links " + external + " | Archive restorations " + archive + " | Media servers " + serverTotal +
                                        "\r\nOpen-source library layer with Plex, Jellyfin, Emby, IPTV-ready assets, subtitle support, and personal-TV channel curation across local and shared libraries.";
        }

        private void RefreshGraphicsPage()
        {
            _graphicsTemplateList.BeginUpdate();
            _graphicsTemplateList.Items.Clear();
            foreach (var template in _engine.Snapshot.OverlayTemplates)
            {
                var item = new ListViewItem(template.Name);
                item.SubItems.Add(template.Trigger);
                item.SubItems.Add(template.Layer);
                item.SubItems.Add(template.Animated ? "Yes" : "No");
                item.SubItems.Add(template.Mode);
                item.SubItems.Add(template.PreviewText);
                item.Tag = template.Id;
                _graphicsTemplateList.Items.Add(item);
            }
            _graphicsTemplateList.EndUpdate();

            _graphicsActiveList.BeginUpdate();
            _graphicsActiveList.Items.Clear();
            foreach (var active in _engine.GetActiveOverlays(_selectedChannelId))
            {
                var template = _engine.Snapshot.OverlayTemplates.FirstOrDefault(t => t.Id == active.TemplateId);
                var item = new ListViewItem(template != null ? template.Name : active.TemplateId);
                item.SubItems.Add(active.Text);
                item.SubItems.Add(active.EndUtc.ToLocalTime().ToString("HH:mm:ss"));
                _graphicsActiveList.Items.Add(item);
            }
            _graphicsActiveList.EndUpdate();

            _graphicsSummaryLabel.Text = "Template-driven graphics stack for " + GetChannelName(_selectedChannelId) +
                                         "\r\nAvailable layers include animated bugs, lower thirds, tickers, countdowns, PIP, and RTL viewer crawls. Double-click a template to trigger it.";
        }

        private void RefreshLivePage()
        {
            var channel = GetSelectedChannel();
            if (channel == null)
            {
                return;
            }

            string selectedInputId = _iptvInputList.SelectedItems.Count > 0 ? Convert.ToString(_iptvInputList.SelectedItems[0].Tag) : string.Empty;
            string selectedOutputId = _liveStreamOutputList.SelectedItems.Count > 0 ? Convert.ToString(_liveStreamOutputList.SelectedItems[0].Tag) : string.Empty;

            _iptvInputList.BeginUpdate();
            _iptvInputList.Items.Clear();
            foreach (var input in _engine.GetIptvInputs(channel.Id))
            {
                var row = new ListViewItem(input.Name);
                row.SubItems.Add(input.Protocol);
                row.SubItems.Add(input.HealthStatus);
                row.SubItems.Add(input.LatencyMode);
                row.SubItems.Add(input.AutoReconnect ? "Yes" : "No");
                row.SubItems.Add(input.StreamUrl);
                row.Tag = input.Id;
                if (input.Id == channel.ActiveIptvInputId)
                {
                    row.BackColor = Color.FromArgb(110, 18, 76, 54);
                }
                if (input.Id == selectedInputId)
                {
                    row.Selected = true;
                }
                _iptvInputList.Items.Add(row);
            }
            _iptvInputList.EndUpdate();

            _liveStreamOutputList.BeginUpdate();
            _liveStreamOutputList.Items.Clear();
            foreach (var output in _engine.GetLiveStreamOutputs(channel.Id))
            {
                var row = new ListViewItem(output.Name);
                row.SubItems.Add(output.Destination);
                row.SubItems.Add(output.Protocol);
                row.SubItems.Add(output.Active ? "Yes" : "No");
                row.SubItems.Add(output.HealthStatus);
                row.SubItems.Add(output.ViewerCount.ToString());
                row.SubItems.Add(output.PublishUrl);
                row.Tag = output.Id;
                if (output.Active)
                {
                    row.BackColor = Color.FromArgb(110, 20, 62, 86);
                }
                if (output.Id == selectedOutputId)
                {
                    row.Selected = true;
                }
                _liveStreamOutputList.Items.Add(row);
            }
            _liveStreamOutputList.EndUpdate();

            _interactiveList.BeginUpdate();
            _interactiveList.Items.Clear();
            foreach (var interaction in _engine.Snapshot.Interactions.Where(i => i.ChannelId == _selectedChannelId || i.ChannelId == "shared"))
            {
                var item = new ListViewItem(interaction.Kind.ToString());
                item.SubItems.Add(interaction.Prompt);
                item.SubItems.Add(interaction.ResponseCount.ToString());
                item.SubItems.Add(interaction.Moderated ? "Yes" : "No");
                item.SubItems.Add(interaction.Leaderboard);
                _interactiveList.Items.Add(item);
            }
            _interactiveList.EndUpdate();

            var metric = _engine.Snapshot.ViewerMetrics.FirstOrDefault(v => v.ChannelId == _selectedChannelId);
            var runtime = _engine.GetRuntimeStates().FirstOrDefault(s => s.ChannelId == _selectedChannelId);
            var activeInput = _engine.GetActiveIptvInput(channel.Id);
            var activeOutputs = _engine.GetLiveStreamOutputs(channel.Id).Where(o => o.Active).ToList();
            var transcoding = _engine.GetHardwareTranscodingProfile(channel.Id);
            var mediaServers = _engine.GetMediaServerConnections(channel.Id);

            _transcodeList.BeginUpdate();
            _transcodeList.Items.Clear();
            if (transcoding != null)
            {
                var row = new ListViewItem(transcoding.EngineName);
                row.SubItems.Add(transcoding.AccelerationApi);
                row.SubItems.Add(transcoding.DeviceName);
                row.SubItems.Add(transcoding.OutputProfiles);
                row.SubItems.Add(transcoding.CpuUsage + "%");
                row.SubItems.Add(transcoding.GpuUsage + "%");
                row.SubItems.Add(transcoding.LatencyMs + " ms");
                if (transcoding.Active)
                {
                    row.BackColor = Color.FromArgb(110, 20, 62, 86);
                }
                _transcodeList.Items.Add(row);
            }
            _transcodeList.EndUpdate();

            _iptvSummaryLabel.Text = "Active IPTV: " + (activeInput != null ? activeInput.Name + " | " + activeInput.Protocol + " | " + activeInput.HealthStatus : "None routed") +
                                     "\r\nSelect an IPTV input to route it into live assist mode with automatic reconnect monitoring. EPG + IPTV playback stays aligned for the selected channel.";
            _liveDistributionSummaryLabel.Text = "Distribution: " + activeOutputs.Count + " output(s) active | Streaming " + (channel.LiveStreamingEnabled ? "enabled" : "idle") +
                                                " | Hardware " + (transcoding != null ? transcoding.AccelerationApi + " on " + transcoding.DeviceName : "not configured") +
                                                "\r\nStart or stop RTMP, HLS, and WebRTC style outputs for the selected channel. Media server links online: " + mediaServers.Count(s => s.Reachable) + ".";

            if (metric != null)
            {
                _liveSummaryLabel.Text = channel.Name + " live studio desk\r\n" +
                                         "Input: " + (runtime != null ? runtime.ActiveInputLabel : "Scheduled playout") + " | Outputs: " + channel.PrimaryOutput + " | Backup: " + channel.BackupOutput +
                                         "\r\nLive viewers " + metric.CurrentViewers + " | Concurrent " + metric.ConcurrentConnections + " | Likes " + metric.Likes +
                                          " | Chat " + metric.ChatMessages + " | " + (runtime != null ? runtime.StreamingStatus : "Streaming idle") + " | Premium " + (channel.Premium ? "Enabled" : "Disabled") +
                                          (transcoding != null ? " | Transcode " + transcoding.AccelerationApi : string.Empty);
            }
        }

        private void RefreshVirtualPlayoutPage()
        {
            var channel = GetSelectedChannel();
            if (channel == null)
            {
                return;
            }

            DateTime localDay = _engine.Snapshot.SimulatedUtc.AddHours(channel.UtcOffsetHours).Date;
            string selectedFeedId = _virtualPlayoutRssList.SelectedItems.Count > 0 ? Convert.ToString(_virtualPlayoutRssList.SelectedItems[0].Tag) : string.Empty;
            string selectedAppId = _virtualPlayoutApplicationList.SelectedItems.Count > 0 ? Convert.ToString(_virtualPlayoutApplicationList.SelectedItems[0].Tag) : string.Empty;

            var items = _engine.GetScheduleForChannelDay(channel.Id, localDay, channel.UtcOffsetHours);
            _virtualPlayoutScheduleList.BeginUpdate();
            _virtualPlayoutScheduleList.Items.Clear();
            foreach (var item in items)
            {
                var row = new ListViewItem(item.StartUtc.AddHours(channel.UtcOffsetHours).ToString("HH:mm:ss"));
                row.SubItems.Add(item.Title);
                row.SubItems.Add(item.TriggerMode ?? "-");
                row.SubItems.Add(item.SourceType ?? "-");
                row.SubItems.Add(BuildFlags(item));
                row.SubItems.Add(item.SecondaryEventProfile ?? "-");
                row.SubItems.Add(string.IsNullOrEmpty(item.SubtitlePath) ? "No" : "SRT Ready");
                if (item.Kind == ScheduleKind.Live)
                {
                    row.BackColor = Color.FromArgb(110, 78, 62, 16);
                }
                else if (item.EmergencyOverride)
                {
                    row.BackColor = Color.FromArgb(110, 85, 22, 22);
                }
                _virtualPlayoutScheduleList.Items.Add(row);
            }
            _virtualPlayoutScheduleList.EndUpdate();

            _virtualPlayoutRssList.BeginUpdate();
            _virtualPlayoutRssList.Items.Clear();
            foreach (var feed in _engine.GetRssFeeds(channel.Id))
            {
                var row = new ListViewItem(feed.Name);
                row.SubItems.Add(feed.BlockName);
                row.SubItems.Add(feed.StoryCount.ToString());
                row.SubItems.Add(feed.LastUpdateUtc.ToLocalTime().ToString("HH:mm:ss"));
                row.SubItems.Add(feed.OutputMode);
                row.SubItems.Add(feed.LatestHeadline);
                row.Tag = feed.Id;
                if (feed.Active)
                {
                    row.BackColor = Color.FromArgb(80, 18, 58, 74);
                }
                if (feed.Id == selectedFeedId)
                {
                    row.Selected = true;
                }
                _virtualPlayoutRssList.Items.Add(row);
            }
            _virtualPlayoutRssList.EndUpdate();

            _virtualPlayoutSecondaryList.BeginUpdate();
            _virtualPlayoutSecondaryList.Items.Clear();
            foreach (var secondary in _engine.GetSecondaryEvents(channel.Id))
            {
                var row = new ListViewItem(secondary.Name);
                row.SubItems.Add(secondary.EventType);
                row.SubItems.Add(secondary.Layer);
                row.SubItems.Add(secondary.TriggerMode);
                row.SubItems.Add(secondary.Timing);
                row.SubItems.Add(secondary.Active ? "Yes" : "No");
                row.SubItems.Add(secondary.ContentSummary);
                if (secondary.Active)
                {
                    row.BackColor = Color.FromArgb(80, 24, 78, 50);
                }
                _virtualPlayoutSecondaryList.Items.Add(row);
            }
            _virtualPlayoutSecondaryList.EndUpdate();

            _virtualPlayoutApplicationList.BeginUpdate();
            _virtualPlayoutApplicationList.Items.Clear();
            foreach (var app in _engine.GetApplicationHooks(channel.Id))
            {
                var row = new ListViewItem(app.Name);
                row.SubItems.Add(app.Language);
                row.SubItems.Add(app.TriggerScope);
                row.SubItems.Add(app.LastRunUtc.ToLocalTime().ToString("HH:mm:ss"));
                row.SubItems.Add(app.EntryPoint);
                row.Tag = app.Id;
                if (app.Enabled)
                {
                    row.BackColor = Color.FromArgb(80, 20, 62, 86);
                }
                if (app.Id == selectedAppId)
                {
                    row.Selected = true;
                }
                _virtualPlayoutApplicationList.Items.Add(row);
            }
            _virtualPlayoutApplicationList.EndUpdate();

            _virtualPlayoutDeviceList.BeginUpdate();
            _virtualPlayoutDeviceList.Items.Clear();
            foreach (var device in _engine.GetExternalDevices(channel.Id))
            {
                var row = new ListViewItem(device.Name);
                row.SubItems.Add(device.InterfaceType);
                row.SubItems.Add(device.Role);
                row.SubItems.Add(device.Status);
                row.SubItems.Add(device.TriggerMode);
                row.SubItems.Add(device.Notes);
                if (string.Equals(device.Status, "On air", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(device.Status, "Recording", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(device.Status, "Locked", StringComparison.OrdinalIgnoreCase))
                {
                    row.BackColor = Color.FromArgb(80, 18, 58, 74);
                }
                _virtualPlayoutDeviceList.Items.Add(row);
            }
            _virtualPlayoutDeviceList.EndUpdate();

            var voteProfile = _engine.GetVoteAutomationProfile(channel.Id);
            int activeSecondary = _engine.GetSecondaryEvents(channel.Id).Count(s => s.Active);
            _virtualPlayoutSummaryLabel.Text = channel.Name + " virtual playout desk\r\n" +
                                               "24/7 automation " + items.Count + " item(s) | RSS " + _engine.GetRssFeeds(channel.Id).Count(r => r.Active) + " active | Secondary events " + activeSecondary +
                                               " | App hooks " + _engine.GetApplicationHooks(channel.Id).Count(a => a.Enabled) + " | Devices " + _engine.GetExternalDevices(channel.Id).Count +
                                               " | Vote rotation " + (voteProfile != null && voteProfile.Enabled ? voteProfile.CurrentLeaderTitle + " (" + voteProfile.CurrentLeaderVotes + ")" : "standby") +
                                               "\r\nDVB-S/IP routing, PAL/NTSC-safe graphics, PIP layouts, live titling, subtitle-ready clips, VB/VBScript mixed-mode hooks, and external switcher/logger simulation are managed here.";
        }

        private void RefreshRevenuePage()
        {
            _campaignList.BeginUpdate();
            _campaignList.Items.Clear();
            decimal totalRevenue = 0m;
            foreach (var campaign in _engine.Snapshot.Campaigns)
            {
                totalRevenue += campaign.RevenueToday;
                var item = new ListViewItem(campaign.Name);
                item.SubItems.Add(campaign.Sponsor);
                item.SubItems.Add(campaign.Placement);
                item.SubItems.Add(campaign.DailyBudget.ToString("0"));
                item.SubItems.Add(campaign.RevenueToday.ToString("0"));
                item.SubItems.Add(campaign.Impressions.ToString());
                item.SubItems.Add(campaign.CompletionRate + "%");
                item.SubItems.Add(campaign.Active ? "Yes" : "No");
                _campaignList.Items.Add(item);
            }
            _campaignList.EndUpdate();

            _revenueSummaryLabel.Text = "Revenue today " + totalRevenue.ToString("0.00") + " / " + _engine.Snapshot.Campaigns.Sum(c => c.DailyBudget).ToString("0.00") +
                                        "\r\nSupports pre-roll, mid-roll, overlay branding, simulated premium management, and ROI-style campaign tracking.";
        }

        private void RefreshAdminPage()
        {
            _channelAdminList.BeginUpdate();
            _channelAdminList.Items.Clear();
            foreach (var channel in _engine.Snapshot.Channels.OrderBy(c => c.Name))
            {
                var item = new ListViewItem(channel.Name);
                item.SubItems.Add(channel.Mode.ToString());
                item.SubItems.Add(channel.Visibility);
                item.SubItems.Add(channel.AspectMode);
                item.SubItems.Add("UTC" + (channel.UtcOffsetHours >= 0 ? "+" : string.Empty) + channel.UtcOffsetHours);
                item.SubItems.Add(channel.PrimaryOutput);
                item.Tag = channel.Id;
                _channelAdminList.Items.Add(item);
            }
            _channelAdminList.EndUpdate();

            _accountList.BeginUpdate();
            _accountList.Items.Clear();
            foreach (var account in _engine.Snapshot.Accounts.OrderByDescending(a => a.Enabled).ThenBy(a => a.DisplayName))
            {
                var row = new ListViewItem(account.UserName);
                row.SubItems.Add(account.Edition);
                row.SubItems.Add(account.WindowsLinked ? "Yes" : "No");
                row.SubItems.Add(account.Roles);
                row.SubItems.Add(account.LastLoginUtc == DateTime.MinValue ? "-" : account.LastLoginUtc.ToLocalTime().ToString("dd MMM HH:mm"));
                if (_currentAccount != null && string.Equals(account.Id, _currentAccount.Id, StringComparison.OrdinalIgnoreCase))
                {
                    row.BackColor = Color.FromArgb(95, 16, 72, 102);
                }
                else if (account.IsBuiltIn)
                {
                    row.BackColor = Color.FromArgb(80, 20, 62, 86);
                }

                _accountList.Items.Add(row);
            }
            _accountList.EndUpdate();

            if (_accountSummaryLabel != null)
            {
                int windowsLinked = _engine.Snapshot.Accounts.Count(a => a.WindowsLinked);
                int fullEdition = _engine.Snapshot.Accounts.Count(a => string.Equals(a.Edition, "MeTVe Pro Full", StringComparison.OrdinalIgnoreCase));
                _accountSummaryLabel.Text = "Accounts " + _engine.Snapshot.Accounts.Count + " | Windows linked " + windowsLinked + " | Full version " + fullEdition +
                                            "\r\nCurrent session: " + (_currentAccount != null ? _currentAccount.DisplayName + " / " + _currentAccount.Edition + " / " + _currentAccount.Roles : "No account");
            }

            _auditList.BeginUpdate();
            _auditList.Items.Clear();
            foreach (var audit in _engine.Snapshot.AuditTrail.Take(25))
            {
                var item = new ListViewItem(audit.TimeUtc.ToLocalTime().ToString("HH:mm:ss"));
                item.SubItems.Add(audit.UserName);
                item.SubItems.Add(audit.Action);
                item.SubItems.Add(audit.Detail);
                _auditList.Items.Add(item);
            }
            _auditList.EndUpdate();
        }

        private void UpdateStatusBar()
        {
            int critical = _engine.Snapshot.Alerts.Count(a => a.Severity == AlertSeverity.Critical);
            int warnings = _engine.Snapshot.Alerts.Count(a => a.Severity == AlertSeverity.Warning);
            int viewers = _engine.Snapshot.ViewerMetrics.Sum(v => v.CurrentViewers);
            var runtime = _engine.GetRuntimeStates().FirstOrDefault(s => s.ChannelId == _selectedChannelId);
            _statusLabel.Text = "Clock " + _engine.Snapshot.SimulatedUtc.ToLocalTime().ToString("HH:mm:ss") +
                                " | Viewers " + viewers +
                                " | Warnings " + warnings +
                                " | Critical " + critical +
                                " | Selected " + GetChannelName(_selectedChannelId) +
                                (_currentAccount != null ? " | Account " + _currentAccount.UserName + " [" + _currentAccount.Edition + "]" : string.Empty) +
                                (runtime != null && runtime.TrafficSyncHealthy ? " | ForAir OK" : " | ForAir Check") +
                                (runtime != null && !string.IsNullOrEmpty(runtime.PlaybackEngine) ? " | " + runtime.PlaybackEngine : string.Empty) +
                                (runtime != null ? " | Streams " + runtime.ActiveStreamCount : string.Empty);
        }

        private void PopulateChannelSelector()
        {
            var channels = _engine.Snapshot.Channels.OrderBy(c => c.Name).ToList();
            bool requiresReset = _channelSelector.Items.Count != channels.Count;

            if (!requiresReset)
            {
                for (int i = 0; i < channels.Count; i++)
                {
                    var existing = _channelSelector.Items[i] as SelectorItem;
                    if (existing == null || existing.Value != channels[i].Id || existing.Text != channels[i].Name)
                    {
                        requiresReset = true;
                        break;
                    }
                }
            }

            if (requiresReset)
            {
                _channelSelector.Items.Clear();
                foreach (var channel in channels)
                {
                    _channelSelector.Items.Add(new SelectorItem(channel.Id, channel.Name));
                }
            }

            for (int i = 0; i < _channelSelector.Items.Count; i++)
            {
                var item = _channelSelector.Items[i] as SelectorItem;
                if (item != null && item.Value == _selectedChannelId)
                {
                    if (_channelSelector.SelectedIndex != i)
                    {
                        _channelSelector.SelectedIndex = i;
                    }
                    return;
                }
            }

            if (_channelSelector.Items.Count > 0 && _channelSelector.SelectedIndex < 0)
            {
                _channelSelector.SelectedIndex = 0;
            }
        }

        private void HighlightSelectedChannel()
        {
            foreach (var entry in _channelCards)
            {
                entry.Value.Selected = entry.Key == _selectedChannelId;
            }
        }

        private void ChannelCardSelected(object sender, EventArgs e)
        {
            var card = sender as ChannelDeckControl;
            if (card == null)
            {
                return;
            }

            _selectedChannelId = card.ChannelId;
            PopulateChannelSelector();
            HighlightSelectedChannel();
            RefreshAll();
        }

        private void ChannelCardActionRequested(object sender, ChannelActionEventArgs e)
        {
            _selectedChannelId = e.ChannelId;
            PopulateChannelSelector();
            if (e.ActionName == "live")
            {
                InsertLiveAssist();
            }
            else if (e.ActionName == "emergency")
            {
                TriggerEmergency();
            }
            else if (e.ActionName == "backup")
            {
                ToggleBackup();
            }
        }

        private void PreviewSurfaceOverlayPositionChanged(object sender, OverlayPositionChangedEventArgs e)
        {
            if (EnsureSelectedChannel())
            {
                _engine.UpdateOutputPosition(_selectedChannelId, e.Target, e.Location);
            }
        }

        private void InsertLiveAssist()
        {
            if (EnsureSelectedChannel())
            {
                _engine.InsertLiveAssist(_selectedChannelId);
            }
        }

        private void TriggerEmergency()
        {
            if (EnsureSelectedChannel())
            {
                _engine.TriggerEmergencyOverride(_selectedChannelId);
            }
        }

        private void FillGaps()
        {
            if (EnsureSelectedChannel())
            {
                _engine.FillGaps(_selectedChannelId);
            }
        }

        private void CloneChannel()
        {
            if (EnsureSelectedChannel())
            {
                _engine.CloneChannel(_selectedChannelId);
            }
        }

        private void ToggleBackup()
        {
            if (EnsureSelectedChannel())
            {
                _engine.ToggleBackup(_selectedChannelId);
            }
        }

        private void TriggerOverlay(string templateId, string text)
        {
            if (EnsureSelectedChannel())
            {
                _engine.TriggerOverlay(_selectedChannelId, templateId, text);
            }
        }

        private void TriggerSelectedOverlay()
        {
            if (_graphicsTemplateList.SelectedItems.Count > 0)
            {
                var templateId = Convert.ToString(_graphicsTemplateList.SelectedItems[0].Tag);
                TriggerOverlay(templateId, _graphicsTemplateList.SelectedItems[0].Text);
            }
        }

        private void ClearOverlays()
        {
            if (EnsureSelectedChannel())
            {
                _engine.ClearOverlays(_selectedChannelId);
            }
        }

        private void PushSelectedSms()
        {
            if (_smsInboxList == null || _smsInboxList.SelectedItems.Count == 0)
            {
                return;
            }

            _engine.SendSmsMessageToAir(Convert.ToString(_smsInboxList.SelectedItems[0].Tag));
        }

        private void ActivateSelectedPoll()
        {
            if (_pollList == null || _pollList.SelectedItems.Count == 0)
            {
                return;
            }

            _engine.ActivatePollOverlay(Convert.ToString(_pollList.SelectedItems[0].Tag));
        }

        private void ActivateSelectedMeter()
        {
            if (_meterList == null || _meterList.SelectedItems.Count == 0)
            {
                return;
            }

            _engine.TriggerMeter(Convert.ToString(_meterList.SelectedItems[0].Tag));
        }

        private void TriggerMeterByKind(MeterKind kind)
        {
            var channel = GetSelectedChannel();
            if (channel == null)
            {
                return;
            }

            var meter = _engine.GetViewerMeters(channel.Id).FirstOrDefault(m => m.Kind == kind);
            if (meter != null)
            {
                _engine.TriggerMeter(meter.Id);
            }
        }

        private void RouteSelectedIptvInput()
        {
            var channel = GetSelectedChannel();
            if (channel == null || _iptvInputList == null || _iptvInputList.SelectedItems.Count == 0)
            {
                return;
            }

            _engine.RouteIptvInput(channel.Id, Convert.ToString(_iptvInputList.SelectedItems[0].Tag));
        }

        private void ReleaseActiveIptvInput()
        {
            if (EnsureSelectedChannel())
            {
                _engine.ReleaseIptvInput(_selectedChannelId);
            }
        }

        private void StartSelectedLiveStreamOutput()
        {
            if (_liveStreamOutputList == null || _liveStreamOutputList.SelectedItems.Count == 0)
            {
                return;
            }

            _engine.StartLiveStreamOutput(Convert.ToString(_liveStreamOutputList.SelectedItems[0].Tag));
        }

        private void StopSelectedLiveStreamOutput()
        {
            if (_liveStreamOutputList == null || _liveStreamOutputList.SelectedItems.Count == 0)
            {
                return;
            }

            _engine.StopLiveStreamOutput(Convert.ToString(_liveStreamOutputList.SelectedItems[0].Tag));
        }

        private void QueueSelectedSongs()
        {
            var channel = GetSelectedChannel();
            if (channel == null || _songList.SelectedItems.Count == 0)
            {
                return;
            }

            var songIds = new List<string>();
            foreach (ListViewItem item in _songList.SelectedItems)
            {
                songIds.Add(Convert.ToString(item.Tag));
            }

            var adIds = new List<string>();
            foreach (ListViewItem item in _spotAdList.SelectedItems)
            {
                adIds.Add(Convert.ToString(item.Tag));
            }

            _engine.QueueSongsWithSpotAds(channel.Id, songIds, adIds);
        }

        private void SaveSelectedSongEdits()
        {
            if (_songList.SelectedItems.Count == 0)
            {
                return;
            }

            _engine.UpdateSongMetadata(Convert.ToString(_songList.SelectedItems[0].Tag), _songTitleEditText.Text, _songPathEditText.Text, _songSnapshotEditText.Text);
        }

        private void GrabSelectedSongSnapshot(bool autoGrab)
        {
            var channel = GetSelectedChannel();
            if (channel == null || _songList.SelectedItems.Count == 0)
            {
                return;
            }

            _engine.GrabSnapshot(channel.Id, Convert.ToString(_songList.SelectedItems[0].Tag), autoGrab);
        }

        private void PopulateSongEditor()
        {
            if (_songList == null || _songTitleEditText == null)
            {
                return;
            }

            if (_songList.SelectedItems.Count == 0)
            {
                return;
            }

            var song = _engine.GetSongs(_selectedChannelId).FirstOrDefault(s => s.Id == Convert.ToString(_songList.SelectedItems[0].Tag));
            if (song == null)
            {
                return;
            }

            _songTitleEditText.Text = song.Title;
            _songPathEditText.Text = song.FilePath;
            _songSnapshotEditText.Text = song.SnapshotPath;
        }

        private void OpenKeyboardForSong()
        {
            if (_songTitleEditText == null)
            {
                return;
            }

            using (var keyboard = new OnScreenKeyboardForm(_songTitleEditText.Text))
            {
                if (keyboard.ShowDialog(this) == DialogResult.OK)
                {
                    _songTitleEditText.Text = keyboard.ResultText;
                }
            }
        }

        private void TriggerManualTitleFromTemplate()
        {
            var channel = GetSelectedChannel();
            if (channel == null || _titleTemplateList == null || _titleTemplateList.SelectedItems.Count == 0)
            {
                return;
            }

            string templateId = Convert.ToString(_titleTemplateList.SelectedItems[0].Tag);
            string headline = _manualTitleHeadlineText != null ? _manualTitleHeadlineText.Text : "MeTVe Manual Title";
            string subHeadline = _manualTitleSubHeadlineText != null ? _manualTitleSubHeadlineText.Text : "Manual subtitle";
            bool permanent = false;

            if (_titleTemplateList.SelectedItems[0].SubItems.Count > 3)
            {
                permanent = _titleTemplateList.SelectedItems[0].SubItems[3].Text == "Yes";
            }

            _engine.TriggerTitleEvent(channel.Id, templateId, headline, subHeadline, subHeadline, permanent, "Manual Titler");
            _engine.TriggerOverlay(channel.Id, "lower-third", headline.ToUpperInvariant());
        }

        private void PublishOnlineSchedule()
        {
            if (EnsureSelectedChannel())
            {
                _engine.PublishSchedule(_selectedChannelId);
            }
        }

        private void SyncForAir()
        {
            if (EnsureSelectedChannel())
            {
                _engine.SyncTraffic(_selectedChannelId);
            }
        }

        private void SyncVirtualPlayoutRss()
        {
            if (EnsureSelectedChannel())
            {
                _engine.SyncRssBlocks(_selectedChannelId);
            }
        }

        private void PromoteVirtualVoteWinner()
        {
            if (EnsureSelectedChannel())
            {
                _engine.PromoteVoteWinner(_selectedChannelId);
            }
        }

        private void ToggleVirtualPip()
        {
            if (EnsureSelectedChannel())
            {
                _engine.TogglePipOverlay(_selectedChannelId);
            }
        }

        private void RunSelectedVirtualApp()
        {
            if (_virtualPlayoutApplicationList == null || _virtualPlayoutApplicationList.SelectedItems.Count == 0)
            {
                return;
            }

            _engine.RunApplicationHook(Convert.ToString(_virtualPlayoutApplicationList.SelectedItems[0].Tag));
        }

        private void CuratePersonalTv()
        {
            if (EnsureSelectedChannel())
            {
                _engine.CuratePersonalTvExperience(_selectedChannelId);
            }
        }

        private void PublishPersonalEpg()
        {
            if (EnsureSelectedChannel())
            {
                _engine.PublishPersonalEpg(_selectedChannelId);
            }
        }

        private void SyncPersonalDevices()
        {
            if (EnsureSelectedChannel())
            {
                _engine.SyncPersonalDeviceStreams(_selectedChannelId);
            }
        }

        private void BuildCustomChannelFromLibrary()
        {
            if (!EnsureSelectedChannel())
            {
                return;
            }

            string newChannelId = _engine.CreateCustomChannelFromLibrary(_selectedChannelId);
            if (string.IsNullOrEmpty(newChannelId))
            {
                _statusLabel.Text = "No custom TV channel could be built from the selected media library.";
                return;
            }

            SelectChannel(newChannelId);
            _statusLabel.Text = "Custom TV channel created from the selected media library.";
        }

        private void SaveSnapshot()
        {
            _store.Save(_engine.Snapshot);
            _statusLabel.Text = "Snapshot saved to " + _store.SnapshotPath;
        }

        private void ReloadDemoData()
        {
            _engine.Stop();
            var snapshot = DemoDataFactory.CreateDemoSnapshot();
            _store.Save(snapshot);
            MessageBox.Show(this, "Demo data has been regenerated on disk. Restart the application to reload it.", "MeTVe Playout", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool EnsureSelectedChannel()
        {
            return !string.IsNullOrEmpty(_selectedChannelId) && GetSelectedChannel() != null;
        }

        private void SelectChannel(string channelId)
        {
            if (string.IsNullOrEmpty(channelId) || _engine.GetChannel(channelId) == null)
            {
                return;
            }

            _selectedChannelId = channelId;
            PopulateChannelSelector();
            HighlightSelectedChannel();
            RefreshAll();
        }

        private Channel GetSelectedChannel()
        {
            return _engine.GetChannel(_selectedChannelId);
        }

        private string GetChannelName(string channelId)
        {
            var channel = _engine.GetChannel(channelId);
            return channel != null ? channel.Name : channelId;
        }

        private string FormatDuration(int totalSeconds)
        {
            TimeSpan span = TimeSpan.FromSeconds(totalSeconds);
            return span.Hours.ToString("00") + ":" + span.Minutes.ToString("00") + ":" + span.Seconds.ToString("00");
        }

        private string BuildFlags(ScheduleItem item)
        {
            var flags = new List<string>();
            if (item.FixedStart) flags.Add("Fixed");
            if (item.EmergencyOverride) flags.Add("Emergency");
            if (item.LoopUntilFilled) flags.Add("Loop");
            if (item.CyclicPlayback) flags.Add("Cycle");
            if (item.VoteDriven) flags.Add("Vote");
            if (!item.Verified) flags.Add("QC");
            if (!string.IsNullOrEmpty(item.SubtitlePath)) flags.Add("SRT");
            return flags.Count == 0 ? "-" : string.Join(", ", flags.ToArray());
        }

        private void SyncChannelFromAdminList()
        {
            if (_channelAdminList.SelectedItems.Count == 0)
            {
                return;
            }

            SelectChannel(Convert.ToString(_channelAdminList.SelectedItems[0].Tag));
        }

        private void SelectCustomChannelFromPersonalTv()
        {
            if (_customChannelList.SelectedItems.Count == 0)
            {
                return;
            }

            SelectChannel(Convert.ToString(_customChannelList.SelectedItems[0].Tag));
        }

        private void SetDoubleBuffered(Control control)
        {
            typeof(Control).InvokeMember("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, null, control, new object[] { true });
        }

        private class SelectorItem
        {
            public SelectorItem(string value, string text)
            {
                Value = value;
                Text = text;
            }

            public string Value { get; private set; }
            public string Text { get; private set; }

            public override string ToString()
            {
                return Text;
            }
        }
    }
}
