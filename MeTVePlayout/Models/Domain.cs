using System;
using System.Collections.Generic;

namespace MeTVePlayout.Models
{
    public enum MediaKind
    {
        Video,
        Audio,
        Image,
        Flash,
        Promo,
        Commercial,
        Bumper,
        Archive,
        External,
        Game
    }

    public enum ScheduleKind
    {
        Program,
        Live,
        Ad,
        Filler,
        Promo,
        Override
    }

    public enum TransitionKind
    {
        Cut,
        Fade,
        Wipe
    }

    public enum ChannelMode
    {
        Automated,
        LiveAssist,
        Emergency,
        Backup
    }

    public enum AlertSeverity
    {
        Info,
        Warning,
        Critical
    }

    public enum InteractionKind
    {
        Sms,
        Poll,
        Quiz,
        Chat
    }

    public enum SmsMessageKind
    {
        Greeting,
        Chat,
        PollVote,
        Dedication
    }

    public enum MeterKind
    {
        Love,
        Friends
    }

    public enum ScrollContentKind
    {
        SongVotes,
        FilmInfo,
        BannerText,
        SmsTicker
    }

    [Serializable]
    public class OperatorAccount
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Edition { get; set; }
        public string Roles { get; set; }
        public bool Enabled { get; set; }
        public bool IsBuiltIn { get; set; }
        public bool WindowsLinked { get; set; }
        public string WindowsUserName { get; set; }
        public DateTime CreatedUtc { get; set; }
        public DateTime LastLoginUtc { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class MediaAsset
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public MediaKind Kind { get; set; }
        public string Format { get; set; }
        public string Resolution { get; set; }
        public int DurationSeconds { get; set; }
        public string Category { get; set; }
        public string ChannelScope { get; set; }
        public bool Shared { get; set; }
        public int Version { get; set; }
        public string Status { get; set; }
        public string Source { get; set; }
        public string PlaybackSource { get; set; }
        public bool IsExternal { get; set; }
        public bool IsPlayable { get; set; }
    }

    [Serializable]
    public class ScheduleItem
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string Title { get; set; }
        public string AssetId { get; set; }
        public DateTime StartUtc { get; set; }
        public int DurationSeconds { get; set; }
        public ScheduleKind Kind { get; set; }
        public TransitionKind Transition { get; set; }
        public bool FixedStart { get; set; }
        public bool EmergencyOverride { get; set; }
        public bool LoopUntilFilled { get; set; }
        public string TriggerMode { get; set; }
        public string TriggerBinding { get; set; }
        public string SourceType { get; set; }
        public string ClipColor { get; set; }
        public bool CyclicPlayback { get; set; }
        public bool VoteDriven { get; set; }
        public bool Verified { get; set; }
        public string SubstituteAssetId { get; set; }
        public string AudioTrack { get; set; }
        public string SubtitlePath { get; set; }
        public string EditProfile { get; set; }
        public string SecondaryEventProfile { get; set; }
        public string Notes { get; set; }

