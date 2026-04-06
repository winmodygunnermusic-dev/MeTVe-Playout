using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MeTVePlayout.Models;

namespace MeTVePlayout.Services
{
    public class PlayoutEngine
    {
        private readonly AppSnapshot _snapshot;
        private readonly Dictionary<string, ChannelRuntimeState> _runtimeByChannel;
        private readonly Dictionary<string, string> _lastItemIds;
        private readonly Dictionary<string, DateTime> _lastGapAlertByChannel;
        private readonly Dictionary<string, DateTime> _lastSmsAirByChannel;
        private readonly Dictionary<string, DateTime> _lastPollOverlayByChannel;
        private readonly Dictionary<string, DateTime> _lastTrafficSyncByChannel;
        private readonly Dictionary<string, DateTime> _lastSilenceAlertByChannel;
        private readonly Dictionary<string, BannerAdItem> _currentBannerByChannel;
        private readonly Dictionary<string, ScrollMessage> _currentScrollByChannel;
        private readonly Dictionary<string, List<SongItem>> _topSongsByChannel;
        private readonly Random _random;
        private readonly Timer _timer;

        public PlayoutEngine(AppSnapshot snapshot)
        {
            _snapshot = snapshot;
            _snapshot.EnsureInitialized();
            _runtimeByChannel = new Dictionary<string, ChannelRuntimeState>();
            _lastItemIds = new Dictionary<string, string>();
            _lastGapAlertByChannel = new Dictionary<string, DateTime>();
            _lastSmsAirByChannel = new Dictionary<string, DateTime>();
            _lastPollOverlayByChannel = new Dictionary<string, DateTime>();
            _lastTrafficSyncByChannel = new Dictionary<string, DateTime>();
            _lastSilenceAlertByChannel = new Dictionary<string, DateTime>();
            _currentBannerByChannel = new Dictionary<string, BannerAdItem>();
            _currentScrollByChannel = new Dictionary<string, ScrollMessage>();
            _topSongsByChannel = new Dictionary<string, List<SongItem>>();
            _random = new Random();
            _timer = new Timer();
            _timer.Interval = 1000;
            _timer.Tick += TimerTick;
        }

        public event EventHandler StateChanged;

        public AppSnapshot Snapshot
        {
            get { return _snapshot; }
        }

        public IList<ChannelRuntimeState> GetRuntimeStates()
        {
            return _snapshot.Channels
                .OrderBy(c => c.Name)
                .Select(c => _runtimeByChannel.ContainsKey(c.Id) ? _runtimeByChannel[c.Id] : BuildRuntimeState(c))
                .ToList();
        }

        public IList<ScheduleItem> GetScheduleForChannelDay(string channelId, DateTime dayLocal, int utcOffsetHours)
        {
            DateTime localDay = dayLocal.Date;
            return _snapshot.Schedule
                .Where(s => s.ChannelId == channelId && s.StartUtc.AddHours(utcOffsetHours).Date == localDay)
                .OrderBy(s => s.StartUtc)
                .ToList();
        }

        public IList<OverlayActivation> GetActiveOverlays(string channelId)
        {
            DateTime now = _snapshot.SimulatedUtc;
            return _snapshot.ActiveOverlays
                .Where(o => o.ChannelId == channelId && o.EndUtc > now)
                .OrderBy(o => o.EndUtc)
                .ToList();
        }

        public Channel GetChannel(string channelId)
        {
            return _snapshot.Channels.FirstOrDefault(c => c.Id == channelId);
        }

        public IList<SmsMessage> GetSmsInbox(string channelId)
        {
            return _snapshot.SmsInbox
                .Where(s => s.ChannelId == channelId && !s.Archived)
                .OrderByDescending(s => s.ReceivedUtc)
                .ToList();
        }

        public IList<SmsPollSession> GetPollSessions(string channelId)
        {
            return _snapshot.PollSessions
                .Where(p => p.ChannelId == channelId)
                .OrderByDescending(p => p.StartedUtc)
                .ToList();
        }

        public SmsPollSession GetActivePoll(string channelId)
        {
            return _snapshot.PollSessions.FirstOrDefault(p => p.ChannelId == channelId && p.Active && p.ShowChartOverlay);
        }

        public IList<ViewerMeter> GetViewerMeters(string channelId)
        {
            return _snapshot.ViewerMeters
                .Where(m => m.ChannelId == channelId)
                .OrderBy(m => m.Kind)
                .ToList();
        }

        public IList<SongItem> GetSongs(string channelId)
        {
            return _snapshot.Songs
                .Where(s => s.ChannelId == channelId && s.Enabled)
                .OrderByDescending(s => s.Votes)
                .ThenBy(s => s.Title)
                .ToList();
        }

        public IList<SpotAdItem> GetSpotAds(string channelId)
        {
            return _snapshot.SpotAds
                .Where(s => s.ChannelId == channelId && s.Enabled)
                .OrderBy(s => s.Name)
                .ToList();
        }

        public IList<BannerAdItem> GetBannerAds(string channelId)
        {
            return _snapshot.BannerAds
                .Where(b => b.ChannelId == channelId && b.Enabled)
                .OrderBy(b => b.Name)
                .ToList();
        }

        public IList<ScrollMessage> GetScrollMessages(string channelId)
        {
            return _snapshot.ScrollMessages
                .Where(s => s.ChannelId == channelId)
                .OrderByDescending(s => s.Active)
                .ThenBy(s => s.Kind)
                .ToList();
        }

        public IList<SnapshotGrab> GetSnapshotGrabs(string channelId)
        {
            return _snapshot.SnapshotGrabs
                .Where(s => s.ChannelId == channelId)
                .OrderByDescending(s => s.CapturedUtc)
                .ToList();
        }

        public GsmModemStatus GetGsmModem(string channelId)
        {
            return _snapshot.GsmModems.FirstOrDefault(g => g.ChannelId == channelId);
        }

        public OutputProfile GetOutputProfile(string channelId)
        {
            return _snapshot.OutputProfiles.FirstOrDefault(o => o.ChannelId == channelId);
        }

        public IList<IptvInputProfile> GetIptvInputs(string channelId)
        {
            var channel = GetChannel(channelId);
            string activeInputId = channel != null ? channel.ActiveIptvInputId : string.Empty;
            return _snapshot.IptvInputs
                .Where(i => i.ChannelId == channelId)
                .OrderByDescending(i => i.Id == activeInputId)
                .ThenBy(i => i.Name)
                .ToList();
        }

        public IptvInputProfile GetActiveIptvInput(string channelId)
        {
            var channel = GetChannel(channelId);
            if (channel == null || string.IsNullOrEmpty(channel.ActiveIptvInputId))
            {
                return null;
            }

            return _snapshot.IptvInputs.FirstOrDefault(i => i.Id == channel.ActiveIptvInputId);
        }

        public IList<LiveStreamOutputProfile> GetLiveStreamOutputs(string channelId)
        {
            return _snapshot.LiveStreamOutputs
                .Where(o => o.ChannelId == channelId)
                .OrderByDescending(o => o.Active)
                .ThenBy(o => o.Name)
                .ToList();
        }

        public HardwareTranscodingProfile GetHardwareTranscodingProfile(string channelId)
        {
            return _snapshot.HardwareTranscodingProfiles.FirstOrDefault(p => p.ChannelId == channelId);
        }

        public IList<MediaServerConnection> GetMediaServerConnections(string channelId)
        {
            return _snapshot.MediaServerConnections
                .Where(c => c.ChannelScope == "shared" || c.ChannelScope == channelId)
                .OrderByDescending(c => c.Reachable)
                .ThenBy(c => c.Platform)
                .ThenBy(c => c.Name)
                .ToList();
        }

        public IList<RssFeedProfile> GetRssFeeds(string channelId)
        {
            return _snapshot.RssFeeds
                .Where(r => r.ChannelId == channelId)
                .OrderByDescending(r => r.Active)
                .ThenBy(r => r.Name)
                .ToList();
        }

        public IList<SecondaryEventItem> GetSecondaryEvents(string channelId)
        {
            return _snapshot.SecondaryEvents
                .Where(s => s.ChannelId == channelId)
                .OrderByDescending(s => s.Active)
                .ThenBy(s => s.Name)
                .ToList();
        }

        public IList<ApplicationHook> GetApplicationHooks(string channelId)
        {
            return _snapshot.ApplicationHooks
                .Where(a => a.ChannelId == channelId)
                .OrderByDescending(a => a.Enabled)
                .ThenBy(a => a.Name)
                .ToList();
        }

        public IList<ExternalDeviceProfile> GetExternalDevices(string channelId)
        {
            return _snapshot.ExternalDevices
                .Where(d => d.ChannelId == channelId)
                .OrderBy(d => d.Name)
                .ToList();
        }

        public VoteAutomationProfile GetVoteAutomationProfile(string channelId)
        {
            return _snapshot.VoteAutomationProfiles.FirstOrDefault(v => v.ChannelId == channelId);
        }

        public PersonalTvProfile GetPersonalTvProfile(string channelId)
        {
            return _snapshot.PersonalTvProfiles.FirstOrDefault(p => p.ChannelId == channelId);
        }

        public IList<Channel> GetCustomChannelsFromLibrary(string sourceChannelId)
        {
            var source = GetChannel(sourceChannelId);
            if (source == null)
            {
                return new List<Channel>();
            }

            var sourceProfile = GetPersonalTvProfile(sourceChannelId);
            string libraryChannelId = source.Id;
            if (sourceProfile != null && !string.IsNullOrEmpty(sourceProfile.LibraryChannelId))
            {
                libraryChannelId = sourceProfile.LibraryChannelId;
            }

            return _snapshot.Channels
                .Where(c => c.Id != source.Id)
                .Where(c =>
                {
                    if (c.Id.IndexOf(libraryChannelId + "-custom-", StringComparison.OrdinalIgnoreCase) == 0)
                    {
                        return true;
                    }

                    var profile = GetPersonalTvProfile(c.Id);
                    if (profile == null)
                    {
                        return false;
                    }

                    string profileLibraryChannelId = string.IsNullOrEmpty(profile.LibraryChannelId) ? c.Id : profile.LibraryChannelId;
                    return string.Equals(profileLibraryChannelId, libraryChannelId, StringComparison.OrdinalIgnoreCase);
                })
                .OrderBy(c => c.Name)
                .ToList();
        }

        public IList<EpgEntry> GetEpgEntries(string channelId, DateTime dayLocal, int hourSpan)
        {
            var channel = GetChannel(channelId);
            if (channel == null)
            {
                return new List<EpgEntry>();
            }

            DateTime startLocal = dayLocal;
            DateTime endLocal = startLocal.AddHours(hourSpan);
            return _snapshot.Schedule
                .Where(s => s.ChannelId == channelId)
                .OrderBy(s => s.StartUtc)
                .Select(s =>
                {
                    var asset = _snapshot.Assets.FirstOrDefault(a => a.Id == s.AssetId);
                    var start = s.StartUtc.AddHours(channel.UtcOffsetHours);
                    var end = s.GetEndUtc().AddHours(channel.UtcOffsetHours);
                    return new EpgEntry
                    {
                        ChannelId = channelId,
                        StartLocal = start,
                        EndLocal = end,
                        Title = s.Title,
                        Category = asset != null ? asset.Category : s.Kind.ToString(),
                        Kind = s.Kind.ToString(),
                        Synopsis = BuildEpgSynopsis(s, asset)
                    };
                })
                .Where(e => e.EndLocal > startLocal && e.StartLocal < endLocal)
                .ToList();
        }

        public IList<DeviceStreamEndpoint> GetDeviceStreamEndpoints(string channelId)
        {
            var channel = GetChannel(channelId);
            if (channel == null)
            {
                return new List<DeviceStreamEndpoint>();
            }

            var published = GetPublishedSchedule(channelId);
            var playback = GetPlaybackSource(channelId);
            var outputs = GetLiveStreamOutputs(channelId);
            var endpoints = new List<DeviceStreamEndpoint>();

            endpoints.Add(new DeviceStreamEndpoint
            {
                ChannelId = channelId,
                DeviceName = "Windows Desktop",
                DeviceClass = "Legacy PC",
                Protocol = playback.PlaybackEngine ?? "Windows Media Player SDK",
                Endpoint = string.IsNullOrEmpty(playback.SourcePath) ? (published != null ? published.PublicPath : string.Empty) : playback.SourcePath,
                Status = playback.StatusText,
                SupportsEpg = true,
                Notes = "Built-in MeTVe desktop playback and EPG companion."
            });

            endpoints.Add(BuildDeviceEndpoint(channelId, "Web Browser", "Browser", outputs, "HLS", published));
            endpoints.Add(BuildDeviceEndpoint(channelId, "Smart TV", "Living Room", outputs, "HLS", published));
            endpoints.Add(BuildDeviceEndpoint(channelId, "Tablet", "Portable", outputs, "WebRTC", published));
            endpoints.Add(BuildDeviceEndpoint(channelId, "Mobile Phone", "Handheld", outputs, "RTMP", published));

            return endpoints;
        }

        public PlaybackSourceInfo GetPlaybackSource(string channelId)
        {
            var channel = GetChannel(channelId);
            if (channel == null)
            {
                return new PlaybackSourceInfo
                {
                    ChannelId = channelId,
                    PlaybackEngine = "Windows Media Player SDK",
                    StatusText = "No channel selected."
                };
            }

            DateTime now = _snapshot.SimulatedUtc;
            var current = _snapshot.Schedule
                .Where(i => i.ChannelId == channelId && i.StartUtc <= now && i.GetEndUtc() > now)
                .OrderByDescending(i => i.EmergencyOverride)
                .ThenByDescending(i => i.StartUtc)
                .FirstOrDefault();

            return ResolvePlaybackSource(channel, current);
        }

        public IList<SongItem> GetTopSongs(string channelId, int takeCount)
        {
            if (_topSongsByChannel.ContainsKey(channelId))
            {
                return _topSongsByChannel[channelId].Take(takeCount).ToList();
            }

            return GetSongs(channelId).Take(takeCount).ToList();
        }

        public IList<TitleTemplate> GetTitleTemplates()
        {
            return _snapshot.TitleTemplates.OrderBy(t => t.Name).ToList();
        }

        public IList<TitleEvent> GetTitleEvents(string channelId)
        {
            return _snapshot.TitleEvents
                .Where(t => t.ChannelId == channelId)
                .OrderByDescending(t => t.ActivatedUtc)
                .ToList();
        }

        public TitleEvent GetPrimaryTitle(string channelId)
        {
            DateTime now = _snapshot.SimulatedUtc;
            return _snapshot.TitleEvents
                .Where(t => t.ChannelId == channelId && t.Active && (t.Permanent || t.EndUtc > now))
                .OrderByDescending(t => t.Permanent)
                .ThenByDescending(t => t.ActivatedUtc)
                .FirstOrDefault();
        }

        public PublishedScheduleItem GetPublishedSchedule(string channelId)
        {
            return _snapshot.PublishedSchedules.FirstOrDefault(p => p.ChannelId == channelId);
        }

        public AutomationProfile GetAutomationProfile(string channelId)
        {
            return _snapshot.AutomationProfiles.FirstOrDefault(a => a.ChannelId == channelId);
        }

        public IList<ScheduleItem> GetProgramWindow(string channelId, int beforeCount, int afterCount)
        {
            DateTime now = _snapshot.SimulatedUtc;
            var items = _snapshot.Schedule.Where(s => s.ChannelId == channelId).OrderBy(s => s.StartUtc).ToList();
            int currentIndex = items.FindIndex(i => i.StartUtc <= now && i.GetEndUtc() > now);
            if (currentIndex < 0)
            {
                currentIndex = items.FindIndex(i => i.StartUtc > now);
            }

            if (currentIndex < 0)
            {
                currentIndex = items.Count - 1;
            }

            int start = Math.Max(0, currentIndex - beforeCount);
            int take = Math.Min(items.Count - start, beforeCount + afterCount + 1);
            if (take < 0)
            {
                take = 0;
            }

            return items.Skip(start).Take(take).ToList();
        }

        public void Start()
        {
            RebuildRuntime();
            _timer.Start();
        }

        public void Stop()
        {
            _timer.Stop();
        }

        public void InsertLiveAssist(string channelId)
        {
            var channel = GetChannel(channelId);
            if (channel == null)
            {
                return;
            }

            channel.Mode = ChannelMode.LiveAssist;
            DateTime now = _snapshot.SimulatedUtc;
            AddScheduleItem(new ScheduleItem
            {
                Id = Guid.NewGuid().ToString("N"),
                ChannelId = channelId,
                Title = "Manual Live Assist Window",
                AssetId = "asset-live",
                StartUtc = now,
                DurationSeconds = 900,
                Kind = ScheduleKind.Live,
                Transition = TransitionKind.Cut,
                FixedStart = true,
                EmergencyOverride = false,
                LoopUntilFilled = false,
                Notes = "Inserted by control room"
            });

            TriggerOverlay(channelId, "lower-third", "LIVE ASSIST");
            AddAlert(AlertSeverity.Info, channelId, "Control Room", "Manual live assist window inserted on the selected channel.");
            AddAudit("operator", "Inserted live assist", channel.Name + " switched to manual take-over.");
            RebuildRuntime();
        }

        public void TriggerEmergencyOverride(string channelId)
        {
            var channel = GetChannel(channelId);
            if (channel == null)
            {
                return;
            }

            channel.Mode = ChannelMode.Emergency;
            DateTime now = _snapshot.SimulatedUtc;
            AddScheduleItem(new ScheduleItem
            {
                Id = Guid.NewGuid().ToString("N"),
                ChannelId = channelId,
                Title = "Breaking News Emergency Override",
                AssetId = "asset-news",
                StartUtc = now,
                DurationSeconds = 300,
                Kind = ScheduleKind.Override,
                Transition = TransitionKind.Cut,
                FixedStart = true,
                EmergencyOverride = true,
                LoopUntilFilled = false,
                Notes = "Emergency interrupt"
            });

            TriggerOverlay(channelId, "ticker", "BREAKING NEWS");
            TriggerOverlay(channelId, "bug", "EMERGENCY");
            AddAlert(AlertSeverity.Critical, channelId, "Automation", "Emergency override has interrupted normal playout.");
            AddAudit("operator", "Emergency override", channel.Name + " interrupted with breaking news shell.");
            RebuildRuntime();
        }

        public void ToggleBackup(string channelId)
        {
            var channel = GetChannel(channelId);
            if (channel == null)
            {
                return;
            }

            if (channel.Mode == ChannelMode.Backup)
            {
                channel.Mode = ChannelMode.Automated;
                AddAlert(AlertSeverity.Info, channelId, "Failover", "Primary playout restored. Backup simulation disengaged.");
            }
            else
            {
                channel.Mode = ChannelMode.Backup;
                AddAlert(AlertSeverity.Warning, channelId, "Failover", "Backup playout simulation engaged for this channel.");
            }

            AddAudit("operator", "Toggled backup mode", channel.Name + " mode is now " + channel.Mode + ".");
            RebuildRuntime();
        }

        public void TriggerOverlay(string channelId, string templateId, string text)
        {
            var existing = _snapshot.ActiveOverlays.FirstOrDefault(o => o.ChannelId == channelId && o.TemplateId == templateId && o.EndUtc > _snapshot.SimulatedUtc);
            if (existing != null)
            {
                existing.Text = text;
                existing.StartUtc = _snapshot.SimulatedUtc;
                existing.EndUtc = _snapshot.SimulatedUtc.AddSeconds(templateId == "bug" ? 7200 : 90);
                AddAudit("graphics", "Updated overlay", existing.Text + " refreshed on " + channelId + ".");
            }
            else
            {
                _snapshot.ActiveOverlays.Add(new OverlayActivation
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ChannelId = channelId,
                    TemplateId = templateId,
                    Text = text,
                    StartUtc = _snapshot.SimulatedUtc,
                    EndUtc = _snapshot.SimulatedUtc.AddSeconds(templateId == "bug" ? 7200 : 90)
                });
                AddAudit("graphics", "Triggered overlay", text + " armed on " + channelId + ".");
            }

            RebuildRuntime();
        }

        public void ClearOverlays(string channelId)
        {
            _snapshot.ActiveOverlays.RemoveAll(o => o.ChannelId == channelId);
            AddAudit("graphics", "Cleared overlays", "Overlay layers cleared on " + channelId + ".");
            RebuildRuntime();
        }

        public void FillGaps(string channelId)
        {
            var channelItems = _snapshot.Schedule.Where(s => s.ChannelId == channelId).OrderBy(s => s.StartUtc).ToList();
            var filler = _snapshot.Assets.FirstOrDefault(a => a.Id == "asset-filler");
            if (filler == null || channelItems.Count == 0)
            {
                return;
            }

            var inserts = new List<ScheduleItem>();
            for (int i = 0; i < channelItems.Count - 1; i++)
            {
                DateTime gapStart = channelItems[i].GetEndUtc();
                DateTime gapEnd = channelItems[i + 1].StartUtc;
                int gapSeconds = (int)(gapEnd - gapStart).TotalSeconds;
                while (gapSeconds > 0)
                {
                    int playSeconds = gapSeconds > filler.DurationSeconds ? filler.DurationSeconds : gapSeconds;
                    inserts.Add(new ScheduleItem
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        ChannelId = channelId,
                        Title = "Automated Filler Loop",
                        AssetId = filler.Id,
                        StartUtc = gapStart,
                        DurationSeconds = playSeconds,
                        Kind = ScheduleKind.Filler,
                        Transition = TransitionKind.Fade,
                        FixedStart = false,
                        EmergencyOverride = false,
                        LoopUntilFilled = true,
                        Notes = "Auto-filled gap"
                    });
                    gapStart = gapStart.AddSeconds(playSeconds);
                    gapSeconds = (int)(gapEnd - gapStart).TotalSeconds;
                }
            }

            foreach (var item in inserts)
            {
                AddScheduleItem(item);
            }

            if (inserts.Count > 0)
            {
                AddAlert(AlertSeverity.Info, channelId, "Automation", inserts.Count + " filler segment(s) were inserted to close schedule gaps.");
                AddAudit("scheduler", "Filled gaps", channelId + " received " + inserts.Count + " filler blocks.");
            }