        public DateTime GetEndUtc()
        {
            return StartUtc.AddSeconds(DurationSeconds);
        }
    }

    [Serializable]
    public class Channel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Tagline { get; set; }
        public string Theme { get; set; }
        public string Visibility { get; set; }
        public bool Premium { get; set; }
        public bool Enabled { get; set; }
        public int UtcOffsetHours { get; set; }
        public string AspectMode { get; set; }
        public string PrimaryOutput { get; set; }
        public string BackupOutput { get; set; }
        public int DelaySeconds { get; set; }
        public ChannelMode Mode { get; set; }
        public string Roles { get; set; }
        public string ActiveIptvInputId { get; set; }
        public bool LiveStreamingEnabled { get; set; }
    }

    [Serializable]
    public class OverlayTemplate
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Trigger { get; set; }
        public string Layer { get; set; }
        public bool Animated { get; set; }
        public string PreviewText { get; set; }
        public string Mode { get; set; }
    }

    [Serializable]
    public class OverlayActivation
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string TemplateId { get; set; }
        public string Text { get; set; }
        public DateTime StartUtc { get; set; }
        public DateTime EndUtc { get; set; }
    }

    [Serializable]
    public class AdCampaign
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Sponsor { get; set; }
        public decimal DailyBudget { get; set; }
        public decimal RevenueToday { get; set; }
        public int Impressions { get; set; }
        public int CompletionRate { get; set; }
        public string Placement { get; set; }
        public bool Active { get; set; }
    }

    [Serializable]
    public class ViewerMetric
    {
        public string ChannelId { get; set; }
        public int CurrentViewers { get; set; }
        public int PeakViewers { get; set; }
        public int ConcurrentConnections { get; set; }
        public double EngagementScore { get; set; }
        public int Likes { get; set; }
        public int ChatMessages { get; set; }
    }

    [Serializable]
    public class InteractionEvent
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public InteractionKind Kind { get; set; }
        public string Prompt { get; set; }
        public int ResponseCount { get; set; }
        public string Leaderboard { get; set; }
        public bool Moderated { get; set; }
        public DateTime StartedUtc { get; set; }
    }

    [Serializable]
    public class SmsMessage
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string SenderName { get; set; }
        public string SenderNumber { get; set; }
        public string MessageText { get; set; }
        public SmsMessageKind Kind { get; set; }
        public string VoteOptionId { get; set; }
        public DateTime ReceivedUtc { get; set; }
        public bool Approved { get; set; }
        public bool UsedOnAir { get; set; }
        public bool Priority { get; set; }
        public bool AutoReplied { get; set; }
        public bool Archived { get; set; }
    }

    [Serializable]
    public class SmsPollOption
    {
        public string Id { get; set; }
        public string Caption { get; set; }
        public int Votes { get; set; }
        public string ColorName { get; set; }
    }

    [Serializable]
    public class SmsPollSession
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string Title { get; set; }
        public string Prompt { get; set; }
        public bool IsElectionStyle { get; set; }
        public bool Active { get; set; }
        public bool ShowChartOverlay { get; set; }
        public DateTime StartedUtc { get; set; }
        public DateTime EndsUtc { get; set; }
        public List<SmsPollOption> Options { get; set; }
    }

    [Serializable]
    public class ViewerMeter
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public MeterKind Kind { get; set; }
        public string Name { get; set; }
        public string LeftLabel { get; set; }
        public string RightLabel { get; set; }
        public int LeftScore { get; set; }
        public int RightScore { get; set; }
        public bool Active { get; set; }
        public DateTime UpdatedUtc { get; set; }
    }

    [Serializable]
    public class SongItem
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public string FilmName { get; set; }
        public int SongNumber { get; set; }
        public int Votes { get; set; }
        public string FilePath { get; set; }
        public string SnapshotPath { get; set; }
        public string SourceFormat { get; set; }
        public int DurationSeconds { get; set; }
        public bool Enabled { get; set; }
        public bool Online { get; set; }
        public bool IsMusicVideo { get; set; }
        public bool HasSubtitles { get; set; }
        public string SubtitleLanguages { get; set; }
        public DateTime LastPlayedUtc { get; set; }
    }

    [Serializable]
    public class SpotAdItem
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string Name { get; set; }
        public string FilePath { get; set; }
        public int DurationSeconds { get; set; }
        public bool Enabled { get; set; }
        public bool Online { get; set; }
        public string PlayMode { get; set; }
        public string Options { get; set; }
    }

    [Serializable]
    public class BannerAdItem
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string Name { get; set; }
        public string Sponsor { get; set; }
        public string FilePath { get; set; }
        public string ImageFormat { get; set; }
        public string TransitionName { get; set; }
        public bool Enabled { get; set; }
        public bool Online { get; set; }
        public DateTime LastShownUtc { get; set; }
    }

    [Serializable]
    public class ScrollMessage
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public ScrollContentKind Kind { get; set; }
        public string Line1 { get; set; }
        public string Line2 { get; set; }
        public string FontStyleName { get; set; }
        public string ColorScheme { get; set; }
        public string ContentSource { get; set; }
        public bool Active { get; set; }
        public bool Online { get; set; }
        public int Speed { get; set; }
    }

    [Serializable]
    public class SnapshotGrab
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string SongId { get; set; }
        public string AssetId { get; set; }
        public string Title { get; set; }
        public string ImagePath { get; set; }
        public bool AutoGrab { get; set; }
        public DateTime CapturedUtc { get; set; }
    }

    [Serializable]
    public class GsmModemStatus
    {
        public string ChannelId { get; set; }
        public string DeviceName { get; set; }
        public string NetworkName { get; set; }
        public int BatteryLevel { get; set; }
        public int SignalLevel { get; set; }
        public bool IsConnected { get; set; }
        public bool SupportsSendReceive { get; set; }
        public bool AutoReplyEnabled { get; set; }
        public string AutoReplyText { get; set; }
        public DateTime LastSmsUtc { get; set; }
    }

    [Serializable]
    public class SmsReplyLog
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string MessageId { get; set; }
        public string RecipientMasked { get; set; }
        public string ReplyText { get; set; }
        public DateTime SentUtc { get; set; }
    }

    [Serializable]
    public class OutputProfile
    {
        public string ChannelId { get; set; }
        public string PreferredGpu { get; set; }
        public string PlaybackEngine { get; set; }
        public string ZoomMode { get; set; }
        public string Resolution { get; set; }
        public int ColorDepth { get; set; }
        public bool PreviewEnabled { get; set; }
        public bool AutoNvidiaTuning { get; set; }
        public string ClockPosition { get; set; }
        public string LogoPosition { get; set; }
        public string GraphPosition { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class IptvInputProfile
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string Name { get; set; }
        public string Protocol { get; set; }
        public string StreamUrl { get; set; }
        public string Format { get; set; }
        public string LatencyMode { get; set; }
        public bool AutoReconnect { get; set; }
        public bool Online { get; set; }
        public string HealthStatus { get; set; }
        public DateTime LastCheckedUtc { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class LiveStreamOutputProfile
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string Name { get; set; }
        public string Destination { get; set; }
        public string Protocol { get; set; }
        public string PublishUrl { get; set; }
        public string BitrateProfile { get; set; }
        public bool Active { get; set; }
        public bool AutoStart { get; set; }
        public string HealthStatus { get; set; }
        public int ViewerCount { get; set; }
        public int DroppedFrames { get; set; }
        public DateTime LastStartedUtc { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class HardwareTranscodingProfile
    {
        public string ChannelId { get; set; }
        public string EngineName { get; set; }
        public string DeviceName { get; set; }
        public string AccelerationApi { get; set; }
        public string InputFormats { get; set; }
        public string OutputProfiles { get; set; }
        public bool Active { get; set; }
        public int CpuUsage { get; set; }
        public int GpuUsage { get; set; }
        public int LatencyMs { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class MediaServerConnection
    {
        public string Id { get; set; }
        public string ChannelScope { get; set; }
        public string Name { get; set; }
        public string Platform { get; set; }
        public string BaseUrl { get; set; }
        public string LibraryName { get; set; }
        public string AuthMode { get; set; }
        public bool Reachable { get; set; }
        public string SyncStatus { get; set; }
        public int SyncedItems { get; set; }
        public DateTime LastSyncUtc { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class RssFeedProfile
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string Name { get; set; }
        public string FeedUrl { get; set; }
        public string BlockName { get; set; }
        public bool Active { get; set; }
        public int UpdateIntervalSeconds { get; set; }
        public DateTime LastUpdateUtc { get; set; }
        public string LatestHeadline { get; set; }
        public int StoryCount { get; set; }
        public string OutputMode { get; set; }
    }

    [Serializable]
    public class SecondaryEventItem
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string ScheduleItemId { get; set; }
        public string Name { get; set; }
        public string EventType { get; set; }
        public string Layer { get; set; }
        public string TriggerMode { get; set; }
        public string Timing { get; set; }
        public string ContentSummary { get; set; }
        public bool Active { get; set; }
    }

    [Serializable]
    public class ApplicationHook
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string Name { get; set; }
        public string Language { get; set; }
        public string EntryPoint { get; set; }
        public string TriggerScope { get; set; }
        public bool Enabled { get; set; }
        public DateTime LastRunUtc { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class ExternalDeviceProfile
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string Name { get; set; }
        public string InterfaceType { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public string TriggerMode { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class VoteAutomationProfile
    {
        public string ChannelId { get; set; }
        public bool Enabled { get; set; }
        public string VoteSource { get; set; }
        public int MajorityPercent { get; set; }
        public bool TelephoneVoteEnabled { get; set; }
        public string CurrentLeaderTitle { get; set; }
        public int CurrentLeaderVotes { get; set; }
        public DateTime LastPromotedUtc { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class PersonalTvProfile
    {
        public string ChannelId { get; set; }
        public string LibraryChannelId { get; set; }
        public string ExperienceName { get; set; }
        public string FavoriteCategories { get; set; }
        public bool IncludeSharedAssets { get; set; }
        public bool ShuffleLibrary { get; set; }
        public bool ClassicTvMode { get; set; }
        public bool OpenSourceEdition { get; set; }
        public int ScheduleWindowHours { get; set; }
        public string DeviceFocus { get; set; }
        public string EpgPath { get; set; }
        public DateTime LastCuratedUtc { get; set; }
        public string Summary { get; set; }
    }

    public class EpgEntry
    {
        public string ChannelId { get; set; }
        public DateTime StartLocal { get; set; }
        public DateTime EndLocal { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public string Kind { get; set; }
        public string Synopsis { get; set; }
    }

    public class DeviceStreamEndpoint
    {
        public string ChannelId { get; set; }
        public string DeviceName { get; set; }
        public string DeviceClass { get; set; }
        public string Protocol { get; set; }
        public string Endpoint { get; set; }
        public string Status { get; set; }
        public bool SupportsEpg { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class TitleTemplate
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Mode { get; set; }
        public bool Permanent { get; set; }
        public string ExampleHeadline { get; set; }
        public string ExampleSubHeadline { get; set; }
    }

    [Serializable]
    public class TitleEvent
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string TemplateId { get; set; }
        public string Headline { get; set; }
        public string SubHeadline { get; set; }
        public string CrawlText { get; set; }
        public string Source { get; set; }
        public bool Active { get; set; }
        public bool Permanent { get; set; }
        public DateTime ActivatedUtc { get; set; }
        public DateTime EndUtc { get; set; }
    }

    [Serializable]
    public class PublishedScheduleItem
    {
        public string ChannelId { get; set; }
        public DateTime PublishedUtc { get; set; }
        public string PublicPath { get; set; }
        public string Status { get; set; }
        public string DayLabel { get; set; }
        public string NowLine { get; set; }
        public string NextLine { get; set; }
        public string Summary { get; set; }
    }

    [Serializable]
    public class AutomationProfile
    {
        public string ChannelId { get; set; }
        public string TrafficSystem { get; set; }
        public string PlayoutSystem { get; set; }
        public bool AutoSyncEnabled { get; set; }
        public bool EmailWarnings { get; set; }
        public bool SilenceDetection { get; set; }
        public bool RedundancyEnabled { get; set; }
        public bool FileManagerEnabled { get; set; }
        public bool LoggerEnabled { get; set; }
        public DateTime LastPlaylistSyncUtc { get; set; }
        public DateTime LastCommercialSyncUtc { get; set; }
        public DateTime LastHealthCheckUtc { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class SystemAlert
    {
        public DateTime TimeUtc { get; set; }
        public AlertSeverity Severity { get; set; }
        public string ChannelId { get; set; }
        public string Source { get; set; }
        public string Message { get; set; }
    }

    [Serializable]
    public class AsRunEntry
    {
        public DateTime TimeUtc { get; set; }
        public string ChannelId { get; set; }
        public string Title { get; set; }
        public ScheduleKind Kind { get; set; }
        public string Result { get; set; }
        public int DurationSeconds { get; set; }
    }

    [Serializable]
    public class AuditEntry
    {
        public DateTime TimeUtc { get; set; }
        public string UserName { get; set; }
        public string Action { get; set; }
        public string Detail { get; set; }
    }

    public class PlaybackSourceInfo
    {
        public string ChannelId { get; set; }
        public string ItemId { get; set; }
        public string Title { get; set; }
        public string SourcePath { get; set; }
        public string Format { get; set; }
        public string PlaybackEngine { get; set; }
        public bool SupportsWindowsMediaPlayer { get; set; }
        public bool IsStreamSource { get; set; }
        public string StatusText { get; set; }
    }

    public class ChannelRuntimeState
    {
        public string ChannelId { get; set; }
        public string CurrentItemId { get; set; }
        public string CurrentTitle { get; set; }
        public string NextTitle { get; set; }
        public int PositionSeconds { get; set; }
        public int DurationSeconds { get; set; }
        public bool UsingFiller { get; set; }
        public bool IsLive { get; set; }
        public bool IsEmergency { get; set; }
        public bool IsBackup { get; set; }
        public string AspectMode { get; set; }
        public string OutputLabel { get; set; }
        public int Viewers { get; set; }
        public int PeakViewers { get; set; }
        public double EngagementScore { get; set; }
        public DateTime ChannelClockUtc { get; set; }
        public string PublishedPath { get; set; }
        public bool TrafficSyncHealthy { get; set; }
        public bool SilenceWatchEnabled { get; set; }
        public string CurrentPlaybackSource { get; set; }
        public string PlaybackEngine { get; set; }
        public string PlaybackStatus { get; set; }
        public string ActiveInputLabel { get; set; }
        public string StreamingStatus { get; set; }
        public int ActiveStreamCount { get; set; }
        public string CurrentBannerText { get; set; }
        public string CurrentScrollLine1 { get; set; }
        public string CurrentScrollLine2 { get; set; }
        public string NewSmsIndicatorText { get; set; }
        public string DigitalClockText { get; set; }
    }

    [Serializable]
    public class AppSnapshot
    {
        public List<OperatorAccount> Accounts { get; set; }
        public List<Channel> Channels { get; set; }
        public List<MediaAsset> Assets { get; set; }
        public List<ScheduleItem> Schedule { get; set; }
        public List<OverlayTemplate> OverlayTemplates { get; set; }
        public List<OverlayActivation> ActiveOverlays { get; set; }
        public List<AdCampaign> Campaigns { get; set; }
        public List<ViewerMetric> ViewerMetrics { get; set; }
        public List<InteractionEvent> Interactions { get; set; }
        public List<SmsMessage> SmsInbox { get; set; }
        public List<SmsPollSession> PollSessions { get; set; }
        public List<ViewerMeter> ViewerMeters { get; set; }
        public List<SongItem> Songs { get; set; }
        public List<SpotAdItem> SpotAds { get; set; }
        public List<BannerAdItem> BannerAds { get; set; }
        public List<ScrollMessage> ScrollMessages { get; set; }
        public List<SnapshotGrab> SnapshotGrabs { get; set; }
        public List<GsmModemStatus> GsmModems { get; set; }
        public List<SmsReplyLog> SmsReplyLog { get; set; }
        public List<OutputProfile> OutputProfiles { get; set; }
        public List<IptvInputProfile> IptvInputs { get; set; }
        public List<LiveStreamOutputProfile> LiveStreamOutputs { get; set; }
        public List<HardwareTranscodingProfile> HardwareTranscodingProfiles { get; set; }
        public List<MediaServerConnection> MediaServerConnections { get; set; }
        public List<RssFeedProfile> RssFeeds { get; set; }
        public List<SecondaryEventItem> SecondaryEvents { get; set; }
        public List<ApplicationHook> ApplicationHooks { get; set; }
        public List<ExternalDeviceProfile> ExternalDevices { get; set; }
        public List<VoteAutomationProfile> VoteAutomationProfiles { get; set; }
        public List<PersonalTvProfile> PersonalTvProfiles { get; set; }
        public List<TitleTemplate> TitleTemplates { get; set; }
        public List<TitleEvent> TitleEvents { get; set; }
        public List<PublishedScheduleItem> PublishedSchedules { get; set; }
        public List<AutomationProfile> AutomationProfiles { get; set; }
        public List<SystemAlert> Alerts { get; set; }
        public List<AsRunEntry> AsRunLog { get; set; }
        public List<AuditEntry> AuditTrail { get; set; }
        public DateTime SimulatedUtc { get; set; }

        public void EnsureInitialized()
        {
            if (Accounts == null) Accounts = new List<OperatorAccount>();
            if (Channels == null) Channels = new List<Channel>();
            if (Assets == null) Assets = new List<MediaAsset>();
            if (Schedule == null) Schedule = new List<ScheduleItem>();
            if (OverlayTemplates == null) OverlayTemplates = new List<OverlayTemplate>();
            if (ActiveOverlays == null) ActiveOverlays = new List<OverlayActivation>();
            if (Campaigns == null) Campaigns = new List<AdCampaign>();
            if (ViewerMetrics == null) ViewerMetrics = new List<ViewerMetric>();
            if (Interactions == null) Interactions = new List<InteractionEvent>();
            if (SmsInbox == null) SmsInbox = new List<SmsMessage>();
            if (PollSessions == null) PollSessions = new List<SmsPollSession>();
            if (ViewerMeters == null) ViewerMeters = new List<ViewerMeter>();
            if (Songs == null) Songs = new List<SongItem>();
            if (SpotAds == null) SpotAds = new List<SpotAdItem>();
            if (BannerAds == null) BannerAds = new List<BannerAdItem>();
            if (ScrollMessages == null) ScrollMessages = new List<ScrollMessage>();
            if (SnapshotGrabs == null) SnapshotGrabs = new List<SnapshotGrab>();
            if (GsmModems == null) GsmModems = new List<GsmModemStatus>();
            if (SmsReplyLog == null) SmsReplyLog = new List<SmsReplyLog>();
            if (OutputProfiles == null) OutputProfiles = new List<OutputProfile>();
            if (IptvInputs == null) IptvInputs = new List<IptvInputProfile>();
            if (LiveStreamOutputs == null) LiveStreamOutputs = new List<LiveStreamOutputProfile>();
            if (HardwareTranscodingProfiles == null) HardwareTranscodingProfiles = new List<HardwareTranscodingProfile>();
            if (MediaServerConnections == null) MediaServerConnections = new List<MediaServerConnection>();
            if (RssFeeds == null) RssFeeds = new List<RssFeedProfile>();
            if (SecondaryEvents == null) SecondaryEvents = new List<SecondaryEventItem>();
            if (ApplicationHooks == null) ApplicationHooks = new List<ApplicationHook>();
            if (ExternalDevices == null) ExternalDevices = new List<ExternalDeviceProfile>();
            if (VoteAutomationProfiles == null) VoteAutomationProfiles = new List<VoteAutomationProfile>();
            if (PersonalTvProfiles == null) PersonalTvProfiles = new List<PersonalTvProfile>();
            if (TitleTemplates == null) TitleTemplates = new List<TitleTemplate>();
            if (TitleEvents == null) TitleEvents = new List<TitleEvent>();
            if (PublishedSchedules == null) PublishedSchedules = new List<PublishedScheduleItem>();
            if (AutomationProfiles == null) AutomationProfiles = new List<AutomationProfile>();
            if (Alerts == null) Alerts = new List<SystemAlert>();
            if (AsRunLog == null) AsRunLog = new List<AsRunEntry>();
            if (AuditTrail == null) AuditTrail = new List<AuditEntry>();

            foreach (var poll in PollSessions)
            {
                if (poll.Options == null)
                {
                    poll.Options = new List<SmsPollOption>();
                }
            }
        }
    }
}