            RebuildRuntime();
        }

        public void CloneChannel(string sourceChannelId)
        {
            var source = GetChannel(sourceChannelId);
            if (source == null)
            {
                return;
            }

            int cloneIndex = _snapshot.Channels.Count(c => c.Name.IndexOf(source.Name, StringComparison.OrdinalIgnoreCase) >= 0) + 1;
            string newId = source.Id + "-clone-" + cloneIndex;
            var clone = new Channel
            {
                Id = newId,
                Name = source.Name + " Clone " + cloneIndex,
                Tagline = source.Tagline,
                Theme = source.Theme,
                Visibility = source.Visibility,
                Premium = source.Premium,
                Enabled = true,
                UtcOffsetHours = source.UtcOffsetHours,
                AspectMode = source.AspectMode,
                PrimaryOutput = source.PrimaryOutput,
                BackupOutput = source.BackupOutput,
                DelaySeconds = source.DelaySeconds,
                Mode = ChannelMode.Automated,
                Roles = source.Roles,
                ActiveIptvInputId = string.Empty,
                LiveStreamingEnabled = source.LiveStreamingEnabled
            };
            _snapshot.Channels.Add(clone);

            foreach (var item in _snapshot.Schedule.Where(s => s.ChannelId == sourceChannelId).OrderBy(s => s.StartUtc).ToList())
            {
                _snapshot.Schedule.Add(new ScheduleItem
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ChannelId = newId,
                    Title = item.Title,
                    AssetId = item.AssetId,
                    StartUtc = item.StartUtc,
                    DurationSeconds = item.DurationSeconds,
                    Kind = item.Kind,
                    Transition = item.Transition,
                    FixedStart = item.FixedStart,
                    EmergencyOverride = item.EmergencyOverride,
                    LoopUntilFilled = item.LoopUntilFilled,
                    TriggerMode = item.TriggerMode,
                    TriggerBinding = item.TriggerBinding,
                    SourceType = item.SourceType,
                    ClipColor = item.ClipColor,
                    CyclicPlayback = item.CyclicPlayback,
                    VoteDriven = item.VoteDriven,
                    Verified = item.Verified,
                    SubstituteAssetId = item.SubstituteAssetId,
                    AudioTrack = item.AudioTrack,
                    SubtitlePath = item.SubtitlePath,
                    EditProfile = item.EditProfile,
                    SecondaryEventProfile = item.SecondaryEventProfile,
                    Notes = "Cloned from " + source.Name
                });
            }

            var metric = _snapshot.ViewerMetrics.FirstOrDefault(v => v.ChannelId == sourceChannelId);
            if (metric != null)
            {
                _snapshot.ViewerMetrics.Add(new ViewerMetric
                {
                    ChannelId = newId,
                    CurrentViewers = metric.CurrentViewers / 2,
                    PeakViewers = metric.PeakViewers / 2,
                    ConcurrentConnections = metric.ConcurrentConnections / 2,
                    EngagementScore = metric.EngagementScore,
                    Likes = metric.Likes / 2,
                    ChatMessages = metric.ChatMessages / 2
                });
            }

            var automation = GetAutomationProfile(sourceChannelId);
            if (automation != null)
            {
                _snapshot.AutomationProfiles.Add(new AutomationProfile
                {
                    ChannelId = newId,
                    TrafficSystem = automation.TrafficSystem,
                    PlayoutSystem = automation.PlayoutSystem,
                    AutoSyncEnabled = automation.AutoSyncEnabled,
                    EmailWarnings = automation.EmailWarnings,
                    SilenceDetection = automation.SilenceDetection,
                    RedundancyEnabled = automation.RedundancyEnabled,
                    FileManagerEnabled = automation.FileManagerEnabled,
                    LoggerEnabled = automation.LoggerEnabled,
                    LastPlaylistSyncUtc = automation.LastPlaylistSyncUtc,
                    LastCommercialSyncUtc = automation.LastCommercialSyncUtc,
                    LastHealthCheckUtc = automation.LastHealthCheckUtc,
                    Notes = "Cloned from " + source.Name
                });
            }

            var published = GetPublishedSchedule(sourceChannelId);
            if (published != null)
            {
                _snapshot.PublishedSchedules.Add(new PublishedScheduleItem
                {
                    ChannelId = newId,
                    PublishedUtc = published.PublishedUtc,
                    PublicPath = published.PublicPath + "/clone-" + cloneIndex,
                    Status = "Published",
                    DayLabel = published.DayLabel,
                    NowLine = published.NowLine,
                    NextLine = published.NextLine,
                    Summary = "Cloned from " + source.Name
                });
            }

            foreach (var input in _snapshot.IptvInputs.Where(i => i.ChannelId == sourceChannelId).ToList())
            {
                _snapshot.IptvInputs.Add(new IptvInputProfile
                {
                    Id = input.Id + "-clone-" + cloneIndex,
                    ChannelId = newId,
                    Name = input.Name + " Clone " + cloneIndex,
                    Protocol = input.Protocol,
                    StreamUrl = input.StreamUrl,
                    Format = input.Format,
                    LatencyMode = input.LatencyMode,
                    AutoReconnect = input.AutoReconnect,
                    Online = input.Online,
                    HealthStatus = input.HealthStatus,
                    LastCheckedUtc = input.LastCheckedUtc,
                    Notes = "Cloned from " + source.Name
                });
            }

            foreach (var output in _snapshot.LiveStreamOutputs.Where(o => o.ChannelId == sourceChannelId).ToList())
            {
                _snapshot.LiveStreamOutputs.Add(new LiveStreamOutputProfile
                {
                    Id = output.Id + "-clone-" + cloneIndex,
                    ChannelId = newId,
                    Name = output.Name + " Clone " + cloneIndex,
                    Destination = output.Destination,
                    Protocol = output.Protocol,
                    PublishUrl = output.PublishUrl,
                    BitrateProfile = output.BitrateProfile,
                    Active = false,
                    AutoStart = output.AutoStart,
                    HealthStatus = "Standby",
                    ViewerCount = 0,
                    DroppedFrames = 0,
                    LastStartedUtc = output.LastStartedUtc,
                    Notes = "Cloned from " + source.Name
                });
            }

            var transcoding = GetHardwareTranscodingProfile(sourceChannelId);
            if (transcoding != null)
            {
                _snapshot.HardwareTranscodingProfiles.Add(new HardwareTranscodingProfile
                {
                    ChannelId = newId,
                    EngineName = transcoding.EngineName,
                    DeviceName = transcoding.DeviceName,
                    AccelerationApi = transcoding.AccelerationApi,
                    InputFormats = transcoding.InputFormats,
                    OutputProfiles = transcoding.OutputProfiles,
                    Active = false,
                    CpuUsage = 0,
                    GpuUsage = 0,
                    LatencyMs = transcoding.LatencyMs,
                    Notes = "Cloned from " + source.Name
                });
            }

            foreach (var connection in _snapshot.MediaServerConnections.Where(c => c.ChannelScope == sourceChannelId).ToList())
            {
                _snapshot.MediaServerConnections.Add(new MediaServerConnection
                {
                    Id = connection.Id + "-clone-" + cloneIndex,
                    ChannelScope = newId,
                    Name = connection.Name + " Clone " + cloneIndex,
                    Platform = connection.Platform,
                    BaseUrl = connection.BaseUrl,
                    LibraryName = connection.LibraryName,
                    AuthMode = connection.AuthMode,
                    Reachable = connection.Reachable,
                    SyncStatus = connection.SyncStatus,
                    SyncedItems = connection.SyncedItems,
                    LastSyncUtc = connection.LastSyncUtc,
                    Notes = "Cloned from " + source.Name
                });
            }

            foreach (var feed in _snapshot.RssFeeds.Where(r => r.ChannelId == sourceChannelId).ToList())
            {
                _snapshot.RssFeeds.Add(new RssFeedProfile
                {
                    Id = feed.Id + "-clone-" + cloneIndex,
                    ChannelId = newId,
                    Name = feed.Name + " Clone " + cloneIndex,
                    FeedUrl = feed.FeedUrl,
                    BlockName = feed.BlockName,
                    Active = feed.Active,
                    UpdateIntervalSeconds = feed.UpdateIntervalSeconds,
                    LastUpdateUtc = feed.LastUpdateUtc,
                    LatestHeadline = feed.LatestHeadline,
                    StoryCount = feed.StoryCount,
                    OutputMode = feed.OutputMode
                });
            }

            foreach (var secondary in _snapshot.SecondaryEvents.Where(s => s.ChannelId == sourceChannelId).ToList())
            {
                _snapshot.SecondaryEvents.Add(new SecondaryEventItem
                {
                    Id = secondary.Id + "-clone-" + cloneIndex,
                    ChannelId = newId,
                    ScheduleItemId = secondary.ScheduleItemId,
                    Name = secondary.Name,
                    EventType = secondary.EventType,
                    Layer = secondary.Layer,
                    TriggerMode = secondary.TriggerMode,
                    Timing = secondary.Timing,
                    ContentSummary = secondary.ContentSummary,
                    Active = secondary.Active
                });
            }

            foreach (var hook in _snapshot.ApplicationHooks.Where(a => a.ChannelId == sourceChannelId).ToList())
            {
                _snapshot.ApplicationHooks.Add(new ApplicationHook
                {
                    Id = hook.Id + "-clone-" + cloneIndex,
                    ChannelId = newId,
                    Name = hook.Name + " Clone " + cloneIndex,
                    Language = hook.Language,
                    EntryPoint = hook.EntryPoint,
                    TriggerScope = hook.TriggerScope,
                    Enabled = hook.Enabled,
                    LastRunUtc = hook.LastRunUtc,
                    Notes = "Cloned from " + source.Name
                });
            }

            foreach (var device in _snapshot.ExternalDevices.Where(d => d.ChannelId == sourceChannelId).ToList())
            {
                _snapshot.ExternalDevices.Add(new ExternalDeviceProfile
                {
                    Id = device.Id + "-clone-" + cloneIndex,
                    ChannelId = newId,
                    Name = device.Name + " Clone " + cloneIndex,
                    InterfaceType = device.InterfaceType,
                    Role = device.Role,
                    Status = device.Status,
                    TriggerMode = device.TriggerMode,
                    Notes = "Cloned from " + source.Name
                });
            }

            var voteProfile = GetVoteAutomationProfile(sourceChannelId);
            if (voteProfile != null)
            {
                _snapshot.VoteAutomationProfiles.Add(new VoteAutomationProfile
                {
                    ChannelId = newId,
                    Enabled = voteProfile.Enabled,
                    VoteSource = voteProfile.VoteSource,
                    MajorityPercent = voteProfile.MajorityPercent,
                    TelephoneVoteEnabled = voteProfile.TelephoneVoteEnabled,
                    CurrentLeaderTitle = voteProfile.CurrentLeaderTitle,
                    CurrentLeaderVotes = voteProfile.CurrentLeaderVotes,
                    LastPromotedUtc = voteProfile.LastPromotedUtc,
                    Notes = "Cloned from " + source.Name
                });
            }

            var personal = GetPersonalTvProfile(sourceChannelId);
            if (personal != null)
            {
                _snapshot.PersonalTvProfiles.Add(new PersonalTvProfile
                {
                    ChannelId = newId,
                    LibraryChannelId = string.IsNullOrEmpty(personal.LibraryChannelId) ? sourceChannelId : personal.LibraryChannelId,
                    ExperienceName = personal.ExperienceName + " Clone " + cloneIndex,
                    FavoriteCategories = personal.FavoriteCategories,
                    IncludeSharedAssets = personal.IncludeSharedAssets,
                    ShuffleLibrary = personal.ShuffleLibrary,
                    ClassicTvMode = personal.ClassicTvMode,
                    OpenSourceEdition = personal.OpenSourceEdition,
                    ScheduleWindowHours = personal.ScheduleWindowHours,
                    DeviceFocus = personal.DeviceFocus,
                    EpgPath = string.IsNullOrEmpty(personal.EpgPath) ? "https://metve.local/epg/" + newId + ".xml" : personal.EpgPath.Replace(sourceChannelId, newId),
                    LastCuratedUtc = personal.LastCuratedUtc,
                    Summary = "Cloned from " + source.Name
                });
            }

            AddAlert(AlertSeverity.Info, newId, "Channel Manager", clone.Name + " created from " + source.Name + ".");
            AddAudit("operator", "Cloned channel", clone.Name + " created from " + source.Name + ".");
            RebuildRuntime();
        }

        public string CreateCustomChannelFromLibrary(string sourceChannelId)
        {
            var source = GetChannel(sourceChannelId);
            if (source == null)
            {
                return string.Empty;
            }

            var sourceProfile = EnsurePersonalTvProfile(source);
            var libraryAssets = GetPersonalTvLibraryAssets(source, sourceProfile).ToList();
            if (libraryAssets.Count == 0)
            {
                AddAlert(AlertSeverity.Warning, sourceChannelId, "Personal TV", "No playable media assets are available to build a custom live TV channel.");
                return string.Empty;
            }

            int customIndex = _snapshot.Channels.Count(c => c.Id.IndexOf(source.Id + "-custom-", StringComparison.OrdinalIgnoreCase) == 0) + 1;
            string newId = source.Id + "-custom-" + customIndex;
            string libraryChannelId = string.IsNullOrEmpty(sourceProfile.LibraryChannelId) ? source.Id : sourceProfile.LibraryChannelId;
            var favoriteCategories = libraryAssets
                .Where(a => !string.IsNullOrEmpty(a.Category))
                .GroupBy(a => a.Category)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .Take(3)
                .Select(g => g.Key)
                .ToList();

            var channel = new Channel
            {
                Id = newId,
                Name = source.Name + " Custom TV " + customIndex,
                Tagline = "Open-source classic live TV from your personal media library.",
                Theme = source.Theme,
                Visibility = source.Visibility,
                Premium = false,
                Enabled = true,
                UtcOffsetHours = source.UtcOffsetHours,
                AspectMode = source.AspectMode,
                PrimaryOutput = source.PrimaryOutput,
                BackupOutput = source.BackupOutput,
                DelaySeconds = source.DelaySeconds,
                Mode = ChannelMode.Automated,
                Roles = source.Roles,
                ActiveIptvInputId = string.Empty,
                LiveStreamingEnabled = true
            };
            _snapshot.Channels.Add(channel);

            _snapshot.ViewerMetrics.Add(new ViewerMetric
            {
                ChannelId = newId,
                CurrentViewers = 84,
                PeakViewers = 126,
                ConcurrentConnections = 148,
                EngagementScore = 72.5,
                Likes = 14,
                ChatMessages = 6
            });

            var automation = GetAutomationProfile(sourceChannelId);
            _snapshot.AutomationProfiles.Add(new AutomationProfile
            {
                ChannelId = newId,
                TrafficSystem = automation != null ? automation.TrafficSystem : "MeTVe Traffic",
                PlayoutSystem = automation != null ? automation.PlayoutSystem : "MeTVe Open-Source Channel Builder",
                AutoSyncEnabled = automation == null || automation.AutoSyncEnabled,
                EmailWarnings = automation == null || automation.EmailWarnings,
                SilenceDetection = automation == null || automation.SilenceDetection,
                RedundancyEnabled = automation != null && automation.RedundancyEnabled,
                FileManagerEnabled = automation == null || automation.FileManagerEnabled,
                LoggerEnabled = automation == null || automation.LoggerEnabled,
                LastPlaylistSyncUtc = _snapshot.SimulatedUtc,
                LastCommercialSyncUtc = _snapshot.SimulatedUtc,
                LastHealthCheckUtc = _snapshot.SimulatedUtc,
                Notes = "Custom live TV channel generated from " + source.Name + " library."
            });

            var personal = new PersonalTvProfile
            {
                ChannelId = newId,
                LibraryChannelId = libraryChannelId,
                ExperienceName = channel.Name + " Personal TV",
                FavoriteCategories = favoriteCategories.Count > 0 ? string.Join(",", favoriteCategories.ToArray()) : sourceProfile.FavoriteCategories,
                IncludeSharedAssets = true,
                ShuffleLibrary = false,
                ClassicTvMode = true,
                OpenSourceEdition = true,
                ScheduleWindowHours = Math.Max(12, sourceProfile.ScheduleWindowHours > 0 ? sourceProfile.ScheduleWindowHours : 24),
                DeviceFocus = "Desktop + Web + Mobile + Smart TV",
                EpgPath = "https://metve.local/epg/" + newId + ".xml",
                LastCuratedUtc = _snapshot.SimulatedUtc,
                Summary = "Open-source custom TV channel built from the personal media library with classic scheduling, EPG, and ready-to-stream endpoints."
            };
            _snapshot.PersonalTvProfiles.Add(personal);

            _snapshot.LiveStreamOutputs.Add(new LiveStreamOutputProfile
            {
                Id = "stream-" + newId + "-hls",
                ChannelId = newId,
                Name = channel.Name + " HLS",
                Destination = "All-device player",
                Protocol = "HLS",
                PublishUrl = "https://live.metve.local/" + newId + "/index.m3u8",
                BitrateProfile = "1080p/720p/480p",
                Active = true,
                AutoStart = true,
                HealthStatus = "Healthy",
                ViewerCount = 44,
                DroppedFrames = 0,
                LastStartedUtc = _snapshot.SimulatedUtc,
                Notes = "Primary seamless stream for browser and smart-TV playback."
            });
            _snapshot.LiveStreamOutputs.Add(new LiveStreamOutputProfile
            {
                Id = "stream-" + newId + "-webrtc",
                ChannelId = newId,
                Name = channel.Name + " WebRTC",
                Destination = "Low-latency companion",
                Protocol = "WebRTC",
                PublishUrl = "https://live.metve.local/" + newId + "/webrtc",
                BitrateProfile = "720p low latency",
                Active = true,
                AutoStart = true,
                HealthStatus = "Healthy",
                ViewerCount = 22,
                DroppedFrames = 0,
                LastStartedUtc = _snapshot.SimulatedUtc,
                Notes = "Low-latency stream for tablets and mobile devices."
            });
            _snapshot.LiveStreamOutputs.Add(new LiveStreamOutputProfile
            {
                Id = "stream-" + newId + "-rtmp",
                ChannelId = newId,
                Name = channel.Name + " RTMP",
                Destination = "External relay",
                Protocol = "RTMP",
                PublishUrl = "rtmp://live.metve.local/app/" + newId,
                BitrateProfile = "720p adaptive",
                Active = false,
                AutoStart = false,
                HealthStatus = "Standby",
                ViewerCount = 0,
                DroppedFrames = 0,
                LastStartedUtc = _snapshot.SimulatedUtc,
                Notes = "Optional relay for IPTV or external simulcast distribution."
            });

            var sourceTranscoding = GetHardwareTranscodingProfile(sourceChannelId);
            _snapshot.HardwareTranscodingProfiles.Add(new HardwareTranscodingProfile
            {
                ChannelId = newId,
                EngineName = sourceTranscoding != null ? sourceTranscoding.EngineName : "MeTVe Stream Accelerator",
                DeviceName = sourceTranscoding != null ? sourceTranscoding.DeviceName : "Legacy GPU Encoder",
                AccelerationApi = sourceTranscoding != null ? sourceTranscoding.AccelerationApi : "DXVA + multi-thread pipeline",
                InputFormats = sourceTranscoding != null ? sourceTranscoding.InputFormats : "AVI, MPEG2, VOB, DivX, WMV, TS",
                OutputProfiles = sourceTranscoding != null ? sourceTranscoding.OutputProfiles : "1080p/720p/480p IPTV + HLS",
                Active = true,
                CpuUsage = sourceTranscoding != null ? Math.Max(18, sourceTranscoding.CpuUsage - 4) : 28,
                GpuUsage = sourceTranscoding != null ? Math.Max(24, sourceTranscoding.GpuUsage - 6) : 52,
                LatencyMs = sourceTranscoding != null ? sourceTranscoding.LatencyMs : 150,
                Notes = "Hardware-accelerated custom channel transcoding lane for all-device streaming."
            });

            foreach (var connection in _snapshot.MediaServerConnections.Where(c => c.ChannelScope == sourceChannelId).ToList())
            {
                _snapshot.MediaServerConnections.Add(new MediaServerConnection
                {
                    Id = connection.Id + "-custom-" + customIndex,
                    ChannelScope = newId,
                    Name = connection.Name + " Custom " + customIndex,
                    Platform = connection.Platform,
                    BaseUrl = connection.BaseUrl,
                    LibraryName = connection.LibraryName,
                    AuthMode = connection.AuthMode,
                    Reachable = connection.Reachable,
                    SyncStatus = connection.SyncStatus,
                    SyncedItems = connection.SyncedItems,
                    LastSyncUtc = _snapshot.SimulatedUtc,
                    Notes = "Library bridge copied from " + source.Name + " for the custom TV channel."
                });
            }

            foreach (var feed in _snapshot.RssFeeds.Where(r => r.ChannelId == sourceChannelId).ToList())
            {
                _snapshot.RssFeeds.Add(new RssFeedProfile
                {
                    Id = feed.Id + "-custom-" + customIndex,
                    ChannelId = newId,
                    Name = feed.Name + " Custom " + customIndex,
                    FeedUrl = feed.FeedUrl,
                    BlockName = feed.BlockName,
                    Active = feed.Active,
                    UpdateIntervalSeconds = feed.UpdateIntervalSeconds,
                    LastUpdateUtc = _snapshot.SimulatedUtc,
                    LatestHeadline = feed.LatestHeadline,
                    StoryCount = feed.StoryCount,
                    OutputMode = feed.OutputMode
                });
            }

            foreach (var hook in _snapshot.ApplicationHooks.Where(a => a.ChannelId == sourceChannelId).ToList())
            {
                _snapshot.ApplicationHooks.Add(new ApplicationHook
                {
                    Id = hook.Id + "-custom-" + customIndex,
                    ChannelId = newId,
                    Name = hook.Name + " Custom " + customIndex,
                    Language = hook.Language,
                    EntryPoint = hook.EntryPoint,
                    TriggerScope = hook.TriggerScope,
                    Enabled = hook.Enabled,
                    LastRunUtc = hook.LastRunUtc,
                    Notes = "Copied from " + source.Name + " for mixed-mode automation."
                });
            }

            foreach (var device in _snapshot.ExternalDevices.Where(d => d.ChannelId == sourceChannelId).ToList())
            {
                _snapshot.ExternalDevices.Add(new ExternalDeviceProfile
                {
                    Id = device.Id + "-custom-" + customIndex,
                    ChannelId = newId,
                    Name = device.Name + " Custom " + customIndex,
                    InterfaceType = device.InterfaceType,
                    Role = device.Role,
                    Status = device.Status,
                    TriggerMode = device.TriggerMode,
                    Notes = "Copied from " + source.Name + " for external switching and GPI control."
                });
            }

            var sourceVoteProfile = GetVoteAutomationProfile(sourceChannelId);
            _snapshot.VoteAutomationProfiles.Add(new VoteAutomationProfile
            {
                ChannelId = newId,
                Enabled = sourceVoteProfile == null || sourceVoteProfile.Enabled,
                VoteSource = sourceVoteProfile != null ? sourceVoteProfile.VoteSource : "SMS + Telephone",
                MajorityPercent = sourceVoteProfile != null ? sourceVoteProfile.MajorityPercent : 51,
                TelephoneVoteEnabled = sourceVoteProfile == null || sourceVoteProfile.TelephoneVoteEnabled,
                CurrentLeaderTitle = sourceVoteProfile != null ? sourceVoteProfile.CurrentLeaderTitle : string.Empty,
                CurrentLeaderVotes = sourceVoteProfile != null ? sourceVoteProfile.CurrentLeaderVotes : 0,
                LastPromotedUtc = _snapshot.SimulatedUtc.AddMinutes(-20),
                Notes = "Vote-driven clip rotation copied into the custom TV channel."
            });

            BuildClassicCustomChannelSchedule(channel, personal, libraryAssets);
            RebuildRuntime();
            UpdatePublishedSchedule(newId);
            personal.Summary = channel.Name + " created as an open-source live custom TV channel with " + personal.ScheduleWindowHours + " hours of classic scheduling, EPG, hardware-accelerated streaming, and media-server linked playback.";

            AddAlert(AlertSeverity.Info, newId, "Channel Builder", channel.Name + " was generated from the " + source.Name + " media library.");
            AddAudit("builder", "Created custom TV channel", channel.Name + " was created from " + source.Name + " with EPG, classic scheduling, hardware transcoding, and media-server linked stream endpoints.");
            RebuildRuntime();
            return newId;
        }

        public void SendSmsMessageToAir(string smsId)
        {
            var sms = _snapshot.SmsInbox.FirstOrDefault(s => s.Id == smsId);
            if (sms == null || !sms.Approved)
            {
                return;
            }

            sms.UsedOnAir = true;
            _lastSmsAirByChannel[sms.ChannelId] = _snapshot.SimulatedUtc;

            string headline = sms.Kind == SmsMessageKind.Chat ? "SMS Chat" : "SMS Greeting";
            string crawl = sms.SenderName + ": " + sms.MessageText;
            TriggerTitleEvent(sms.ChannelId, "tpl-sms", headline, sms.SenderName + " - " + sms.MessageText, crawl, false, "GSM Mobile");
            TriggerOverlay(sms.ChannelId, sms.Kind == SmsMessageKind.Chat ? "rtl-ticker" : "sms-banner", sms.SenderName + ": " + sms.MessageText);
            AddAudit("sms", "SMS to air", sms.SenderName + " message sent on air for " + sms.ChannelId + ".");
        }

        public void ActivatePollOverlay(string pollId)
        {
            var poll = _snapshot.PollSessions.FirstOrDefault(p => p.Id == pollId);
            if (poll == null)
            {
                return;
            }

            poll.Active = true;
            poll.ShowChartOverlay = true;
            poll.EndsUtc = _snapshot.SimulatedUtc.AddHours(1);
            TriggerTitleEvent(poll.ChannelId, "tpl-poll", poll.Title, poll.Prompt, BuildPollSummary(poll), false, "SMS Poll");
            TriggerOverlay(poll.ChannelId, "poll-chart", "SMS POLL: " + poll.Title);
            AddAudit("operator", "Activated poll overlay", poll.Title + " chart sent to air.");
            RebuildRuntime();
        }

        public void TriggerMeter(string meterId)
        {
            var meter = _snapshot.ViewerMeters.FirstOrDefault(m => m.Id == meterId);
            if (meter == null)
            {
                return;
            }

            meter.Active = true;
            meter.UpdatedUtc = _snapshot.SimulatedUtc;
            TriggerTitleEvent(meter.ChannelId, "tpl-sms", meter.Name, meter.LeftLabel + " " + meter.LeftScore + "% / " + meter.RightLabel + " " + meter.RightScore + "%", meter.Name + " live", false, "Meter Engine");
            TriggerOverlay(meter.ChannelId, meter.Kind == MeterKind.Love ? "love-meter" : "friends-meter", meter.Name.ToUpperInvariant());
            AddAudit("operator", "Triggered meter", meter.Name + " overlay sent to air.");
            RebuildRuntime();
        }

        public void TriggerTitleEvent(string channelId, string templateId, string headline, string subHeadline, string crawlText, bool permanent, string source)
        {
            DateTime now = _snapshot.SimulatedUtc;
            if (!permanent)
            {
                foreach (var title in _snapshot.TitleEvents.Where(t => t.ChannelId == channelId && t.TemplateId == templateId && !t.Permanent))
                {
                    title.Active = false;
                }
            }

            _snapshot.TitleEvents.Insert(0, new TitleEvent
            {
                Id = Guid.NewGuid().ToString("N"),
                ChannelId = channelId,
                TemplateId = templateId,
                Headline = headline,
                SubHeadline = subHeadline,
                CrawlText = crawlText,
                Source = source,
                Active = true,
                Permanent = permanent,
                ActivatedUtc = now,
                EndUtc = permanent ? now.AddDays(30) : now.AddSeconds(75)
            });
            TrimList(_snapshot.TitleEvents, 120);
            RebuildRuntime();
        }

        public void PublishSchedule(string channelId)
        {
            UpdatePublishedSchedule(channelId);
            AddAudit("traffic", "Published online schedule", channelId + " online schedule refreshed.");
            RebuildRuntime();
        }

        public void SyncTraffic(string channelId)
        {
            var profile = GetAutomationProfile(channelId);
            if (profile == null)
            {
                return;
            }

            profile.LastPlaylistSyncUtc = _snapshot.SimulatedUtc;
            profile.LastCommercialSyncUtc = _snapshot.SimulatedUtc;
            profile.LastHealthCheckUtc = _snapshot.SimulatedUtc;
            _lastTrafficSyncByChannel[channelId] = _snapshot.SimulatedUtc;
            AddAlert(AlertSeverity.Info, channelId, "ForAir-16", "Playlist, commercial and title automation sync completed.");
            PublishSchedule(channelId);
            AddAudit("traffic", "Synced traffic", channelId + " synchronized with ForAir-16 automation profile.");
            RebuildRuntime();
        }

        public void CuratePersonalTvExperience(string channelId)
        {
            var channel = GetChannel(channelId);
            if (channel == null)
            {
                return;
            }

            var profile = EnsurePersonalTvProfile(channel);
            var selected = GetPersonalTvLibraryAssets(channel, profile).Take(6).ToList();
            if (selected.Count == 0)
            {
                AddAlert(AlertSeverity.Warning, channelId, "Personal TV", "No playable library items matched the personal TV profile.");
                return;
            }

            DateTime cursor = _snapshot.Schedule
                .Where(s => s.ChannelId == channelId && s.GetEndUtc() > _snapshot.SimulatedUtc)
                .Select(s => s.GetEndUtc())
                .DefaultIfEmpty(_snapshot.SimulatedUtc.AddMinutes(5))
                .Max();

            foreach (var asset in selected)
            {
                _snapshot.Schedule.Add(new ScheduleItem
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ChannelId = channelId,
                    Title = asset.Title,
                    AssetId = asset.Id,
                    StartUtc = cursor,
                    DurationSeconds = Math.Max(30, asset.DurationSeconds),
                    Kind = MapAssetToScheduleKind(asset),
                    Transition = asset.Kind == MediaKind.Promo ? TransitionKind.Wipe : TransitionKind.Fade,
                    FixedStart = false,
                    EmergencyOverride = false,
                    LoopUntilFilled = false,
                    Notes = "Personal TV curator from media library"
                });
                cursor = cursor.AddSeconds(Math.Max(30, asset.DurationSeconds));
            }

            profile.LastCuratedUtc = _snapshot.SimulatedUtc;
            profile.Summary = selected.Count + " media item(s) added to the personalized channel lineup from the " + profile.LibraryChannelId + " library.";
            AddAlert(AlertSeverity.Info, channelId, "Personal TV", profile.Summary);
            AddAudit("curator", "Curated personal TV", channel.Name + " personalized lineup refreshed from the media library.");
            RebuildRuntime();
        }

        public void PublishPersonalEpg(string channelId)
        {
            var channel = GetChannel(channelId);
            if (channel == null)
            {
                return;
            }

            var profile = EnsurePersonalTvProfile(channel);
            UpdatePublishedSchedule(channelId);
            var published = GetPublishedSchedule(channelId);
            profile.EpgPath = (published != null ? published.PublicPath : "https://metve.local/schedule/" + channelId) + "/epg.xml";
            profile.Summary = "EPG published for " + channel.Name + " with " + GetEpgEntries(channelId, _snapshot.SimulatedUtc.AddHours(channel.UtcOffsetHours).Date, 24).Count + " visible entries and classic channel scheduling online.";
            AddAudit("traffic", "Published personal EPG", channel.Name + " EPG exported to " + profile.EpgPath + ".");
            RebuildRuntime();
        }

        public void SyncPersonalDeviceStreams(string channelId)
        {
            var channel = GetChannel(channelId);
            if (channel == null)
            {
                return;
            }

            channel.LiveStreamingEnabled = true;
            bool changed = false;
            foreach (var output in _snapshot.LiveStreamOutputs.Where(o => o.ChannelId == channelId))
            {
                if (output.AutoStart && !output.Active)
                {
                    output.Active = true;
                    output.HealthStatus = "Healthy";
                    output.LastStartedUtc = _snapshot.SimulatedUtc;
                    output.ViewerCount = Math.Max(24, output.ViewerCount);
                    changed = true;
                }
            }

            if (!changed && !_snapshot.LiveStreamOutputs.Any(o => o.ChannelId == channelId && o.Active))
            {
                var fallback = _snapshot.LiveStreamOutputs.FirstOrDefault(o => o.ChannelId == channelId);
                if (fallback != null)
                {
                    fallback.Active = true;
                    fallback.HealthStatus = "Healthy";
                    fallback.LastStartedUtc = _snapshot.SimulatedUtc;
                    fallback.ViewerCount = Math.Max(20, fallback.ViewerCount);
                }
            }

            PublishPersonalEpg(channelId);
            AddAlert(AlertSeverity.Info, channelId, "Personal TV", channel.Name + " device streams synchronized for web, desktop, mobile, and living-room playback.");
            AddAudit("operator", "Synced device streams", channel.Name + " device endpoints refreshed.");
            RebuildRuntime();
        }

        public void SyncRssBlocks(string channelId)
        {
            var feeds = GetRssFeeds(channelId).Where(f => f.Active).ToList();
            if (feeds.Count == 0)
            {
                return;
            }

            foreach (var feed in feeds)
            {
                UpdateRssFeed(feed, true);
            }

            var lead = feeds.OrderByDescending(f => f.LastUpdateUtc).FirstOrDefault();
            if (lead != null)
            {
                TriggerTitleEvent(channelId, "tpl-lower", lead.BlockName, lead.LatestHeadline, lead.LatestHeadline, false, "RSS Automation");
                AddAlert(AlertSeverity.Info, channelId, "RSS", lead.Name + " refreshed with " + lead.StoryCount + " stories.");
                AddAudit("automation", "Synced RSS block", lead.Name + " refreshed for " + channelId + ".");
            }

            RebuildRuntime();
        }

        public void PromoteVoteWinner(string channelId)
        {
            ApplyVoteDrivenRotation(channelId, true);
            RebuildRuntime();
        }

        public void TogglePipOverlay(string channelId)
        {
            var channel = GetChannel(channelId);
            if (channel == null)
            {
                return;
            }

            var existing = _snapshot.ActiveOverlays.FirstOrDefault(o => o.ChannelId == channelId && o.TemplateId == "pip" && o.EndUtc > _snapshot.SimulatedUtc);
            if (existing != null)
            {
                existing.EndUtc = _snapshot.SimulatedUtc;
                AddAudit("operator", "PIP off", channel.Name + " picture-in-picture overlay cleared.");
            }
            else
            {
                var source = GetActiveIptvInput(channelId);
                string pipText = source != null ? "PIP " + source.Name : "PIP clip + stream";
                TriggerOverlay(channelId, "pip", pipText);
                AddAudit("operator", "PIP on", channel.Name + " picture-in-picture overlay activated.");
            }

            RebuildRuntime();
        }

        public void RunApplicationHook(string hookId)
        {
            var hook = _snapshot.ApplicationHooks.FirstOrDefault(a => a.Id == hookId);
            if (hook == null || !hook.Enabled)
            {
                return;
            }

            hook.LastRunUtc = _snapshot.SimulatedUtc;
            TriggerTitleEvent(hook.ChannelId, "tpl-lower", hook.Name, hook.Language + " app hook executed", hook.Notes, false, "Application Hook");
            AddAlert(AlertSeverity.Info, hook.ChannelId, "Applications", hook.Name + " executed through the built-in mixed-mode script bridge.");
            AddAudit("automation", "Ran application hook", hook.Name + " executed on " + hook.ChannelId + ".");
            RebuildRuntime();
        }

        public void RouteIptvInput(string channelId, string inputId)
        {
            var channel = GetChannel(channelId);
            var input = _snapshot.IptvInputs.FirstOrDefault(i => i.Id == inputId && i.ChannelId == channelId);
            if (channel == null || input == null)
            {
                return;
            }

            channel.ActiveIptvInputId = input.Id;
            channel.Mode = ChannelMode.LiveAssist;
            input.Online = true;
            input.HealthStatus = "On air";
            input.LastCheckedUtc = _snapshot.SimulatedUtc;
            AddAlert(AlertSeverity.Info, channelId, "IPTV", input.Name + " routed to air as the active IPTV/live input.");
            AddAudit("operator", "Routed IPTV input", channel.Name + " switched to " + input.Name + " (" + input.Protocol + ").");
            RebuildRuntime();
        }

        public void ReleaseIptvInput(string channelId)
        {
            var channel = GetChannel(channelId);
            if (channel == null || string.IsNullOrEmpty(channel.ActiveIptvInputId))
            {
                return;
            }

            var input = GetActiveIptvInput(channelId);
            channel.ActiveIptvInputId = string.Empty;
            if (channel.Mode == ChannelMode.LiveAssist)
            {
                channel.Mode = ChannelMode.Automated;
            }

            AddAlert(AlertSeverity.Info, channelId, "IPTV", (input != null ? input.Name : "IPTV input") + " released and scheduled playout restored.");
            AddAudit("operator", "Released IPTV input", channel.Name + " returned to scheduled automation.");
            RebuildRuntime();
        }

        public void StartLiveStreamOutput(string outputId)
        {
            var output = _snapshot.LiveStreamOutputs.FirstOrDefault(o => o.Id == outputId);
            if (output == null)
            {
                return;
            }

            output.Active = true;
            output.HealthStatus = "Healthy";
            output.LastStartedUtc = _snapshot.SimulatedUtc;
            output.ViewerCount = Math.Max(output.ViewerCount, _random.Next(40, 180));
            output.DroppedFrames = 0;

            var channel = GetChannel(output.ChannelId);
            if (channel != null)
            {
                channel.LiveStreamingEnabled = true;
                AddAlert(AlertSeverity.Info, output.ChannelId, "Streaming", output.Name + " started to " + output.Destination + " via " + output.Protocol + ".");
                AddAudit("operator", "Started stream output", channel.Name + " activated " + output.Name + ".");
            }

            RebuildRuntime();
        }

        public void StopLiveStreamOutput(string outputId)
        {
            var output = _snapshot.LiveStreamOutputs.FirstOrDefault(o => o.Id == outputId);
            if (output == null)
            {
                return;
            }

            output.Active = false;
            output.HealthStatus = "Standby";
            output.ViewerCount = 0;
            output.DroppedFrames = 0;

            var channel = GetChannel(output.ChannelId);
            if (channel != null)
            {
                channel.LiveStreamingEnabled = _snapshot.LiveStreamOutputs.Any(o => o.ChannelId == output.ChannelId && o.Id != output.Id && o.Active);
                AddAlert(AlertSeverity.Info, output.ChannelId, "Streaming", output.Name + " stopped.");
                AddAudit("operator", "Stopped stream output", channel.Name + " stopped " + output.Name + ".");
            }

            RebuildRuntime();
        }

        public void UpdateOutputPosition(string channelId, string target, Point location)
        {
            var profile = GetOutputProfile(channelId);
            if (profile == null)
            {
                return;
            }

            string encoded = location.X + "," + location.Y;
            if (target == "clock")
            {
                profile.ClockPosition = encoded;
            }
            else if (target == "logo")
            {
                profile.LogoPosition = encoded;
            }
            else if (target == "graph")
            {
                profile.GraphPosition = encoded;
            }

            AddAudit("graphics", "Moved overlay object", target + " moved to " + encoded + ".");
            RebuildRuntime();
        }

        public void QueueSongsWithSpotAds(string channelId, IList<string> songIds, IList<string> spotAdIds)
        {
            if (songIds == null || songIds.Count == 0)
            {
                return;
            }

            var songs = _snapshot.Songs.Where(s => songIds.Contains(s.Id)).OrderBy(s => s.SongNumber).ToList();
            var ads = _snapshot.SpotAds.Where(a => spotAdIds != null && spotAdIds.Contains(a.Id)).OrderBy(a => a.Name).ToList();
            if (songs.Count == 0)
            {
                return;
            }

            DateTime cursor = _snapshot.Schedule.Where(s => s.ChannelId == channelId).OrderBy(s => s.StartUtc).Select(s => s.GetEndUtc()).DefaultIfEmpty(_snapshot.SimulatedUtc).Max();
            int adIndex = 0;
            foreach (var song in songs)
            {
                AddScheduleItem(new ScheduleItem
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ChannelId = channelId,
                    Title = "Song: " + song.Title,
                    AssetId = song.Id,
                    StartUtc = cursor,
                    DurationSeconds = song.DurationSeconds,
                    Kind = ScheduleKind.Program,
                    Transition = TransitionKind.Cut,
                    FixedStart = false,
                    EmergencyOverride = false,
                    LoopUntilFilled = false,
                    Notes = "Seamless music automation queue"
                });
                cursor = cursor.AddSeconds(song.DurationSeconds);
                song.LastPlayedUtc = _snapshot.SimulatedUtc;

                if (ads.Count > 0)
                {
                    var ad = ads[adIndex % ads.Count];
                    AddScheduleItem(new ScheduleItem
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        ChannelId = channelId,
                        Title = "SpotAd: " + ad.Name,
                        AssetId = ad.Id,
                        StartUtc = cursor,
                        DurationSeconds = ad.DurationSeconds,
                        Kind = ScheduleKind.Ad,
                        Transition = TransitionKind.Cut,
                        FixedStart = false,
                        EmergencyOverride = false,
                        LoopUntilFilled = false,
                        Notes = "Auto-inserted between songs"
                    });
                    cursor = cursor.AddSeconds(ad.DurationSeconds);
                    adIndex++;
                }
            }

            TriggerOverlay(channelId, "ticker", "MUSIC BLOCK QUEUED");
            AddAudit("music", "Queued songs", songs.Count + " song(s) queued with " + ads.Count + " spot ad profile(s).");
            RebuildRuntime();
        }

        public void UpdateSongMetadata(string songId, string title, string filePath, string snapshotPath)
        {
            var song = _snapshot.Songs.FirstOrDefault(s => s.Id == songId);
            if (song == null)
            {
                return;
            }

            if (!string.IsNullOrEmpty(title))
            {
                song.Title = title;
            }

            if (!string.IsNullOrEmpty(filePath))
            {
                song.FilePath = filePath;
            }

            if (!string.IsNullOrEmpty(snapshotPath))
            {
                song.SnapshotPath = snapshotPath;
            }

            AddAudit("music", "Edited song metadata", song.Title + " updated live while on air.");
            RebuildRuntime();
        }

        public void GrabSnapshot(string channelId, string songId, bool autoGrab)
        {
            if (CreateSnapshotGrab(channelId, songId, autoGrab))
            {
                AddAudit("ssg", "Captured snapshot", songId + " snapshot created.");
                RebuildRuntime();
            }
        }

        private bool CreateSnapshotGrab(string channelId, string songId, bool autoGrab)
        {
            var song = _snapshot.Songs.FirstOrDefault(s => s.Id == songId);
            if (song == null)
            {
                return false;
            }

            _snapshot.SnapshotGrabs.Insert(0, new SnapshotGrab
            {
                Id = Guid.NewGuid().ToString("N"),
                ChannelId = channelId,
                SongId = song.Id,
                AssetId = song.Id,
                Title = song.Title + (autoGrab ? " Auto Grab" : " Manual Grab"),
                ImagePath = string.IsNullOrEmpty(song.SnapshotPath) ? "Assets\\background.png" : song.SnapshotPath,
                AutoGrab = autoGrab,
                CapturedUtc = _snapshot.SimulatedUtc
            });
            TrimList(_snapshot.SnapshotGrabs, 100);
            return true;
        }

        public void ReorderDayScheduleByIds(string channelId, DateTime localDay, int utcOffsetHours, string sourceItemId, string targetItemId)
        {
            var items = GetScheduleForChannelDay(channelId, localDay, utcOffsetHours).ToList();
            if (items.Count == 0)
            {
                return;
            }

            var moved = items.FirstOrDefault(i => i.Id == sourceItemId);
            if (moved == null)
            {
                return;
            }

            items.Remove(moved);

            if (string.IsNullOrEmpty(targetItemId))
            {
                items.Add(moved);
            }
            else
            {
                int targetIndex = items.FindIndex(i => i.Id == targetItemId);
                if (targetIndex < 0)
                {
                    items.Add(moved);
                }
                else
                {
                    items.Insert(targetIndex, moved);
                }
            }

            DateTime cursor = items.Min(i => i.StartUtc);
            foreach (var item in items)
            {
                item.StartUtc = cursor;
                cursor = cursor.AddSeconds(item.DurationSeconds);
            }

            AddAudit("scheduler", "Reordered rundown", channelId + " playlist reordered for " + localDay.ToShortDateString() + ".");
            RebuildRuntime();
        }

        private void TimerTick(object sender, EventArgs e)
        {
            _snapshot.SimulatedUtc = DateTime.UtcNow;
            _snapshot.ActiveOverlays.RemoveAll(o => o.EndUtc <= _snapshot.SimulatedUtc);
            UpdateTitleEvents();
            UpdateSmsAutomation();
            UpdateSmsAutoReplies();
            ArchiveOldSms();
            UpdateInteractions();
            UpdatePollSessions();
            UpdateViewerMeters();
            UpdateSongVotes();
            UpdateBannerRotation();
            UpdateScrollMessages();
            UpdateModemStatus();
            UpdateStreamingPipeline();
            UpdateRssFeeds();
            UpdateVoteAutomation();
            UpdateSecondaryEvents();
            UpdateCampaigns();
            UpdateAutomationProfiles();
            UpdatePublishedSchedules();
            RebuildRuntime();
        }

        private void RebuildRuntime()
        {
            foreach (var channel in _snapshot.Channels.Where(c => c.Enabled))
            {
                _runtimeByChannel[channel.Id] = BuildRuntimeState(channel);
            }

            OnStateChanged();
        }

        private ChannelRuntimeState BuildRuntimeState(Channel channel)
        {
            DateTime now = _snapshot.SimulatedUtc;
            var items = _snapshot.Schedule.Where(s => s.ChannelId == channel.Id).OrderBy(s => s.StartUtc).ToList();
            var activeInput = GetActiveIptvInput(channel.Id);
            var current = items
                .Where(i => i.StartUtc <= now && i.GetEndUtc() > now)
                .OrderByDescending(i => i.EmergencyOverride)
                .ThenByDescending(i => i.StartUtc)
                .FirstOrDefault();
            var next = items.Where(i => i.StartUtc > now).OrderBy(i => i.StartUtc).FirstOrDefault();

            if (current == null && activeInput == null)
            {
                MaybeRaiseGapAlert(channel.Id);
            }

            string currentId = activeInput != null ? activeInput.Id : (current != null ? current.Id : "filler:" + channel.Id);
            if (!_lastItemIds.ContainsKey(channel.Id) || _lastItemIds[channel.Id] != currentId)
            {
                _lastItemIds[channel.Id] = currentId;
                if (activeInput != null)
                {
                    _snapshot.AsRunLog.Insert(0, new AsRunEntry
                    {
                        TimeUtc = now,
                        ChannelId = channel.Id,
                        Title = "IPTV Live: " + activeInput.Name,
                        Kind = ScheduleKind.Live,
                        Result = "IPTV routed",
                        DurationSeconds = 0
                    });
                    TrimList(_snapshot.AsRunLog, 120);
                }
                else if (current != null)
                {
                    _snapshot.AsRunLog.Insert(0, new AsRunEntry
                    {
                        TimeUtc = now,
                        ChannelId = channel.Id,
                        Title = current.Title,
                        Kind = current.Kind,
                        Result = current.Kind == ScheduleKind.Live ? "Live assist" : "Started",
                        DurationSeconds = current.DurationSeconds
                    });
                    TrimList(_snapshot.AsRunLog, 120);

                    if (current.AssetId != null && current.AssetId.StartsWith("song-", StringComparison.OrdinalIgnoreCase))
                    {
                        CreateSnapshotGrab(channel.Id, current.AssetId, true);
                    }
                }

                if (channel.Mode == ChannelMode.Emergency && (current == null || !current.EmergencyOverride))
                {
                    channel.Mode = ChannelMode.Automated;
                }
            }

            if (!string.IsNullOrEmpty(channel.ActiveIptvInputId))
            {
                channel.Mode = ChannelMode.LiveAssist;
            }
            else if (current != null && current.Kind == ScheduleKind.Live)
            {
                channel.Mode = ChannelMode.LiveAssist;
            }
            else if (channel.Mode == ChannelMode.LiveAssist)
            {
                channel.Mode = ChannelMode.Automated;
            }

            var metric = _snapshot.ViewerMetrics.FirstOrDefault(v => v.ChannelId == channel.Id);
            if (metric == null)
            {
                metric = new ViewerMetric { ChannelId = channel.Id, CurrentViewers = 100, PeakViewers = 100, ConcurrentConnections = 110, EngagementScore = 60.0, Likes = 0, ChatMessages = 0 };
                _snapshot.ViewerMetrics.Add(metric);
            }

            AdjustMetric(metric, current, channel);

            var automation = GetAutomationProfile(channel.Id);
            var published = GetPublishedSchedule(channel.Id);
            var playback = ResolvePlaybackSource(channel, current);
            int activeStreamCount = _snapshot.LiveStreamOutputs.Count(o => o.ChannelId == channel.Id && o.Active);

            var state = new ChannelRuntimeState();
            state.ChannelId = channel.Id;
            state.CurrentItemId = activeInput != null ? activeInput.Id : currentId;
            state.CurrentTitle = activeInput != null ? "IPTV LIVE: " + activeInput.Name : (current != null ? current.Title : "Automated Filler / Standby Loop");
            state.NextTitle = activeInput != null ? (next != null ? "Return: " + next.Title : "Awaiting return to automation") : (next != null ? next.Title : "No future event queued");
            state.PositionSeconds = current != null ? (int)(now - current.StartUtc).TotalSeconds : (int)(now.Second + now.Minute * 60) % 300;
            state.DurationSeconds = current != null ? current.DurationSeconds : 300;
            state.UsingFiller = activeInput == null && current == null;
            state.IsLive = activeInput != null || (current != null && current.Kind == ScheduleKind.Live);
            state.IsEmergency = current != null && current.EmergencyOverride;
            state.IsBackup = channel.Mode == ChannelMode.Backup;
            state.AspectMode = channel.AspectMode;
            state.OutputLabel = channel.PrimaryOutput + (activeInput != null ? " | IPTV " + activeInput.Protocol : string.Empty) + " | Delay " + channel.DelaySeconds + "s";
            state.Viewers = metric.CurrentViewers;
            state.PeakViewers = metric.PeakViewers;
            state.EngagementScore = metric.EngagementScore;
            state.ChannelClockUtc = now.AddHours(channel.UtcOffsetHours);
            state.PublishedPath = published != null ? published.PublicPath : string.Empty;
            state.TrafficSyncHealthy = automation != null && (now - automation.LastPlaylistSyncUtc).TotalMinutes <= 20;
            state.SilenceWatchEnabled = automation != null && automation.SilenceDetection;
            state.CurrentPlaybackSource = playback.SourcePath ?? string.Empty;
            state.PlaybackEngine = playback.PlaybackEngine ?? "Windows Media Player SDK";
            state.PlaybackStatus = playback.StatusText ?? string.Empty;
            state.ActiveInputLabel = activeInput != null ? activeInput.Name + " | " + activeInput.Protocol + " | " + activeInput.HealthStatus : "Scheduled playout";
            state.ActiveStreamCount = activeStreamCount;
            state.StreamingStatus = activeStreamCount > 0 ? activeStreamCount + " live output(s) active" : (channel.LiveStreamingEnabled ? "Streaming armed" : "Streaming idle");
            state.CurrentBannerText = _currentBannerByChannel.ContainsKey(channel.Id) ? _currentBannerByChannel[channel.Id].Sponsor + " | " + _currentBannerByChannel[channel.Id].TransitionName : string.Empty;
            state.CurrentScrollLine1 = _currentScrollByChannel.ContainsKey(channel.Id) ? _currentScrollByChannel[channel.Id].Line1 : string.Empty;
            state.CurrentScrollLine2 = _currentScrollByChannel.ContainsKey(channel.Id) ? _currentScrollByChannel[channel.Id].Line2 : string.Empty;
            state.NewSmsIndicatorText = _snapshot.SmsInbox.Any(s => s.ChannelId == channel.Id && s.Approved && !s.UsedOnAir && (now - s.ReceivedUtc).TotalSeconds < 18) ? "NEW SMS" : string.Empty;
            state.DigitalClockText = state.ChannelClockUtc.ToString("HH:mm:ss");
            return state;
        }

        private PlaybackSourceInfo ResolvePlaybackSource(Channel channel, ScheduleItem current)
        {
            var info = new PlaybackSourceInfo();
            info.ChannelId = channel != null ? channel.Id : string.Empty;
            info.PlaybackEngine = "Windows Media Player SDK";

            if (channel == null)
            {
                info.StatusText = "No channel selected.";
                return info;
            }

            var activeInput = GetActiveIptvInput(channel.Id);
            if (activeInput != null)
            {
                info.ItemId = activeInput.Id;
                info.Title = "IPTV Live - " + activeInput.Name;
                info.SourcePath = activeInput.StreamUrl ?? string.Empty;
                info.Format = activeInput.Format ?? string.Empty;
                info.IsStreamSource = true;
                info.SupportsWindowsMediaPlayer = activeInput.Online && IsWindowsMediaPlayerFormat(info.Format, info.SourcePath);
                info.StatusText = activeInput.Online
                    ? BuildPlaybackStatus(activeInput.Name, info.SourcePath, info.SupportsWindowsMediaPlayer, true)
                    : activeInput.Name + " IPTV input is offline. Auto-reconnect is attempting recovery.";
                if (!info.SupportsWindowsMediaPlayer)
                {
                    info.PlaybackEngine = "Preview Surface Fallback";
                }
                return info;
            }

            if (current == null)
            {
                info.Title = "Standby";
                info.StatusText = "No active schedule item. Windows Media Player SDK is waiting for a clip or stream.";
                return info;
            }

            info.ItemId = current.Id;
            info.Title = current.Title;

            var song = _snapshot.Songs.FirstOrDefault(s => s.Id == current.AssetId);
            if (song != null)
            {
                info.SourcePath = song.FilePath ?? string.Empty;
                info.Format = song.SourceFormat ?? string.Empty;
                info.IsStreamSource = LooksLikeStreamSource(info.SourcePath);
                info.SupportsWindowsMediaPlayer = IsWindowsMediaPlayerFormat(info.Format, info.SourcePath);
                info.StatusText = BuildPlaybackStatus(song.Title, info.SourcePath, info.SupportsWindowsMediaPlayer, info.IsStreamSource);
                if (!info.SupportsWindowsMediaPlayer)
                {
                    info.PlaybackEngine = "Preview Surface Fallback";
                }
                return info;
            }

            var spotAd = _snapshot.SpotAds.FirstOrDefault(s => s.Id == current.AssetId);
            if (spotAd != null)
            {
                info.SourcePath = spotAd.FilePath ?? string.Empty;
                info.Format = Path.GetExtension(info.SourcePath);
                info.IsStreamSource = LooksLikeStreamSource(info.SourcePath);
                info.SupportsWindowsMediaPlayer = IsWindowsMediaPlayerFormat(info.Format, info.SourcePath);
                info.StatusText = BuildPlaybackStatus(spotAd.Name, info.SourcePath, info.SupportsWindowsMediaPlayer, info.IsStreamSource);
                if (!info.SupportsWindowsMediaPlayer)
                {
                    info.PlaybackEngine = "Preview Surface Fallback";
                }
                return info;
            }

            var asset = _snapshot.Assets.FirstOrDefault(a => a.Id == current.AssetId);
            if (asset != null)
            {
                info.SourcePath = asset.PlaybackSource ?? string.Empty;
                info.Format = asset.Format ?? string.Empty;
                info.IsStreamSource = asset.IsExternal || LooksLikeStreamSource(info.SourcePath);
                info.SupportsWindowsMediaPlayer = asset.IsPlayable && IsWindowsMediaPlayerFormat(info.Format, info.SourcePath);
                info.StatusText = BuildPlaybackStatus(asset.Title, info.SourcePath, info.SupportsWindowsMediaPlayer, info.IsStreamSource);
                if (!info.SupportsWindowsMediaPlayer)
                {
                    info.PlaybackEngine = "Preview Surface Fallback";
                }
                return info;
            }

            info.PlaybackEngine = "Preview Surface Fallback";
            info.StatusText = "Current schedule item is not mapped to a Windows Media Player source.";
            return info;
        }

        private string BuildPlaybackStatus(string title, string sourcePath, bool supportsWindowsMediaPlayer, bool isStreamSource)
        {
            string safeTitle = string.IsNullOrEmpty(title) ? "Current item" : title;
            if (string.IsNullOrEmpty(sourcePath))
            {
                return safeTitle + " has no playback source configured.";
            }

            if (!supportsWindowsMediaPlayer)
            {
                return safeTitle + " is queued, but its format is outside the embedded Windows Media Player profile.";
            }

            if (!isStreamSource && !File.Exists(sourcePath))
            {
                return safeTitle + " is mapped to Windows Media Player SDK, but the local file was not found on this machine.";
            }

            return safeTitle + (isStreamSource ? " is ready as a WMP stream source." : " is ready for Windows Media Player SDK playback.");
        }

        private bool IsWindowsMediaPlayerFormat(string format, string sourcePath)
        {
            if (LooksLikeStreamSource(sourcePath))
            {
                return true;
            }

            string normalized = (format ?? string.Empty).Trim().TrimStart('.').ToLowerInvariant();
            if (string.IsNullOrEmpty(normalized) && !string.IsNullOrEmpty(sourcePath))
            {
                normalized = Path.GetExtension(sourcePath).Trim().TrimStart('.').ToLowerInvariant();
            }

            switch (normalized)
            {
                case "avi":
                case "mpg":
                case "mpeg":
                case "mpeg1":
                case "mpeg2":
                case "vob":
                case "divx":
                case "dat":
                case "m2v":
                case "m2p":
                case "wmv":
                case "asf":
                case "mp4":
                case "mov":
                case "wav":
                case "mp3":
                case "ts":
                    return true;
                default:
                    return false;
            }
        }

        private bool LooksLikeStreamSource(string sourcePath)
        {
            if (string.IsNullOrEmpty(sourcePath))
            {
                return false;
            }

            string lower = sourcePath.ToLowerInvariant();
            return lower.StartsWith("http://") ||
                   lower.StartsWith("https://") ||
                   lower.StartsWith("mms://") ||
                   lower.StartsWith("rtsp://");
        }

        private DeviceStreamEndpoint BuildDeviceEndpoint(string channelId, string deviceName, string deviceClass, IList<LiveStreamOutputProfile> outputs, string preferredProtocol, PublishedScheduleItem published)
        {
            var output = outputs.FirstOrDefault(o => string.Equals(o.Protocol, preferredProtocol, StringComparison.OrdinalIgnoreCase) && o.Active)
                         ?? outputs.FirstOrDefault(o => string.Equals(o.Protocol, preferredProtocol, StringComparison.OrdinalIgnoreCase))
                         ?? outputs.FirstOrDefault(o => o.Active)
                         ?? outputs.FirstOrDefault();

            return new DeviceStreamEndpoint
            {
                ChannelId = channelId,
                DeviceName = deviceName,
                DeviceClass = deviceClass,
                Protocol = output != null ? output.Protocol : preferredProtocol,
                Endpoint = output != null ? output.PublishUrl : (published != null ? published.PublicPath : string.Empty),
                Status = output != null ? (output.Active ? output.HealthStatus : "Standby") : "Ready",
                SupportsEpg = true,
                Notes = output != null ? output.BitrateProfile + " | " + output.Destination : "Falls back to the published channel page."
            };
        }

        private string BuildEpgSynopsis(ScheduleItem item, MediaAsset asset)
        {
            string category = asset != null ? asset.Category : item.Kind.ToString();
            string detail = string.IsNullOrEmpty(item.Notes) ? "Personalized channel scheduling active." : item.Notes;
            return category + " | " + detail;
        }

        private PersonalTvProfile EnsurePersonalTvProfile(Channel channel)
        {
            var profile = GetPersonalTvProfile(channel.Id);
            if (profile != null)
            {
                if (string.IsNullOrEmpty(profile.LibraryChannelId))
                {
                    profile.LibraryChannelId = channel.Id;
                }
                if (profile.ScheduleWindowHours <= 0)
                {
                    profile.ScheduleWindowHours = 24;
                }
                return profile;
            }

            profile = new PersonalTvProfile
            {
                ChannelId = channel.Id,
                LibraryChannelId = channel.Id,
                ExperienceName = channel.Name + " Personal TV",
                FavoriteCategories = "Show,Archive,Promo",
                IncludeSharedAssets = true,
                ShuffleLibrary = true,
                ClassicTvMode = true,
                OpenSourceEdition = true,
                ScheduleWindowHours = 24,
                DeviceFocus = "Desktop + Web + Mobile",
                EpgPath = "https://metve.local/epg/" + channel.Id + ".xml",
                LastCuratedUtc = _snapshot.SimulatedUtc,
                Summary = "Personal TV profile created from the channel library."
            };
            _snapshot.PersonalTvProfiles.Add(profile);
            return profile;
        }

        private IEnumerable<MediaAsset> GetPersonalTvLibraryAssets(Channel channel, PersonalTvProfile profile)
        {
            string libraryChannelId = !string.IsNullOrEmpty(profile.LibraryChannelId) ? profile.LibraryChannelId : channel.Id;
            var preferredCategories = ParseCategoryList(profile.FavoriteCategories);

            IEnumerable<MediaAsset> candidates = _snapshot.Assets.Where(a =>
                a.IsPlayable &&
                a.Kind != MediaKind.Commercial &&
                (a.ChannelScope == libraryChannelId || a.ChannelScope == channel.Id || (profile.IncludeSharedAssets && a.Shared)));

            if (preferredCategories.Count > 0)
            {
                var filtered = candidates.Where(a => preferredCategories.Any(c => string.Equals(c, a.Category, StringComparison.OrdinalIgnoreCase))).ToList();
                if (filtered.Count > 0)
                {
                    candidates = filtered;
                }
            }

            return profile.ShuffleLibrary
                ? candidates.OrderBy(a => _random.Next())
                : candidates.OrderBy(a => a.Category).ThenBy(a => a.Title);
        }

        private List<string> ParseCategoryList(string categories)
        {
            return (categories ?? string.Empty)
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(c => c.Trim())
                .Where(c => c.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private void BuildClassicCustomChannelSchedule(Channel channel, PersonalTvProfile profile, IList<MediaAsset> libraryAssets)
        {
            DateTime startLocal = _snapshot.SimulatedUtc.AddHours(channel.UtcOffsetHours).Date;
            DateTime cursor = startLocal.AddHours(-channel.UtcOffsetHours);
            DateTime endUtc = cursor.AddHours(Math.Max(12, profile.ScheduleWindowHours));
            var programs = libraryAssets.Where(a => a.Kind != MediaKind.Promo && a.Kind != MediaKind.Bumper).ToList();
            var promos = libraryAssets.Where(a => a.Kind == MediaKind.Promo || a.Kind == MediaKind.Bumper).ToList();

            if (programs.Count == 0)
            {
                programs = libraryAssets.ToList();
            }

            int programIndex = 0;
            int promoIndex = 0;
            while (cursor < endUtc && programs.Count > 0)
            {
                var asset = programs[programIndex % programs.Count];
                int duration = Math.Max(120, asset.DurationSeconds);
                if (cursor.AddSeconds(duration) > endUtc)
                {
                    duration = (int)Math.Max(30, (endUtc - cursor).TotalSeconds);
                }

                AddScheduleItem(new ScheduleItem
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ChannelId = channel.Id,
                    Title = asset.Title,
                    AssetId = asset.Id,
                    StartUtc = cursor,
                    DurationSeconds = duration,
                    Kind = MapAssetToScheduleKind(asset),
                    Transition = programIndex % 2 == 0 ? TransitionKind.Cut : TransitionKind.Fade,
                    FixedStart = profile.ClassicTvMode && cursor.AddHours(channel.UtcOffsetHours).Minute == 0,
                    EmergencyOverride = false,
                    LoopUntilFilled = false,
                    Notes = profile.OpenSourceEdition
                        ? "Open-channel classic TV schedule generated from the personal media library."
                        : "Custom TV schedule generated from the personal media library."
                });
                cursor = cursor.AddSeconds(duration);
                programIndex++;

                if (promos.Count > 0 && programIndex % 3 == 0 && cursor < endUtc)
                {
                    var promo = promos[promoIndex % promos.Count];
                    int promoDuration = Math.Min(Math.Max(15, promo.DurationSeconds), 90);
                    if (cursor.AddSeconds(promoDuration) > endUtc)
                    {
                        promoDuration = (int)Math.Max(15, (endUtc - cursor).TotalSeconds);
                    }

                    AddScheduleItem(new ScheduleItem
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        ChannelId = channel.Id,
                        Title = promo.Title,
                        AssetId = promo.Id,
                        StartUtc = cursor,
                        DurationSeconds = promoDuration,
                        Kind = ScheduleKind.Promo,
                        Transition = TransitionKind.Wipe,
                        FixedStart = false,
                        EmergencyOverride = false,
                        LoopUntilFilled = false,
                        Notes = "Classic channel promo bridge generated automatically."
                    });
                    cursor = cursor.AddSeconds(promoDuration);
                    promoIndex++;
                }
            }
        }

        private ScheduleKind MapAssetToScheduleKind(MediaAsset asset)
        {
            if (asset == null)
            {
                return ScheduleKind.Program;
            }

            if (asset.Kind == MediaKind.Promo || asset.Kind == MediaKind.Bumper)
            {
                return ScheduleKind.Promo;
            }

            if (asset.Kind == MediaKind.Commercial)
            {
                return ScheduleKind.Ad;
            }

            return ScheduleKind.Program;
        }

        private MediaAsset EnsureSongAsset(SongItem song)
        {
            string assetId = "asset-song-" + song.Id;
            var existing = _snapshot.Assets.FirstOrDefault(a => a.Id == assetId);
            if (existing != null)
            {
                existing.Title = song.Title;
                existing.DurationSeconds = Math.Max(60, song.DurationSeconds);
                existing.Format = song.SourceFormat;
                existing.PlaybackSource = song.FilePath;
                existing.Source = "Vote Rotation";
                return existing;
            }

            var asset = new MediaAsset
            {
                Id = assetId,
                Title = song.Title,
                Kind = song.IsMusicVideo ? MediaKind.Video : MediaKind.Audio,
                Format = song.SourceFormat,
                Resolution = song.IsMusicVideo ? "HD" : "Stereo",
                DurationSeconds = Math.Max(60, song.DurationSeconds),
                Category = "Music",
                ChannelScope = song.ChannelId,
                Shared = false,
                Version = 1,
                Status = "Ready",
                Source = "Vote Rotation",
                PlaybackSource = song.FilePath,
                IsExternal = false,
                IsPlayable = true
            };
            _snapshot.Assets.Add(asset);
            return asset;
        }

        private string BuildRssHeadline(RssFeedProfile feed)
        {
            string[] endings = new[]
            {
                "studio rundown updated",
                "breaking lower-third prepared",
                "live desk headlines refreshed",
                "community vote scale updated",
                "news crawl package published"
            };

            return feed.BlockName + ": " + endings[_random.Next(0, endings.Length)];
        }

        private void AdjustMetric(ViewerMetric metric, ScheduleItem current, Channel channel)
        {
            int delta = _random.Next(-6, 12);
            int activeStreams = _snapshot.LiveStreamOutputs.Count(o => o.ChannelId == channel.Id && o.Active);
            if (GetActiveIptvInput(channel.Id) != null)
            {
                delta += 6;
            }

            if (current != null && current.Kind == ScheduleKind.Live)
            {
                delta += 8;
                metric.ChatMessages += _random.Next(1, 5);
            }

            if (current != null && current.Kind == ScheduleKind.Ad)
            {
                delta -= 3;
            }

            if (channel.Mode == ChannelMode.Backup)
            {
                delta -= 5;
            }

            if (current != null && current.EmergencyOverride)
            {
                delta += 15;
            }

            metric.CurrentViewers = Math.Max(0, metric.CurrentViewers + delta);
            metric.ConcurrentConnections = Math.Max(metric.CurrentViewers, metric.CurrentViewers + (activeStreams * 35) + _random.Next(5, 35));
            metric.PeakViewers = Math.Max(metric.PeakViewers, metric.CurrentViewers);
            metric.Likes += _random.Next(0, current != null && current.Kind == ScheduleKind.Live ? 3 : 1);
            metric.EngagementScore = Clamp(metric.EngagementScore + (_random.NextDouble() - 0.45) * 1.8, 45.0, 96.0);
        }

        private void UpdateInteractions()
        {
            foreach (var interaction in _snapshot.Interactions)
            {
                interaction.ResponseCount += _random.Next(0, interaction.Kind == InteractionKind.Chat ? 2 : 5);
            }
        }

        private void UpdateCampaigns()
        {
            foreach (var campaign in _snapshot.Campaigns.Where(c => c.Active))
            {
                campaign.Impressions += _random.Next(10, 80);
                campaign.RevenueToday += Convert.ToDecimal(_random.NextDouble() * 1.75);
                if (campaign.RevenueToday > campaign.DailyBudget)
                {
                    campaign.RevenueToday = campaign.DailyBudget;
                }
            }
        }

        private void UpdateSmsAutoReplies()
        {
            foreach (var sms in _snapshot.SmsInbox.Where(s => s.Approved && !s.AutoReplied).ToList())
            {
                var modem = GetGsmModem(sms.ChannelId);
                if (modem == null || !modem.IsConnected || !modem.AutoReplyEnabled)
                {
                    continue;
                }

                sms.AutoReplied = true;
                _snapshot.SmsReplyLog.Insert(0, new SmsReplyLog
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ChannelId = sms.ChannelId,
                    MessageId = sms.Id,
                    RecipientMasked = MaskCallerId(sms.SenderNumber),
                    ReplyText = modem.AutoReplyText,
                    SentUtc = _snapshot.SimulatedUtc
                });
                TrimList(_snapshot.SmsReplyLog, 200);
            }
        }

        private void ArchiveOldSms()
        {
            DateTime threshold = _snapshot.SimulatedUtc.AddMinutes(-25);
            var oldMessages = _snapshot.SmsInbox.Where(s => s.UsedOnAir && s.ReceivedUtc <= threshold).ToList();
            foreach (var sms in oldMessages)
            {
                sms.Archived = true;
                _snapshot.SmsInbox.Remove(sms);
                AddAudit("sms", "Archived old SMS", sms.SenderName + " message moved out of active inbox.");
            }
        }

        private void UpdateSongVotes()
        {
            foreach (var channelGroup in _snapshot.Songs.GroupBy(s => s.ChannelId))
            {
                foreach (var song in channelGroup)
                {
                    song.Votes += _random.Next(0, 2);
                }

                _topSongsByChannel[channelGroup.Key] = channelGroup
                    .OrderByDescending(s => s.Votes)
                    .ThenBy(s => s.SongNumber)
                    .Take(3)
                    .ToList();
            }
        }

        private void UpdateBannerRotation()
        {
            foreach (var channel in _snapshot.Channels)
            {
                var banners = _snapshot.BannerAds.Where(b => b.ChannelId == channel.Id && b.Enabled).ToList();
                if (banners.Count == 0)
                {
                    continue;
                }

                BannerAdItem selected = banners[_random.Next(0, banners.Count)];
                selected.LastShownUtc = _snapshot.SimulatedUtc;
                selected.TransitionName = "Effect " + _random.Next(1, 129).ToString("000");
                _currentBannerByChannel[channel.Id] = selected;
            }
        }

        private void UpdateScrollMessages()
        {
            foreach (var channel in _snapshot.Channels)
            {
                var scroll = _snapshot.ScrollMessages.FirstOrDefault(s => s.ChannelId == channel.Id && s.Active);
                if (scroll == null)
                {
                    continue;
                }

                var topSongs = GetTopSongs(channel.Id, 3);
                if (scroll.Kind == ScrollContentKind.SongVotes && topSongs.Count > 0)
                {
                    scroll.Line1 = string.Join(" | ", topSongs.Select((s, index) => (index + 1) + ". " + s.Title + " " + s.Votes + " votes"));
                    scroll.Line2 = "Caller " + MaskCallerId("+201234567345") + " requested " + topSongs[0].Title + " | FilmName " + topSongs[0].FilmName + " | SongNumber " + topSongs[0].SongNumber;
                }

                _currentScrollByChannel[channel.Id] = scroll;
            }
        }

        private void UpdateModemStatus()
        {
            foreach (var modem in _snapshot.GsmModems)
            {
                modem.SignalLevel = (int)Clamp(modem.SignalLevel + _random.Next(-2, 3), 45, 99);
                modem.BatteryLevel = (int)Clamp(modem.BatteryLevel + _random.Next(-1, 2), 35, 100);
                modem.LastSmsUtc = _snapshot.SmsInbox.Where(s => s.ChannelId == modem.ChannelId).Select(s => s.ReceivedUtc).DefaultIfEmpty(modem.LastSmsUtc).Max();
            }
        }

        private void UpdateStreamingPipeline()
        {
            foreach (var input in _snapshot.IptvInputs)
            {
                input.LastCheckedUtc = _snapshot.SimulatedUtc;
                if (input.Online)
                {
                    input.HealthStatus = _random.Next(0, 24) == 3 ? "Jitter warning" : "Healthy";
                    if (_random.Next(0, 150) == 10)
                    {
                        input.Online = false;
                        input.HealthStatus = "Reconnect";
                    }
                }
                else if (input.AutoReconnect && _random.Next(0, 5) != 0)
                {
                    input.Online = true;
                    input.HealthStatus = "Recovered";
                }
            }

            foreach (var output in _snapshot.LiveStreamOutputs)
            {
                if (output.Active)
                {
                    output.ViewerCount = Math.Max(0, output.ViewerCount + _random.Next(-8, 21));
                    output.DroppedFrames = Math.Max(0, output.DroppedFrames + _random.Next(0, 2) - (_random.Next(0, 6) == 2 ? 1 : 0));
                    output.HealthStatus = output.DroppedFrames > 8 ? "Recovering" : "Healthy";
                }
                else if (output.AutoStart && _random.Next(0, 40) == 8)
                {
                    output.Active = true;
                    output.HealthStatus = "Healthy";
                    output.LastStartedUtc = _snapshot.SimulatedUtc;
                    output.ViewerCount = Math.Max(20, output.ViewerCount);
                }
            }
        }

        private void UpdateRssFeeds()
        {
            foreach (var feed in _snapshot.RssFeeds.Where(r => r.Active))
            {
                if ((_snapshot.SimulatedUtc - feed.LastUpdateUtc).TotalSeconds >= Math.Max(20, feed.UpdateIntervalSeconds))
                {
                    UpdateRssFeed(feed, false);
                }
            }
        }

        private void UpdateRssFeed(RssFeedProfile feed, bool forceTitle)
        {
            feed.LastUpdateUtc = _snapshot.SimulatedUtc;
            feed.StoryCount = Math.Max(1, feed.StoryCount + _random.Next(-1, 3));
            feed.LatestHeadline = BuildRssHeadline(feed);

            if (forceTitle || _random.Next(0, 5) == 2)
            {
                TriggerTitleEvent(feed.ChannelId, "tpl-lower", feed.BlockName, feed.LatestHeadline, feed.LatestHeadline, false, "RSS Feed");
            }
        }

        private void UpdateVoteAutomation()
        {
            foreach (var profile in _snapshot.VoteAutomationProfiles.Where(v => v.Enabled))
            {
                ApplyVoteDrivenRotation(profile.ChannelId, false);
            }
        }

        private void ApplyVoteDrivenRotation(string channelId, bool force)
        {
            var profile = GetVoteAutomationProfile(channelId);
            if (profile == null || !profile.Enabled)
            {
                return;
            }

            var channel = GetChannel(channelId);
            var songs = GetSongs(channelId);
            if (channel == null || songs.Count == 0)
            {
                return;
            }

            var leader = songs
                .OrderByDescending(s => s.Votes)
                .ThenBy(s => s.LastPlayedUtc)
                .FirstOrDefault();
            if (leader == null)
            {
                return;
            }

            int totalVotes = Math.Max(1, songs.Sum(s => s.Votes));
            int leaderPercent = (int)Math.Round((leader.Votes * 100.0) / totalVotes);
            profile.CurrentLeaderTitle = leader.Title;
            profile.CurrentLeaderVotes = leader.Votes;

            if (!force && leaderPercent < Math.Max(1, profile.MajorityPercent))
            {
                return;
            }

            if (!force && (_snapshot.SimulatedUtc - profile.LastPromotedUtc).TotalMinutes < 6)
            {
                return;
            }

            string voteWinnerTitle = "Vote Winner: " + leader.Title;
            bool alreadyQueued = _snapshot.Schedule.Any(s =>
                s.ChannelId == channelId &&
                s.Title == voteWinnerTitle &&
                s.StartUtc > _snapshot.SimulatedUtc.AddSeconds(-30) &&
                s.StartUtc < _snapshot.SimulatedUtc.AddMinutes(30));
            if (alreadyQueued)
            {
                return;
            }

            var current = _snapshot.Schedule
                .Where(s => s.ChannelId == channelId && s.StartUtc <= _snapshot.SimulatedUtc && s.GetEndUtc() > _snapshot.SimulatedUtc)
                .OrderByDescending(s => s.StartUtc)
                .FirstOrDefault();
            DateTime startUtc = current != null ? current.GetEndUtc() : _snapshot.SimulatedUtc.AddMinutes(1);
            var asset = EnsureSongAsset(leader);

            var winnerItem = new ScheduleItem
            {
                Id = Guid.NewGuid().ToString("N"),
                ChannelId = channelId,
                Title = voteWinnerTitle,
                AssetId = asset.Id,
                StartUtc = startUtc,
                DurationSeconds = Math.Max(60, leader.DurationSeconds),
                Kind = ScheduleKind.Program,
                Transition = TransitionKind.Cut,
                FixedStart = false,
                EmergencyOverride = false,
                LoopUntilFilled = false,
                TriggerMode = "Vote Rotation",
                TriggerBinding = profile.TelephoneVoteEnabled ? "SMS + Telephone" : "SMS Majority",
                SourceType = leader.IsMusicVideo ? "Clip" : "Audio Clip",
                ClipColor = "Gold",
                CyclicPlayback = false,
                VoteDriven = true,
                Verified = true,
                SubstituteAssetId = "asset-filler",
                AudioTrack = "Stereo",
                SubtitlePath = leader.HasSubtitles ? Path.ChangeExtension(leader.FilePath, ".srt") : string.Empty,
                EditProfile = "Straight splice | audio safe",
                SecondaryEventProfile = "Music title + vote crawl + now/next",
                Notes = "Automatic clip rotation promoted this winner after majority voting."
            };
            AddScheduleItem(winnerItem);

            if (!_snapshot.SecondaryEvents.Any(s => s.ChannelId == channelId && s.ScheduleItemId == winnerItem.Id))
            {
                _snapshot.SecondaryEvents.Add(new SecondaryEventItem
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ChannelId = channelId,
                    ScheduleItemId = winnerItem.Id,
                    Name = "Vote Winner Lower Third",
                    EventType = "Titles + Crawl",
                    Layer = "Lower / Bottom",
                    TriggerMode = "At clip start",
                    Timing = "Frame 0",
                    ContentSummary = leader.Title + " | " + leader.Artist + " | " + leader.Votes + " votes",
                    Active = false
                });
            }

            profile.LastPromotedUtc = _snapshot.SimulatedUtc;
            TriggerTitleEvent(channelId, "tpl-music", "Vote Winner", leader.Title + " is queued next", leader.Title + " won with " + leader.Votes + " votes", false, "Vote Rotation");
            AddAlert(AlertSeverity.Info, channelId, "Vote Rotation", leader.Title + " reached majority and was queued automatically.");
            AddAudit("automation", "Queued vote winner", leader.Title + " promoted for " + channel.Name + ".");
        }

        private void UpdateSecondaryEvents()
        {
            DateTime now = _snapshot.SimulatedUtc;
            foreach (var secondary in _snapshot.SecondaryEvents)
            {
                bool shouldBeActive = false;
                if (!string.IsNullOrEmpty(secondary.ScheduleItemId))
                {
                    var item = _snapshot.Schedule.FirstOrDefault(s => s.Id == secondary.ScheduleItemId);
                    shouldBeActive = item != null && item.StartUtc <= now && item.GetEndUtc() > now;
                }

                secondary.Active = shouldBeActive;
            }
        }

        private string MaskCallerId(string number)
        {
            if (string.IsNullOrEmpty(number) || number.Length < 6)
            {
                return number;
            }

            string digits = number.Replace("+", string.Empty);
            if (digits.Length < 6)
            {
                return number;
            }

            return digits.Substring(0, 5) + "xx" + digits.Substring(Math.Max(0, digits.Length - 3));
        }

        private void UpdateTitleEvents()
        {
            DateTime now = _snapshot.SimulatedUtc;
            foreach (var title in _snapshot.TitleEvents)
            {
                if (!title.Permanent && title.EndUtc <= now)
                {
                    title.Active = false;
                }
            }
        }

        private void UpdateSmsAutomation()
        {
            DateTime now = _snapshot.SimulatedUtc;
            foreach (var channel in _snapshot.Channels.Where(c => c.Enabled))
            {
                if (_lastSmsAirByChannel.ContainsKey(channel.Id) && (now - _lastSmsAirByChannel[channel.Id]).TotalSeconds < 25)
                {
                    continue;
                }

                var sms = _snapshot.SmsInbox
                    .Where(s => s.ChannelId == channel.Id && s.Approved && !s.UsedOnAir)
                    .OrderByDescending(s => s.Priority)
                    .ThenBy(s => s.ReceivedUtc)
                    .FirstOrDefault();

                if (sms != null)
                {
                    SendSmsMessageToAir(sms.Id);
                }
            }
        }

        private void UpdatePollSessions()
        {
            DateTime now = _snapshot.SimulatedUtc;
            foreach (var poll in _snapshot.PollSessions)
            {
                if (!poll.Active)
                {
                    continue;
                }

                if (poll.EndsUtc <= now)
                {
                    poll.Active = false;
                    poll.ShowChartOverlay = false;
                    continue;
                }

                foreach (var option in poll.Options)
                {
                    option.Votes += _random.Next(0, 2);
                }

                if (!_lastPollOverlayByChannel.ContainsKey(poll.ChannelId) || (now - _lastPollOverlayByChannel[poll.ChannelId]).TotalSeconds >= 45)
                {
                    _lastPollOverlayByChannel[poll.ChannelId] = now;
                    TriggerTitleEvent(poll.ChannelId, "tpl-poll", poll.Title, poll.Prompt, BuildPollSummary(poll), false, "Poll Automation");
                }
            }
        }

        private void UpdateViewerMeters()
        {
            foreach (var meter in _snapshot.ViewerMeters.Where(m => m.Active))
            {
                int leftShift = _random.Next(-2, 3);
                meter.LeftScore = Math.Max(0, Math.Min(100, meter.LeftScore + leftShift));
                meter.RightScore = 100 - meter.LeftScore;
                meter.UpdatedUtc = _snapshot.SimulatedUtc;
            }
        }

        private void UpdateAutomationProfiles()
        {
            DateTime now = _snapshot.SimulatedUtc;
            foreach (var profile in _snapshot.AutomationProfiles)
            {
                profile.LastHealthCheckUtc = now;
                if (!_lastTrafficSyncByChannel.ContainsKey(profile.ChannelId) || (now - _lastTrafficSyncByChannel[profile.ChannelId]).TotalSeconds >= 90)
                {
                    profile.LastPlaylistSyncUtc = now;
                    profile.LastCommercialSyncUtc = now.AddSeconds(-_random.Next(0, 12));
                    _lastTrafficSyncByChannel[profile.ChannelId] = now;
                }

                if (profile.SilenceDetection)
                {
                    MaybeRaiseSilenceAlert(profile.ChannelId);
                }
            }
        }

        private void UpdatePublishedSchedules()
        {
            foreach (var channel in _snapshot.Channels)
            {
                UpdatePublishedSchedule(channel.Id);
            }
        }

        private void UpdatePublishedSchedule(string channelId)
        {
            DateTime now = _snapshot.SimulatedUtc;
            var channel = GetChannel(channelId);
            if (channel == null)
            {
                return;
            }

            var runtime = _runtimeByChannel.ContainsKey(channelId) ? _runtimeByChannel[channelId] : null;
            var published = GetPublishedSchedule(channelId);
            if (published == null)
            {
                published = new PublishedScheduleItem();
                published.ChannelId = channelId;
                published.PublicPath = "https://metve.local/schedule/" + channelId;
                _snapshot.PublishedSchedules.Add(published);
            }

            published.PublishedUtc = now;
            published.Status = "Published";
            published.DayLabel = now.AddHours(channel.UtcOffsetHours).ToString("dddd");
            published.NowLine = runtime != null ? runtime.CurrentTitle : "Automation standby";
            published.NextLine = runtime != null ? runtime.NextTitle : "No future event queued";

            var items = GetScheduleForChannelDay(channelId, now.AddHours(channel.UtcOffsetHours), channel.UtcOffsetHours);
            int activeOutputs = _snapshot.LiveStreamOutputs.Count(o => o.ChannelId == channelId && o.Active);
            var activeInput = GetActiveIptvInput(channelId);
            var personalProfile = GetPersonalTvProfile(channelId);
            var transcoding = GetHardwareTranscodingProfile(channelId);
            int mediaServerCount = GetMediaServerConnections(channelId).Count(c => c.Reachable);
            int rssCount = GetRssFeeds(channelId).Count(r => r.Active);
            var voteProfile = GetVoteAutomationProfile(channelId);
            int subtitleCount = _snapshot.Schedule.Count(s => s.ChannelId == channelId && !string.IsNullOrEmpty(s.SubtitlePath));
            string classicLabel = personalProfile != null && personalProfile.ClassicTvMode ? "classic channel scheduling" : "channel scheduling";
            string transcodeLabel = transcoding != null ? transcoding.AccelerationApi + " transcoding ready" : "software transcoding standby";
            string voteLabel = voteProfile != null && voteProfile.Enabled ? voteProfile.CurrentLeaderTitle + " leading vote rotation" : "vote rotation standby";
            published.Summary = items.Count + " scheduled events, EPG ready, " + classicLabel + ", " + mediaServerCount + " media-server link(s), " + transcodeLabel + ", RSS " + rssCount + " block(s), " + subtitleCount + " subtitle-ready item(s), " + voteLabel + ", ForAir-16 sync, SMS titles, IPTV " + (activeInput != null ? activeInput.Name : "standby") + ", and " + activeOutputs + " live stream output(s) active.";
        }

        private void MaybeRaiseSilenceAlert(string channelId)
        {
            DateTime now = _snapshot.SimulatedUtc;
            if (_lastSilenceAlertByChannel.ContainsKey(channelId) && (now - _lastSilenceAlertByChannel[channelId]).TotalMinutes < 12)
            {
                return;
            }

            if (_random.Next(0, 240) == 7)
            {
                _lastSilenceAlertByChannel[channelId] = now;
                AddAlert(AlertSeverity.Warning, channelId, "Silence Detector", "Silence threshold exceeded. Email notification dispatched to engineering.");
            }
        }

        private string BuildPollSummary(SmsPollSession poll)
        {
            return string.Join(" | ", poll.Options.Select(o => o.Caption + " " + o.Votes));
        }

        private void MaybeRaiseGapAlert(string channelId)
        {
            DateTime now = _snapshot.SimulatedUtc;
            if (_lastGapAlertByChannel.ContainsKey(channelId) && (now - _lastGapAlertByChannel[channelId]).TotalMinutes < 15)
            {
                return;
            }

            _lastGapAlertByChannel[channelId] = now;
            AddAlert(AlertSeverity.Warning, channelId, "Automation", "Gap detected. Standby filler loop is maintaining output continuity.");
        }

        private void AddScheduleItem(ScheduleItem item)
        {
            if (item == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(item.TriggerMode))
            {
                item.TriggerMode = item.FixedStart ? "Fixed Time" : "Follow Previous";
            }

            if (string.IsNullOrEmpty(item.TriggerBinding))
            {
                item.TriggerBinding = item.FixedStart ? item.StartUtc.ToLocalTime().ToString("HH:mm:ss") : "Auto / previous end";
            }

            if (string.IsNullOrEmpty(item.SourceType))
            {
                item.SourceType = "Clip";
            }

            if (string.IsNullOrEmpty(item.ClipColor))
            {
                item.ClipColor = item.Kind == ScheduleKind.Live ? "Crimson" : (item.Kind == ScheduleKind.Ad ? "Amber" : "Aqua");
            }

            if (string.IsNullOrEmpty(item.AudioTrack))
            {
                item.AudioTrack = "Stereo";
            }

            if (string.IsNullOrEmpty(item.EditProfile))
            {
                item.EditProfile = "Straight splice | color safe";
            }

            if (string.IsNullOrEmpty(item.SecondaryEventProfile))
            {
                item.SecondaryEventProfile = "Logo + clock + safe-area";
            }

            _snapshot.Schedule.Add(item);
            _snapshot.Schedule = _snapshot.Schedule.OrderBy(s => s.ChannelId).ThenBy(s => s.StartUtc).ToList();
        }

        private void AddAlert(AlertSeverity severity, string channelId, string source, string message)
        {
            _snapshot.Alerts.Insert(0, new SystemAlert
            {
                TimeUtc = _snapshot.SimulatedUtc,
                Severity = severity,
                ChannelId = channelId,
                Source = source,
                Message = message
            });
            TrimList(_snapshot.Alerts, 100);
        }

        private void AddAudit(string user, string action, string detail)
        {
            _snapshot.AuditTrail.Insert(0, new AuditEntry
            {
                TimeUtc = _snapshot.SimulatedUtc,
                UserName = user,
                Action = action,
                Detail = detail
            });
            TrimList(_snapshot.AuditTrail, 200);
        }

        private void TrimList<T>(List<T> list, int maxCount)
        {
            while (list.Count > maxCount)
            {
                list.RemoveAt(list.Count - 1);
            }
        }

        private double Clamp(double value, double min, double max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

        private void OnStateChanged()
        {
            if (StateChanged != null)
            {
                StateChanged(this, EventArgs.Empty);
            }
        }
    }
}
