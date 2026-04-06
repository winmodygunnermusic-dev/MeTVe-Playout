using System;
using System.Collections.Generic;
using System.Linq;
using MeTVePlayout.Models;

namespace MeTVePlayout.Services
{
    public static class DemoDataFactory
    {
        private const int DemoShowcaseYears = 5;

        public static AppSnapshot CreateDemoSnapshot()
        {
            var snapshot = new AppSnapshot();
            snapshot.EnsureInitialized();
            snapshot.SimulatedUtc = DateTime.UtcNow;

            SeedAccounts(snapshot);

            snapshot.Channels.Add(new Channel
            {
                Id = "metve-prime",
                Name = "MeTVe Prime",
                Tagline = "Digital TV Nostalgia Internet Satellite",
                Theme = "Aqua Glass",
                Visibility = "Public",
                Premium = false,
                Enabled = true,
                UtcOffsetHours = 2,
                AspectMode = "16:9",
                PrimaryOutput = "RTMP + Embedded Player + Archive Feed",
                BackupOutput = "UDP Redundant Mirror",
                DelaySeconds = 7,
                Mode = ChannelMode.Automated,
                Roles = "Director, Scheduler, Graphics",
                ActiveIptvInputId = string.Empty,
                LiveStreamingEnabled = true
            });

            snapshot.Channels.Add(new Channel
            {
                Id = "retrovision",
                Name = "RetroVision 7",
                Tagline = "Era-specific classics and archive restorations",
                Theme = "Legacy Night",
                Visibility = "Public",
                Premium = false,
                Enabled = true,
                UtcOffsetHours = 0,
                AspectMode = "4:3",
                PrimaryOutput = "HLS + YouTube + VidLii",
                BackupOutput = "SRT Simulated Backup",
                DelaySeconds = 15,
                Mode = ChannelMode.Automated,
                Roles = "Scheduler, Archivist",
                ActiveIptvInputId = string.Empty,
                LiveStreamingEnabled = true
            });

            snapshot.Channels.Add(new Channel
            {
                Id = "campus24",
                Name = "Campus24",
                Tagline = "Educational network with live assist windows",
                Theme = "Skyline",
                Visibility = "Private",
                Premium = false,
                Enabled = true,
                UtcOffsetHours = -5,
                AspectMode = "16:9",
                PrimaryOutput = "WebRTC + RTMP Classroom Feed",
                BackupOutput = "Time-delay backup recorder",
                DelaySeconds = 3,
                Mode = ChannelMode.Automated,
                Roles = "Operator, Producer, Moderator",
                ActiveIptvInputId = string.Empty,
                LiveStreamingEnabled = true
            });

            snapshot.Channels.Add(new Channel
            {
                Id = "creatorx-live",
                Name = "CreatorX Live",
                Tagline = "Interactive creator channel with premium overlays",
                Theme = "Studio Ice",
                Visibility = "Premium",
                Premium = true,
                Enabled = true,
                UtcOffsetHours = 1,
                AspectMode = "16:9",
                PrimaryOutput = "RTMP + HLS + Simulcast Encoder",
                BackupOutput = "Failover cloud playout sim",
                DelaySeconds = 10,
                Mode = ChannelMode.LiveAssist,
                Roles = "Host, Operator, Ad Sales",
                ActiveIptvInputId = "iptv-creatorx-1",
                LiveStreamingEnabled = true
            });

            SeedAssets(snapshot);
            SeedSchedule(snapshot);
            SeedOverlays(snapshot);
            SeedCampaigns(snapshot);
            SeedMetrics(snapshot);
            SeedInteractions(snapshot);
            SeedSmsAndTitler(snapshot);
            SeedAutomation(snapshot);
            SeedMusicAutomation(snapshot);
            SeedStreaming(snapshot);
            SeedPlatformServices(snapshot);
            SeedTeleAutomation(snapshot);
            SeedPersonalTv(snapshot);
            SeedLogs(snapshot);
            return snapshot;
        }

        private static void SeedAccounts(AppSnapshot snapshot)
        {
            snapshot.Accounts.AddRange(new[]
            {
                new OperatorAccount
                {
                    Id = "acct-metvepro",
                    UserName = "metvepro",
                    DisplayName = "MeTVe Pro Admin",
                    Email = "admin@metve.local",
                    PasswordHash = AccountService.ComputePasswordHash("metvepro"),
                    Edition = "MeTVe Pro Full",
                    Roles = "Administrator, Scheduler, Graphics, Sales",
                    Enabled = true,
                    IsBuiltIn = true,
                    WindowsLinked = false,
                    WindowsUserName = string.Empty,
                    CreatedUtc = snapshot.SimulatedUtc.AddYears(-1),
                    LastLoginUtc = snapshot.SimulatedUtc.AddDays(-1),
                    Notes = "Primary seeded full-version demo account for the MeTVe operator console."
                },
                new OperatorAccount
                {
                    Id = "acct-windowsdemo",
                    UserName = "windowsdemo",
                    DisplayName = "Windows Studio Demo",
                    Email = "windows@metve.local",
                    PasswordHash = AccountService.ComputePasswordHash("windowsdemo"),
                    Edition = "MeTVe Pro Full",
                    Roles = "Operator, Producer, Moderator",
                    Enabled = true,
                    IsBuiltIn = true,
                    WindowsLinked = false,
                    WindowsUserName = string.Empty,
                    CreatedUtc = snapshot.SimulatedUtc.AddMonths(-8),
                    LastLoginUtc = snapshot.SimulatedUtc.AddDays(-2),
                    Notes = "Seeded Windows-focused full-version demo account. Use Windows Login to auto-create a local linked account for the current PC user."
                },
                new OperatorAccount
                {
                    Id = "acct-guestdemo",
                    UserName = "guestdemo",
                    DisplayName = "MeTVe Guest Demo",
                    Email = "guest@metve.local",
                    PasswordHash = AccountService.ComputePasswordHash("guestdemo"),
                    Edition = "Demo",
                    Roles = "Viewer, Scheduler",
                    Enabled = true,
                    IsBuiltIn = true,
                    WindowsLinked = false,
                    WindowsUserName = string.Empty,
                    CreatedUtc = snapshot.SimulatedUtc.AddMonths(-6),
                    LastLoginUtc = snapshot.SimulatedUtc.AddDays(-5),
                    Notes = "Quick evaluation account for the packaged demo build."
                }
            });
        }

        private static void SeedAssets(AppSnapshot snapshot)
        {
            snapshot.Assets.AddRange(new[]
            {
                CreateAsset("asset-morning", "Morning Satellite Wake-Up", MediaKind.Video, "MP4", "HD", 1800, "Show", "metve-prime", false, 3, "Ready", "Internal ingest", false, true),
                CreateAsset("asset-jingles", "Crystal Station Ident Pack", MediaKind.Bumper, "MOV", "HD", 90, "Bumper", "shared", true, 5, "Ready", "Graphics server", false, true),
                CreateAsset("asset-archive", "Archive Capsule 2004", MediaKind.Archive, "MPEG-2", "SD", 2700, "Archive", "retrovision", false, 11, "Restored", "Tape ingest", false, true),
                CreateAsset("asset-flash", "Retro Arcade Challenge", MediaKind.Game, "SWF", "SD", 900, "Games", "retrovision", false, 2, "Playable", "Flash wrapper", false, true),
                CreateAsset("asset-edu", "Campus Lecture: Design Systems", MediaKind.Video, "WMV", "HD", 3600, "Education", "campus24", false, 4, "Ready", "Faculty upload", false, true),
                CreateAsset("asset-news", "Breaking News Shell", MediaKind.Video, "AVI", "SD", 300, "Emergency", "shared", true, 6, "Ready", "Control room", false, true),
                CreateAsset("asset-live", "Live Studio Window", MediaKind.Video, "TS", "Full HD", 900, "Live", "creatorx-live", false, 1, "Ready", "Capture node", false, true),
                CreateAsset("asset-promo", "Weekend Promo Carousel", MediaKind.Promo, "MP4", "Full HD", 120, "Promo", "shared", true, 7, "Ready", "Promo bay", false, true),
                CreateAsset("asset-ad1", "Sponsor Reel Alpha", MediaKind.Commercial, "MP4", "HD", 30, "Ads", "shared", true, 2, "Ready", "Ad server", false, true),
                CreateAsset("asset-ad2", "Sponsor Reel Beta", MediaKind.Commercial, "WMV", "HD", 45, "Ads", "shared", true, 4, "Ready", "Ad server", false, true),
                CreateAsset("asset-ad3", "Overlay Brand Sting", MediaKind.Commercial, "WebM", "HD", 20, "Ads", "shared", true, 3, "Ready", "Ad server", false, true),
                CreateAsset("asset-filler", "Aqua Filler Loop", MediaKind.Video, "MKV", "Full HD", 300, "Filler", "shared", true, 8, "Ready", "Automation", false, true),
                CreateAsset("asset-viblii", "VidLii Music Hour", MediaKind.External, "External", "HD", 2400, "External", "shared", true, 1, "Linked", "VidLii", true, true),
                CreateAsset("asset-youtube", "YouTube Import Special", MediaKind.External, "External", "Full HD", 1800, "External", "shared", true, 2, "Linked", "YouTube", true, true),
                CreateAsset("asset-audio", "Night Pulse Audio Bed", MediaKind.Audio, "MP3", "Stereo", 1200, "Music", "shared", true, 9, "Ready", "Music vault", false, true),
                CreateAsset("asset-quiz", "SMS Trivia Interstitial", MediaKind.Video, "FLV", "SD", 600, "Interactive", "creatorx-live", false, 2, "Ready", "Interactive bucket", false, true),
                CreateAsset("asset-countdown", "Countdown Clock", MediaKind.Video, "MOV", "HD", 180, "Graphics", "shared", true, 5, "Ready", "Graphics bay", false, true),
                CreateAsset("asset-uplink", "Satellite Uplink Sim", MediaKind.Video, "TS", "UHD", 1500, "Operations", "metve-prime", false, 1, "Ready", "Output test", false, true),
                CreateAsset("asset-archive2", "Classic Cartoon Capsule", MediaKind.Archive, "AVI", "SD", 1500, "Archive", "retrovision", false, 7, "Ready", "Archive shelf", false, true),
                CreateAsset("asset-campuslive", "Student Town Hall", MediaKind.Video, "MP4", "HD", 1200, "Live", "campus24", false, 2, "Ready", "Studio ingest", false, true)
            });
        }

        private static MediaAsset CreateAsset(string id, string title, MediaKind kind, string format, string resolution, int duration, string category, string scope, bool shared, int version, string status, string source, bool external, bool playable)
        {
            return new MediaAsset
            {
                Id = id,
                Title = title,
                Kind = kind,
                Format = format,
                Resolution = resolution,
                DurationSeconds = duration,
                Category = category,
                ChannelScope = scope,
                Shared = shared,
                Version = version,
                Status = status,
                Source = source,
                PlaybackSource = BuildPlaybackSource(id, format, external),
                IsExternal = external,
                IsPlayable = playable
            };
        }

        private static string BuildPlaybackSource(string id, string format, bool external)
        {
            string extension = (format ?? string.Empty).ToLowerInvariant();
            switch (extension)
            {
                case "mpeg-2":
                    extension = "mpg";
                    break;
                case "external":
                    extension = "asf";
                    break;
                case "quicktime":
                    extension = "mov";
                    break;
                case "flash":
                    extension = "avi";
                    break;
            }

            if (string.IsNullOrEmpty(extension))
            {
                extension = "avi";
            }

            string root = external ? @"D:\Media\Streams\" : @"D:\Media\Library\";
            return root + id.Replace("asset-", string.Empty) + "." + extension;
        }

        private static void SeedSchedule(AppSnapshot snapshot)
        {
            DateTime today = DateTime.UtcNow.Date;
            DateTime monthCursor = new DateTime(today.Year, today.Month, 1);
            DateTime monthLimit = monthCursor.AddYears(DemoShowcaseYears);
            int monthIndex = 0;
            bool seededCurrentDay = false;

            while (monthCursor < monthLimit)
            {
                bool isCurrentMonth = monthCursor.Year == today.Year && monthCursor.Month == today.Month;
                DateTime showcaseDay = isCurrentMonth ? today : monthCursor;
                SeedShowcaseScheduleDay(snapshot, showcaseDay, monthIndex);
                if (showcaseDay == today)
                {
                    seededCurrentDay = true;
                }

                monthCursor = monthCursor.AddMonths(1);
                monthIndex++;
            }

            if (!seededCurrentDay)
            {
                SeedShowcaseScheduleDay(snapshot, today, 0);
            }
        }

        private static void SeedShowcaseScheduleDay(AppSnapshot snapshot, DateTime dayUtc, int monthIndex)
        {
            string phaseLabel = dayUtc.ToString("MMM yyyy");

            bool primeSatelliteWindow = monthIndex % 4 == 0;
            bool retroWeekendShowcase = monthIndex % 3 == 1;
            bool campusEventMonth = monthIndex % 2 == 0;
            bool creatorFinaleMonth = monthIndex % 3 == 2;

            SeedChannelSchedule(snapshot, "metve-prime", dayUtc.AddHours(5), new[]
            {
                Item("Morning Satellite Wake-Up", "asset-morning", 1800, ScheduleKind.Program, TransitionKind.Fade, true, false, "Fixed morning opening | 5-year demo " + phaseLabel),
                Item("Crystal Station Ident Pack", "asset-jingles", 90, ScheduleKind.Promo, TransitionKind.Cut, false, false, "Animated branding | " + phaseLabel),
                Item(primeSatelliteWindow ? "Satellite Uplink Sim" : "Weekend Promo Carousel", primeSatelliteWindow ? "asset-uplink" : "asset-promo", primeSatelliteWindow ? 1500 : 120, primeSatelliteWindow ? ScheduleKind.Program : ScheduleKind.Promo, primeSatelliteWindow ? TransitionKind.Fade : TransitionKind.Wipe, false, false, primeSatelliteWindow ? "Quarterly uplink operations showcase" : "Promo roll | 5-year demo"),
                Item("YouTube Import Special", "asset-youtube", 1800, ScheduleKind.Program, TransitionKind.Fade, true, false, "External ingest | " + phaseLabel),
                Item("Sponsor Reel Alpha", "asset-ad1", 30, ScheduleKind.Ad, TransitionKind.Cut, true, false, "Pre-roll"),
                Item(primeSatelliteWindow ? "Weekend Promo Carousel" : "Satellite Uplink Sim", primeSatelliteWindow ? "asset-promo" : "asset-uplink", primeSatelliteWindow ? 120 : 1500, primeSatelliteWindow ? ScheduleKind.Promo : ScheduleKind.Program, primeSatelliteWindow ? TransitionKind.Wipe : TransitionKind.Fade, false, false, primeSatelliteWindow ? "Late promo" : "Output test feature"),
                Item("Sponsor Reel Beta", "asset-ad2", 45, ScheduleKind.Ad, TransitionKind.Cut, true, false, "Mid-roll"),
                Item("Night Pulse Audio Bed", "asset-audio", 1200, ScheduleKind.Filler, TransitionKind.Fade, false, false, "Audio fallback"),
                Item("Weekend Promo Carousel", "asset-promo", 120, ScheduleKind.Promo, TransitionKind.Wipe, false, false, "Five-year demo month closer")
            });

            SeedChannelSchedule(snapshot, "retrovision", dayUtc.AddHours(6), new[]
            {
                Item(retroWeekendShowcase ? "Classic Cartoon Capsule" : "Archive Capsule 2004", retroWeekendShowcase ? "asset-archive2" : "asset-archive", retroWeekendShowcase ? 1500 : 2700, ScheduleKind.Program, TransitionKind.Cut, true, false, retroWeekendShowcase ? "Featured archive cartoon | " + phaseLabel : "Tape restore block | " + phaseLabel),
                Item("Crystal Station Ident Pack", "asset-jingles", 90, ScheduleKind.Promo, TransitionKind.Cut, false, false, "Vintage ident"),
                Item(retroWeekendShowcase ? "Archive Capsule 2004" : "Classic Cartoon Capsule", retroWeekendShowcase ? "asset-archive" : "asset-archive2", retroWeekendShowcase ? 2700 : 1500, ScheduleKind.Program, TransitionKind.Cut, false, false, retroWeekendShowcase ? "Archive headline feature" : "Archive cartoon"),
                Item("Retro Arcade Challenge", "asset-flash", 900, ScheduleKind.Program, TransitionKind.Wipe, false, false, "Flash wrapper"),
                Item("Sponsor Reel Alpha", "asset-ad1", 30, ScheduleKind.Ad, TransitionKind.Cut, true, false, "Sponsor break"),
                Item("VidLii Music Hour", "asset-viblii", 2400, ScheduleKind.Program, TransitionKind.Fade, true, false, retroWeekendShowcase ? "Retro weekend music block" : "External retro music"),
                Item("Sponsor Reel Beta", "asset-ad2", 45, ScheduleKind.Ad, TransitionKind.Cut, true, false, "Sponsor break")
            });

            SeedChannelSchedule(snapshot, "campus24", dayUtc.AddHours(7), new[]
            {
                Item("Campus Lecture: Design Systems", "asset-edu", 3600, ScheduleKind.Program, TransitionKind.Fade, true, false, "Main lecture | 5-year showcase"),
                Item("Weekend Promo Carousel", "asset-promo", 120, ScheduleKind.Promo, TransitionKind.Wipe, false, false, "Upcoming webinar"),
                Item(campusEventMonth ? "Student Town Hall" : "Campus Lecture: Design Systems", campusEventMonth ? "asset-campuslive" : "asset-edu", campusEventMonth ? 1200 : 3600, campusEventMonth ? ScheduleKind.Live : ScheduleKind.Program, campusEventMonth ? TransitionKind.Cut : TransitionKind.Fade, true, false, campusEventMonth ? "Monthly live assist window" : "Repeat class"),
                Item("Sponsor Reel Alpha", "asset-ad1", 30, ScheduleKind.Ad, TransitionKind.Cut, true, false, "Public service sponsor"),
                Item(campusEventMonth ? "Campus Lecture: Design Systems" : "Student Town Hall", campusEventMonth ? "asset-edu" : "asset-campuslive", campusEventMonth ? 3600 : 1200, campusEventMonth ? ScheduleKind.Program : ScheduleKind.Live, campusEventMonth ? TransitionKind.Fade : TransitionKind.Cut, false, false, campusEventMonth ? "Repeat class" : "Studio follow-up live assist"),
                Item("Countdown Clock", "asset-countdown", 180, ScheduleKind.Promo, TransitionKind.Wipe, false, false, "Event countdown")
            });

            SeedChannelSchedule(snapshot, "creatorx-live", dayUtc.AddHours(8), new[]
            {
                Item("Live Studio Window", "asset-live", 900, ScheduleKind.Live, TransitionKind.Cut, true, false, "Host take-over | " + phaseLabel),
                Item("SMS Trivia Interstitial", "asset-quiz", 600, ScheduleKind.Program, TransitionKind.Fade, false, false, "Interactive block"),
                Item("Sponsor Reel Beta", "asset-ad2", 45, ScheduleKind.Ad, TransitionKind.Cut, true, false, "Mid-roll sponsor"),
                Item("VidLii Music Hour", "asset-viblii", 2400, ScheduleKind.Program, TransitionKind.Fade, false, false, creatorFinaleMonth ? "Community picks finale month" : "Community picks"),
                Item("Overlay Brand Sting", "asset-ad3", 20, ScheduleKind.Ad, TransitionKind.Wipe, true, false, "Overlay sponsorship"),
                Item(creatorFinaleMonth ? "Countdown Clock" : "YouTube Import Special", creatorFinaleMonth ? "asset-countdown" : "asset-youtube", creatorFinaleMonth ? 180 : 1800, creatorFinaleMonth ? ScheduleKind.Promo : ScheduleKind.Program, creatorFinaleMonth ? TransitionKind.Wipe : TransitionKind.Fade, false, false, creatorFinaleMonth ? "Countdown to showcase finale" : "Cross-platform highlight"),
                Item(creatorFinaleMonth ? "YouTube Import Special" : "Countdown Clock", creatorFinaleMonth ? "asset-youtube" : "asset-countdown", creatorFinaleMonth ? 1800 : 180, creatorFinaleMonth ? ScheduleKind.Program : ScheduleKind.Promo, creatorFinaleMonth ? TransitionKind.Fade : TransitionKind.Wipe, false, false, creatorFinaleMonth ? "Cross-platform finale highlight" : "Countdown to live hour")
            });
        }

        private static void SeedChannelSchedule(AppSnapshot snapshot, string channelId, DateTime startUtc, IEnumerable<ScheduleItem> items)
        {
            DateTime cursor = startUtc;
            foreach (var item in items)
            {
                item.Id = Guid.NewGuid().ToString("N");
                item.ChannelId = channelId;
                item.StartUtc = cursor;
                snapshot.Schedule.Add(item);
                cursor = cursor.AddSeconds(item.DurationSeconds);
            }
        }

        private static ScheduleItem Item(string title, string assetId, int durationSeconds, ScheduleKind kind, TransitionKind transition, bool fixedStart, bool emergencyOverride, string notes)
        {
            return new ScheduleItem
            {
                Title = title,
                AssetId = assetId,
                DurationSeconds = durationSeconds,
                Kind = kind,
                Transition = transition,
                FixedStart = fixedStart,
                EmergencyOverride = emergencyOverride,
                LoopUntilFilled = false,
                Notes = notes
            };
        }

        private static void SeedOverlays(AppSnapshot snapshot)
        {
            snapshot.OverlayTemplates.AddRange(new[]
            {
                new OverlayTemplate { Id = "bug", Name = "Animated Logo Bug", Trigger = "On Air", Layer = "Top Right", Animated = true, PreviewText = "MeTVe", Mode = "Auto" },
                new OverlayTemplate { Id = "ticker", Name = "LTR News Ticker", Trigger = "Breaking / promos", Layer = "Bottom", Animated = true, PreviewText = "Breaking news, schedule reminders, SMS crawl", Mode = "Manual" },
                new OverlayTemplate { Id = "lower-third", Name = "Lower Third", Trigger = "Live guest intro", Layer = "Lower", Animated = true, PreviewText = "Guest Name / Topic", Mode = "Manual" },
                new OverlayTemplate { Id = "countdown", Name = "Countdown Timer", Trigger = "Event warm-up", Layer = "Center", Animated = true, PreviewText = "00:03:00", Mode = "Manual" },
                new OverlayTemplate { Id = "pip", Name = "Picture in Picture", Trigger = "Live assist", Layer = "Multi-Box", Animated = false, PreviewText = "Preview B", Mode = "Manual" },
                new OverlayTemplate { Id = "screen-cap", Name = "Screen Cap Window", Trigger = "Studio apps / browser", Layer = "Soft Edge Box", Animated = true, PreviewText = "Desktop or browser capture", Mode = "Automatic" },
                new OverlayTemplate { Id = "analog-clock", Name = "Analog Clock Stack", Trigger = "Clock / sensor", Layer = "Top Left", Animated = true, PreviewText = "Dial + hands", Mode = "Automatic" },
                new OverlayTemplate { Id = "roll", Name = "Vertical Roll", Trigger = "Credits / news", Layer = "Full / lower area", Animated = true, PreviewText = "Vertical roll text", Mode = "Manual" },
                new OverlayTemplate { Id = "sms-banner", Name = "SMS Greeting Banner", Trigger = "GSM inbox", Layer = "Lower", Animated = true, PreviewText = "Greeting message", Mode = "Automatic" },
                new OverlayTemplate { Id = "poll-chart", Name = "Election Poll Chart", Trigger = "SMS votes", Layer = "Upper Right", Animated = true, PreviewText = "Vote bars", Mode = "Automatic" },
                new OverlayTemplate { Id = "love-meter", Name = "Love Meter", Trigger = "SMS dedication", Layer = "Upper Left", Animated = true, PreviewText = "Love score", Mode = "Manual" },
                new OverlayTemplate { Id = "friends-meter", Name = "Friends Meter", Trigger = "SMS dedication", Layer = "Upper Left", Animated = true, PreviewText = "Friends score", Mode = "Manual" },
                new OverlayTemplate { Id = "rtl-ticker", Name = "RTL SMS Ticker", Trigger = "Audience chat", Layer = "Bottom", Animated = true, PreviewText = "رسائل المشاهدين", Mode = "Manual" }
            });

            snapshot.ActiveOverlays.Add(new OverlayActivation
            {
                Id = Guid.NewGuid().ToString("N"),
                ChannelId = "metve-prime",
                TemplateId = "bug",
                Text = "Animated Logo Bug",
                StartUtc = snapshot.SimulatedUtc,
                EndUtc = snapshot.SimulatedUtc.AddHours(48)
            });
        }

        private static void SeedCampaigns(AppSnapshot snapshot)
        {
            snapshot.Campaigns.AddRange(new[]
            {
                new AdCampaign { Id = "camp-alpha", Name = "Morning Sponsor Burst", Sponsor = "AquaTel", DailyBudget = 900m, RevenueToday = 344m, Impressions = 12450, CompletionRate = 82, Placement = "Pre/Mid-roll", Active = true },
                new AdCampaign { Id = "camp-beta", Name = "Overlay Branding Week", Sponsor = "RetroMart", DailyBudget = 650m, RevenueToday = 281m, Impressions = 9020, CompletionRate = 75, Placement = "Overlay + ticker", Active = true },
                new AdCampaign { Id = "camp-gamma", Name = "Premium Quiz Night", Sponsor = "Campus Cloud", DailyBudget = 1200m, RevenueToday = 517m, Impressions = 14320, CompletionRate = 88, Placement = "Interactive + live", Active = true }
            });
        }

        private static void SeedMetrics(AppSnapshot snapshot)
        {
            snapshot.ViewerMetrics.AddRange(new[]
            {
                new ViewerMetric { ChannelId = "metve-prime", CurrentViewers = 412, PeakViewers = 570, ConcurrentConnections = 450, EngagementScore = 71.2, Likes = 144, ChatMessages = 33 },
                new ViewerMetric { ChannelId = "retrovision", CurrentViewers = 298, PeakViewers = 402, ConcurrentConnections = 320, EngagementScore = 67.4, Likes = 90, ChatMessages = 21 },
                new ViewerMetric { ChannelId = "campus24", CurrentViewers = 214, PeakViewers = 289, ConcurrentConnections = 230, EngagementScore = 78.8, Likes = 84, ChatMessages = 58 },
                new ViewerMetric { ChannelId = "creatorx-live", CurrentViewers = 534, PeakViewers = 690, ConcurrentConnections = 571, EngagementScore = 82.6, Likes = 211, ChatMessages = 133 }
            });
        }

        private static void SeedInteractions(AppSnapshot snapshot)
        {
            snapshot.Interactions.AddRange(new[]
            {
                new InteractionEvent { Id = "int-sms", ChannelId = "creatorx-live", Kind = InteractionKind.Sms, Prompt = "Dedications and shout-outs", ResponseCount = 47, Leaderboard = "Lina 58 | Omar 41 | Nia 39", Moderated = true, StartedUtc = snapshot.SimulatedUtc.AddMinutes(-12) },
                new InteractionEvent { Id = "int-poll", ChannelId = "campus24", Kind = InteractionKind.Poll, Prompt = "Vote: Next workshop topic", ResponseCount = 122, Leaderboard = "Design 44% | Audio 31% | Graphics 25%", Moderated = true, StartedUtc = snapshot.SimulatedUtc.AddMinutes(-35) },
                new InteractionEvent { Id = "int-quiz", ChannelId = "creatorx-live", Kind = InteractionKind.Quiz, Prompt = "Quiz night jackpot round", ResponseCount = 71, Leaderboard = "Nova 95 | Ken 90 | Dia 88", Moderated = false, StartedUtc = snapshot.SimulatedUtc.AddMinutes(-8) },
                new InteractionEvent { Id = "int-chat", ChannelId = "metve-prime", Kind = InteractionKind.Chat, Prompt = "Live nostalgia wall", ResponseCount = 39, Leaderboard = "Pinned messages active", Moderated = true, StartedUtc = snapshot.SimulatedUtc.AddMinutes(-25) }
            });
        }

        private static void SeedSmsAndTitler(AppSnapshot snapshot)
        {
            snapshot.SmsInbox.AddRange(new[]
            {
                new SmsMessage { Id = "sms-001", ChannelId = "metve-prime", SenderName = "Lina", SenderNumber = "+201001001", MessageText = "Good evening MeTVe! Please say hello to everyone watching in Cairo.", Kind = SmsMessageKind.Greeting, ReceivedUtc = snapshot.SimulatedUtc.AddMinutes(-18), Approved = true, UsedOnAir = false, Priority = true },
                new SmsMessage { Id = "sms-002", ChannelId = "creatorx-live", SenderName = "Omar", SenderNumber = "+201001002", MessageText = "Love meter for Sara and Adam tonight please!", Kind = SmsMessageKind.Dedication, ReceivedUtc = snapshot.SimulatedUtc.AddMinutes(-15), Approved = true, UsedOnAir = false, Priority = false },
                new SmsMessage { Id = "sms-003", ChannelId = "creatorx-live", SenderName = "Nova", SenderNumber = "+201001003", MessageText = "Chat: Team blue is winning the challenge tonight!", Kind = SmsMessageKind.Chat, ReceivedUtc = snapshot.SimulatedUtc.AddMinutes(-9), Approved = true, UsedOnAir = false, Priority = false },
                new SmsMessage { Id = "sms-004", ChannelId = "campus24", SenderName = "Hani", SenderNumber = "+201001004", MessageText = "Vote audio for the next workshop.", Kind = SmsMessageKind.PollVote, VoteOptionId = "poll-campus-audio", ReceivedUtc = snapshot.SimulatedUtc.AddMinutes(-7), Approved = true, UsedOnAir = true, Priority = false },
                new SmsMessage { Id = "sms-005", ChannelId = "creatorx-live", SenderName = "Mia", SenderNumber = "+201001005", MessageText = "Friends meter for Nia and Ken!", Kind = SmsMessageKind.Dedication, ReceivedUtc = snapshot.SimulatedUtc.AddMinutes(-5), Approved = true, UsedOnAir = false, Priority = false },
                new SmsMessage { Id = "sms-006", ChannelId = "metve-prime", SenderName = "Rami", SenderNumber = "+201001006", MessageText = "Can you roll the nostalgia chat crawl again?", Kind = SmsMessageKind.Chat, ReceivedUtc = snapshot.SimulatedUtc.AddMinutes(-2), Approved = true, UsedOnAir = false, Priority = false }
            });

            snapshot.PollSessions.Add(new SmsPollSession
            {
                Id = "poll-campus",
                ChannelId = "campus24",
                Title = "Campus Poll",
                Prompt = "Election-style SMS poll: Which workshop should air next week?",
                IsElectionStyle = true,
                Active = true,
                ShowChartOverlay = true,
                StartedUtc = snapshot.SimulatedUtc.AddMinutes(-40),
                EndsUtc = snapshot.SimulatedUtc.AddHours(2),
                Options = new List<SmsPollOption>
                {
                    new SmsPollOption { Id = "poll-campus-design", Caption = "Design", Votes = 54, ColorName = "SkyBlue" },
                    new SmsPollOption { Id = "poll-campus-audio", Caption = "Audio", Votes = 39, ColorName = "Gold" },
                    new SmsPollOption { Id = "poll-campus-graphics", Caption = "Graphics", Votes = 29, ColorName = "LightGreen" }
                }
            });

            snapshot.PollSessions.Add(new SmsPollSession
            {
                Id = "poll-creatorx",
                ChannelId = "creatorx-live",
                Title = "Creator Challenge Poll",
                Prompt = "SMS vote: Which creator should host the midnight block?",
                IsElectionStyle = true,
                Active = true,
                ShowChartOverlay = false,
                StartedUtc = snapshot.SimulatedUtc.AddMinutes(-22),
                EndsUtc = snapshot.SimulatedUtc.AddHours(1),
                Options = new List<SmsPollOption>
                {
                    new SmsPollOption { Id = "poll-creatorx-nia", Caption = "Nia", Votes = 68, ColorName = "HotPink" },
                    new SmsPollOption { Id = "poll-creatorx-ken", Caption = "Ken", Votes = 61, ColorName = "Orange" },
                    new SmsPollOption { Id = "poll-creatorx-nova", Caption = "Nova", Votes = 74, ColorName = "MediumTurquoise" }
                }
            });

            snapshot.ViewerMeters.AddRange(new[]
            {
                new ViewerMeter { Id = "meter-love", ChannelId = "creatorx-live", Kind = MeterKind.Love, Name = "Love Meter", LeftLabel = "Sara", RightLabel = "Adam", LeftScore = 72, RightScore = 28, Active = true, UpdatedUtc = snapshot.SimulatedUtc.AddMinutes(-3) },
                new ViewerMeter { Id = "meter-friends", ChannelId = "creatorx-live", Kind = MeterKind.Friends, Name = "Friends Meter", LeftLabel = "Nia", RightLabel = "Ken", LeftScore = 46, RightScore = 54, Active = true, UpdatedUtc = snapshot.SimulatedUtc.AddMinutes(-2) }
            });

            snapshot.TitleTemplates.AddRange(new[]
            {
                new TitleTemplate { Id = "tpl-lower", Name = "MeTVe Lower Third", Category = "General", Mode = "Manual or schedule", Permanent = false, ExampleHeadline = "Guest Name", ExampleSubHeadline = "Topic or segment" },
                new TitleTemplate { Id = "tpl-sms", Name = "SMS Greeting Banner", Category = "SMS", Mode = "Automatic from GSM inbox", Permanent = false, ExampleHeadline = "SMS Greeting", ExampleSubHeadline = "Viewer message on air" },
                new TitleTemplate { Id = "tpl-poll", Name = "Election Poll Chart", Category = "Poll", Mode = "Automatic and manual", Permanent = false, ExampleHeadline = "Live poll", ExampleSubHeadline = "Votes updating on screen" },
                new TitleTemplate { Id = "tpl-now-next", Name = "Now and Coming Next", Category = "Schedule", Mode = "Automatic", Permanent = true, ExampleHeadline = "Now", ExampleSubHeadline = "Coming next" },
                new TitleTemplate { Id = "tpl-music", Name = "Music Auto Title", Category = "Music", Mode = "Automatic", Permanent = true, ExampleHeadline = "Current song", ExampleSubHeadline = "Next song" },
                new TitleTemplate { Id = "tpl-weather", Name = "Weather Forecast Title", Category = "Weather", Mode = "Auto extraction", Permanent = false, ExampleHeadline = "Weather Forecast", ExampleSubHeadline = "210000+ city database simulation" }
            });

            snapshot.TitleEvents.AddRange(new[]
            {
                new TitleEvent { Id = "title-now-next-prime", ChannelId = "metve-prime", TemplateId = "tpl-now-next", Headline = "Now: Morning Satellite Wake-Up", SubHeadline = "Coming Next: Crystal Station Ident Pack", CrawlText = "ForAir-16 traffic sync healthy", Source = "Automation", Active = true, Permanent = true, ActivatedUtc = snapshot.SimulatedUtc.AddMinutes(-20), EndUtc = snapshot.SimulatedUtc.AddDays(30) },
                new TitleEvent { Id = "title-sms-live", ChannelId = "creatorx-live", TemplateId = "tpl-sms", Headline = "SMS Greeting", SubHeadline = "Omar: Love meter for Sara and Adam tonight please!", CrawlText = "SMS Chat and Poll overlays armed", Source = "GSM Inbox", Active = true, Permanent = false, ActivatedUtc = snapshot.SimulatedUtc.AddMinutes(-4), EndUtc = snapshot.SimulatedUtc.AddMinutes(2) },
                new TitleEvent { Id = "title-weather-campus", ChannelId = "campus24", TemplateId = "tpl-weather", Headline = "Weather Forecast", SubHeadline = "Cairo 24 C | Alexandria 21 C | Giza 23 C", CrawlText = "Weather extraction simulation active", Source = "Weather Feed", Active = false, Permanent = false, ActivatedUtc = snapshot.SimulatedUtc.AddMinutes(-30), EndUtc = snapshot.SimulatedUtc.AddMinutes(-10) }
            });
        }

        private static void SeedAutomation(AppSnapshot snapshot)
        {
            snapshot.AutomationProfiles.AddRange(new[]
            {
                new AutomationProfile { ChannelId = "metve-prime", TrafficSystem = "ForAir-16", PlayoutSystem = "MeTVe TELE", AutoSyncEnabled = true, EmailWarnings = true, SilenceDetection = true, RedundancyEnabled = true, FileManagerEnabled = true, LoggerEnabled = true, LastPlaylistSyncUtc = snapshot.SimulatedUtc.AddMinutes(-6), LastCommercialSyncUtc = snapshot.SimulatedUtc.AddMinutes(-4), LastHealthCheckUtc = snapshot.SimulatedUtc.AddSeconds(-40), Notes = "24/7 main channel with auto SMS greetings, logger, file manager and redundancy." },
                new AutomationProfile { ChannelId = "retrovision", TrafficSystem = "ForAir-16", PlayoutSystem = "MeTVe TELE", AutoSyncEnabled = true, EmailWarnings = true, SilenceDetection = true, RedundancyEnabled = false, FileManagerEnabled = true, LoggerEnabled = true, LastPlaylistSyncUtc = snapshot.SimulatedUtc.AddMinutes(-8), LastCommercialSyncUtc = snapshot.SimulatedUtc.AddMinutes(-5), LastHealthCheckUtc = snapshot.SimulatedUtc.AddMinutes(-1), Notes = "Archive workflow with Dimmy-file style placeholder planning." },
                new AutomationProfile { ChannelId = "campus24", TrafficSystem = "ForAir-16", PlayoutSystem = "MeTVe TELE", AutoSyncEnabled = true, EmailWarnings = true, SilenceDetection = true, RedundancyEnabled = true, FileManagerEnabled = true, LoggerEnabled = true, LastPlaylistSyncUtc = snapshot.SimulatedUtc.AddMinutes(-5), LastCommercialSyncUtc = snapshot.SimulatedUtc.AddMinutes(-2), LastHealthCheckUtc = snapshot.SimulatedUtc.AddSeconds(-25), Notes = "Education channel with election-style SMS poll and logger capture." },
                new AutomationProfile { ChannelId = "creatorx-live", TrafficSystem = "ForAir-16", PlayoutSystem = "MeTVe TELE", AutoSyncEnabled = true, EmailWarnings = true, SilenceDetection = true, RedundancyEnabled = true, FileManagerEnabled = true, LoggerEnabled = true, LastPlaylistSyncUtc = snapshot.SimulatedUtc.AddMinutes(-3), LastCommercialSyncUtc = snapshot.SimulatedUtc.AddMinutes(-1), LastHealthCheckUtc = snapshot.SimulatedUtc.AddSeconds(-12), Notes = "Interactive live channel with GSM titling, polls, Love Meter and Friends Meter." }
            });

            snapshot.PublishedSchedules.AddRange(new[]
            {
                new PublishedScheduleItem { ChannelId = "metve-prime", PublishedUtc = snapshot.SimulatedUtc.AddMinutes(-6), PublicPath = "https://metve.local/schedule/metve-prime", Status = "Published", DayLabel = snapshot.SimulatedUtc.ToString("dddd"), NowLine = "Morning Satellite Wake-Up", NextLine = "Crystal Station Ident Pack", Summary = "Public schedule and now/next cards are live." },
                new PublishedScheduleItem { ChannelId = "retrovision", PublishedUtc = snapshot.SimulatedUtc.AddMinutes(-8), PublicPath = "https://metve.local/schedule/retrovision", Status = "Published", DayLabel = snapshot.SimulatedUtc.ToString("dddd"), NowLine = "Archive Capsule 2004", NextLine = "Crystal Station Ident Pack", Summary = "Online schedule mirrors the archive playlist." },
                new PublishedScheduleItem { ChannelId = "campus24", PublishedUtc = snapshot.SimulatedUtc.AddMinutes(-5), PublicPath = "https://metve.local/schedule/campus24", Status = "Published", DayLabel = snapshot.SimulatedUtc.ToString("dddd"), NowLine = "Campus Lecture: Design Systems", NextLine = "Weekend Promo Carousel", Summary = "Online schedule with poll blocks and live windows." },
                new PublishedScheduleItem { ChannelId = "creatorx-live", PublishedUtc = snapshot.SimulatedUtc.AddMinutes(-3), PublicPath = "https://metve.local/schedule/creatorx-live", Status = "Published", DayLabel = snapshot.SimulatedUtc.ToString("dddd"), NowLine = "Live Studio Window", NextLine = "SMS Trivia Interstitial", Summary = "Public now/next and social voting cards are live." }
            });
        }

        private static void SeedMusicAutomation(AppSnapshot snapshot)
        {
            snapshot.Songs.AddRange(new[]
            {
                new SongItem { Id = "song-001", ChannelId = "creatorx-live", Title = "City Lights", Artist = "Nova Lane", FilmName = "Midnight Mix", SongNumber = 1, Votes = 84, FilePath = @"D:\Media\Songs\city-lights.avi", SnapshotPath = @"D:\Media\Songs\Shots\city-lights.jpg", SourceFormat = "AVI", DurationSeconds = 245, Enabled = true, Online = true, IsMusicVideo = true, HasSubtitles = true, SubtitleLanguages = "English, Arabic", LastPlayedUtc = snapshot.SimulatedUtc.AddMinutes(-90) },
                new SongItem { Id = "song-002", ChannelId = "creatorx-live", Title = "Ocean Drive", Artist = "Ken Atlas", FilmName = "Summer Beats", SongNumber = 2, Votes = 91, FilePath = @"D:\Media\Songs\ocean-drive.mpg", SnapshotPath = @"D:\Media\Songs\Shots\ocean-drive.jpg", SourceFormat = "MPEG2", DurationSeconds = 230, Enabled = true, Online = true, IsMusicVideo = true, HasSubtitles = false, SubtitleLanguages = string.Empty, LastPlayedUtc = snapshot.SimulatedUtc.AddMinutes(-66) },
                new SongItem { Id = "song-003", ChannelId = "creatorx-live", Title = "Golden Echo", Artist = "Lina R", FilmName = "Retro Vision", SongNumber = 3, Votes = 77, FilePath = @"D:\Media\Songs\golden-echo.divx", SnapshotPath = @"D:\Media\Songs\Shots\golden-echo.jpg", SourceFormat = "DivX", DurationSeconds = 255, Enabled = true, Online = true, IsMusicVideo = true, HasSubtitles = true, SubtitleLanguages = "English", LastPlayedUtc = snapshot.SimulatedUtc.AddMinutes(-40) },
                new SongItem { Id = "song-004", ChannelId = "creatorx-live", Title = "Northern Hearts", Artist = "Mia Star", FilmName = "Skyline", SongNumber = 4, Votes = 97, FilePath = @"D:\Media\Songs\northern-hearts.wmv", SnapshotPath = @"D:\Media\Songs\Shots\northern-hearts.jpg", SourceFormat = "WMV", DurationSeconds = 260, Enabled = true, Online = true, IsMusicVideo = true, HasSubtitles = true, SubtitleLanguages = "English, Spanish", LastPlayedUtc = snapshot.SimulatedUtc.AddMinutes(-18) },
                new SongItem { Id = "song-005", ChannelId = "metve-prime", Title = "Satellite Theme", Artist = "MeTVe Orchestra", FilmName = "Network IDs", SongNumber = 1, Votes = 45, FilePath = @"D:\Media\Songs\sat-theme.asf", SnapshotPath = @"D:\Media\Songs\Shots\sat-theme.jpg", SourceFormat = "ASF", DurationSeconds = 120, Enabled = true, Online = true, IsMusicVideo = false, HasSubtitles = true, SubtitleLanguages = "English", LastPlayedUtc = snapshot.SimulatedUtc.AddHours(-3) }
            });

            snapshot.SpotAds.AddRange(new[]
            {
                new SpotAdItem { Id = "spot-001", ChannelId = "creatorx-live", Name = "AquaTel Spot", FilePath = @"D:\Media\Ads\aquatel-30s.vob", DurationSeconds = 30, Enabled = true, Online = true, PlayMode = "Between songs", Options = "Use after each second song" },
                new SpotAdItem { Id = "spot-002", ChannelId = "creatorx-live", Name = "RetroMart Spot", FilePath = @"D:\Media\Ads\retromart-20s.dat", DurationSeconds = 20, Enabled = true, Online = true, PlayMode = "Between songs", Options = "Alternate with sponsor reel" },
                new SpotAdItem { Id = "spot-003", ChannelId = "metve-prime", Name = "Campus Cloud Spot", FilePath = @"D:\Media\Ads\campuscloud-25s.m2v", DurationSeconds = 25, Enabled = true, Online = true, PlayMode = "Scheduled", Options = "Prime break only" }
            });

            snapshot.BannerAds.AddRange(new[]
            {
                new BannerAdItem { Id = "banner-001", ChannelId = "creatorx-live", Name = "Sponsor Banner 1", Sponsor = "AquaTel", FilePath = @"D:\Media\Banners\aquatel.gif", ImageFormat = "GIF", TransitionName = "Effect 034", Enabled = true, Online = true, LastShownUtc = snapshot.SimulatedUtc.AddMinutes(-2) },
                new BannerAdItem { Id = "banner-002", ChannelId = "creatorx-live", Name = "Sponsor Banner 2", Sponsor = "RetroMart", FilePath = @"D:\Media\Banners\retromart.jpg", ImageFormat = "JPEG", TransitionName = "Effect 102", Enabled = true, Online = true, LastShownUtc = snapshot.SimulatedUtc.AddMinutes(-1) },
                new BannerAdItem { Id = "banner-003", ChannelId = "metve-prime", Name = "Prime Offer Banner", Sponsor = "Campus Cloud", FilePath = @"D:\Media\Banners\campus.bmp", ImageFormat = "BMP", TransitionName = "Effect 087", Enabled = true, Online = true, LastShownUtc = snapshot.SimulatedUtc.AddMinutes(-4) }
            });

            snapshot.ScrollMessages.AddRange(new[]
            {
                new ScrollMessage { Id = "scroll-001", ChannelId = "creatorx-live", Kind = ScrollContentKind.SongVotes, Line1 = "1. Northern Hearts 97 votes | 2. Ocean Drive 91 votes | 3. City Lights 84 votes", Line2 = "Caller 98765xx345 requested Northern Hearts | Film Skyline | Song #4", FontStyleName = "Tahoma Bold", ColorScheme = "Aqua Gold", ContentSource = "Songs Online", Active = true, Online = true, Speed = 4 },
                new ScrollMessage { Id = "scroll-002", ChannelId = "creatorx-live", Kind = ScrollContentKind.BannerText, Line1 = "Sponsor messages and banner ads rotate online with random transitions", Line2 = "Auto reply SMS includes sponsor line and reply code", FontStyleName = "Tahoma", ColorScheme = "White Cyan", ContentSource = "Banner Online", Active = true, Online = true, Speed = 3 },
                new ScrollMessage { Id = "scroll-003", ChannelId = "metve-prime", Kind = ScrollContentKind.FilmInfo, Line1 = "FilmName: Midnight Mix | SongNumber 1 | Votes 84", Line2 = "Smooth scrolling text online and on-air", FontStyleName = "Tahoma", ColorScheme = "Blue Silver", ContentSource = "Prime Scroll", Active = true, Online = true, Speed = 2 }
            });

            snapshot.SnapshotGrabs.AddRange(new[]
            {
                new SnapshotGrab { Id = "ssg-001", ChannelId = "creatorx-live", SongId = "song-001", AssetId = "asset-live", Title = "City Lights Auto Grab", ImagePath = @"D:\Media\Songs\Shots\city-lights.jpg", AutoGrab = true, CapturedUtc = snapshot.SimulatedUtc.AddMinutes(-65) },
                new SnapshotGrab { Id = "ssg-002", ChannelId = "creatorx-live", SongId = "song-004", AssetId = "asset-live", Title = "Northern Hearts Manual Grab", ImagePath = @"D:\Media\Songs\Shots\northern-hearts.jpg", AutoGrab = false, CapturedUtc = snapshot.SimulatedUtc.AddMinutes(-8) }
            });

            snapshot.GsmModems.AddRange(new[]
            {
                new GsmModemStatus { ChannelId = "creatorx-live", DeviceName = "Nokia 1208", NetworkName = "MeTVe GSM", BatteryLevel = 84, SignalLevel = 76, IsConnected = true, SupportsSendReceive = true, AutoReplyEnabled = true, AutoReplyText = "Thanks for your SMS. Sponsored by AquaTel and RetroMart.", LastSmsUtc = snapshot.SimulatedUtc.AddMinutes(-2) },
                new GsmModemStatus { ChannelId = "metve-prime", DeviceName = "Nokia 1100", NetworkName = "MeTVe GSM", BatteryLevel = 71, SignalLevel = 82, IsConnected = true, SupportsSendReceive = true, AutoReplyEnabled = true, AutoReplyText = "Thank you for watching MeTVe Prime. Sponsored by Campus Cloud.", LastSmsUtc = snapshot.SimulatedUtc.AddMinutes(-4) }
            });

            snapshot.OutputProfiles.AddRange(new[]
            {
                new OutputProfile { ChannelId = "creatorx-live", PreferredGpu = "nVidia 8600/9600 Compatibility", PlaybackEngine = "Windows Media Player SDK", ZoomMode = "ZOOM", Resolution = "1024x768", ColorDepth = 32, PreviewEnabled = true, AutoNvidiaTuning = true, ClockPosition = "Top Left", LogoPosition = "Top Right", GraphPosition = "Upper Right", Notes = "TV preview active from main software." },
                new OutputProfile { ChannelId = "metve-prime", PreferredGpu = "nVidia 8/9 Series Compatibility", PlaybackEngine = "Windows Media Player SDK", ZoomMode = "ZOOM", Resolution = "1024x768", ColorDepth = 32, PreviewEnabled = true, AutoNvidiaTuning = true, ClockPosition = "Top Left", LogoPosition = "Top Right", GraphPosition = "Bottom Right", Notes = "Legacy SD/HD output layout." }
            });
        }

        private static void SeedStreaming(AppSnapshot snapshot)
        {
            snapshot.IptvInputs.AddRange(new[]
            {
                new IptvInputProfile { Id = "iptv-prime-1", ChannelId = "metve-prime", Name = "Prime IPTV News Line", Protocol = "UDP", StreamUrl = "udp://239.10.1.10:5000", Format = "MPEG-TS", LatencyMode = "Low latency", AutoReconnect = true, Online = true, HealthStatus = "Locked", LastCheckedUtc = snapshot.SimulatedUtc.AddSeconds(-20), Notes = "Satellite/IP handoff for breaking coverage." },
                new IptvInputProfile { Id = "iptv-retro-1", ChannelId = "retrovision", Name = "Retro Archive IPTV Return", Protocol = "HTTP", StreamUrl = "http://streams.metve.local/retrovision/archive-return.wmv", Format = "WMV", LatencyMode = "Normal", AutoReconnect = true, Online = true, HealthStatus = "Stable", LastCheckedUtc = snapshot.SimulatedUtc.AddSeconds(-35), Notes = "Legacy IPTV feed for archive marathons." },
                new IptvInputProfile { Id = "iptv-campus-1", ChannelId = "campus24", Name = "Campus Event IPTV Input", Protocol = "RTSP", StreamUrl = "rtsp://streams.metve.local/campus24/townhall", Format = "H264", LatencyMode = "Ultra low latency", AutoReconnect = true, Online = true, HealthStatus = "Connected", LastCheckedUtc = snapshot.SimulatedUtc.AddSeconds(-18), Notes = "Lecture hall and mobile classroom ingest." },
                new IptvInputProfile { Id = "iptv-creatorx-1", ChannelId = "creatorx-live", Name = "CreatorX Live IPTV Studio", Protocol = "MMS", StreamUrl = "mms://streams.metve.local/creatorx-live/studio", Format = "WMV", LatencyMode = "Ultra low latency", AutoReconnect = true, Online = true, HealthStatus = "On air", LastCheckedUtc = snapshot.SimulatedUtc.AddSeconds(-12), Notes = "Primary IPTV studio feed for interactive shows." }
            });

            snapshot.LiveStreamOutputs.AddRange(new[]
            {
                new LiveStreamOutputProfile { Id = "stream-prime-1", ChannelId = "metve-prime", Name = "Prime HLS Packager", Destination = "Embedded Web Player", Protocol = "HLS", PublishUrl = "https://live.metve.local/metve-prime/index.m3u8", BitrateProfile = "1080p/720p/480p", Active = true, AutoStart = true, HealthStatus = "Healthy", ViewerCount = 186, DroppedFrames = 0, LastStartedUtc = snapshot.SimulatedUtc.AddHours(-3), Notes = "Primary IPTV/web distribution path." },
                new LiveStreamOutputProfile { Id = "stream-retro-1", ChannelId = "retrovision", Name = "Retro VidLii Relay", Destination = "VidLii", Protocol = "RTMP", PublishUrl = "rtmp://live.vidlii.example/app/retrovision", BitrateProfile = "720p/480p", Active = false, AutoStart = false, HealthStatus = "Standby", ViewerCount = 0, DroppedFrames = 0, LastStartedUtc = snapshot.SimulatedUtc.AddHours(-8), Notes = "Community simulcast relay." },
                new LiveStreamOutputProfile { Id = "stream-campus-1", ChannelId = "campus24", Name = "Campus WebRTC Room", Destination = "Classroom Portal", Protocol = "WebRTC", PublishUrl = "https://classroom.metve.local/live/campus24", BitrateProfile = "720p low latency", Active = true, AutoStart = true, HealthStatus = "Healthy", ViewerCount = 92, DroppedFrames = 1, LastStartedUtc = snapshot.SimulatedUtc.AddHours(-1), Notes = "Interactive lecture delivery with chat." },
                new LiveStreamOutputProfile { Id = "stream-creatorx-1", ChannelId = "creatorx-live", Name = "CreatorX Simulcast", Destination = "YouTube + Embedded", Protocol = "RTMP", PublishUrl = "rtmp://live.metve.local/app/creatorx-main", BitrateProfile = "1080p/720p adaptive", Active = true, AutoStart = true, HealthStatus = "Healthy", ViewerCount = 412, DroppedFrames = 2, LastStartedUtc = snapshot.SimulatedUtc.AddHours(-2), Notes = "Primary monetized live stream output." },
                new LiveStreamOutputProfile { Id = "stream-creatorx-2", ChannelId = "creatorx-live", Name = "CreatorX Backup HLS", Destination = "Backup Player", Protocol = "HLS", PublishUrl = "https://backup.metve.local/creatorx-live/index.m3u8", BitrateProfile = "720p/480p", Active = true, AutoStart = true, HealthStatus = "Healthy", ViewerCount = 128, DroppedFrames = 0, LastStartedUtc = snapshot.SimulatedUtc.AddHours(-2), Notes = "Backup CDN output for IPTV and mobile." }
            });
        }

        private static void SeedPersonalTv(AppSnapshot snapshot)
        {
            snapshot.PersonalTvProfiles.AddRange(new[]
            {
                new PersonalTvProfile { ChannelId = "metve-prime", LibraryChannelId = "metve-prime", ExperienceName = "MeTVe Prime Personal TV", FavoriteCategories = "Show,Promo,Archive", IncludeSharedAssets = true, ShuffleLibrary = false, ClassicTvMode = true, OpenSourceEdition = true, ScheduleWindowHours = 24, DeviceFocus = "Desktop + Smart TV", EpgPath = "https://metve.local/epg/metve-prime.xml", LastCuratedUtc = snapshot.SimulatedUtc.AddMinutes(-35), Summary = "A polished open-channel live TV lane built from flagship shows, promos, and archive capsules." },
                new PersonalTvProfile { ChannelId = "retrovision", LibraryChannelId = "retrovision", ExperienceName = "RetroVision Personal TV", FavoriteCategories = "Archive,Games,Promo", IncludeSharedAssets = true, ShuffleLibrary = true, ClassicTvMode = true, OpenSourceEdition = true, ScheduleWindowHours = 24, DeviceFocus = "Web + Tablet", EpgPath = "https://metve.local/epg/retrovision.xml", LastCuratedUtc = snapshot.SimulatedUtc.AddMinutes(-42), Summary = "Rediscover restored classics with a shuffle-forward retro guide and lightweight streaming endpoints." },
                new PersonalTvProfile { ChannelId = "campus24", LibraryChannelId = "campus24", ExperienceName = "Campus24 Personal TV", FavoriteCategories = "Education,Live,Promo", IncludeSharedAssets = true, ShuffleLibrary = false, ClassicTvMode = true, OpenSourceEdition = true, ScheduleWindowHours = 24, DeviceFocus = "Mobile + Classroom", EpgPath = "https://metve.local/epg/campus24.xml", LastCuratedUtc = snapshot.SimulatedUtc.AddMinutes(-28), Summary = "Educational programming curated for live sessions, classroom viewing, and all-device access." },
                new PersonalTvProfile { ChannelId = "creatorx-live", LibraryChannelId = "creatorx-live", ExperienceName = "CreatorX Personal TV", FavoriteCategories = "Interactive,Music,Promo,Live", IncludeSharedAssets = true, ShuffleLibrary = true, ClassicTvMode = true, OpenSourceEdition = true, ScheduleWindowHours = 24, DeviceFocus = "Mobile + Web", EpgPath = "https://metve.local/epg/creatorx-live.xml", LastCuratedUtc = snapshot.SimulatedUtc.AddMinutes(-18), Summary = "An interactive personal live TV flow with music, viewer overlays, and multi-device streaming." }
            });
        }

        private static void SeedPlatformServices(AppSnapshot snapshot)
        {
            snapshot.HardwareTranscodingProfiles.AddRange(new[]
            {
                new HardwareTranscodingProfile { ChannelId = "metve-prime", EngineName = "MeTVe Stream Accelerator", DeviceName = "NVIDIA Quadro P2000", AccelerationApi = "NVENC/NVDEC", InputFormats = "MP4, TS, MPEG2, MKV", OutputProfiles = "4K/1080p/720p HLS + IPTV", Active = true, CpuUsage = 26, GpuUsage = 58, LatencyMs = 140, Notes = "Primary multi-bitrate hardware transcoding lane for flagship delivery." },
                new HardwareTranscodingProfile { ChannelId = "retrovision", EngineName = "MeTVe Stream Accelerator", DeviceName = "Intel Quick Sync HD 630", AccelerationApi = "Intel Quick Sync", InputFormats = "AVI, DivX, MPEG2, VOB", OutputProfiles = "1080p/720p archive IPTV", Active = true, CpuUsage = 32, GpuUsage = 44, LatencyMs = 180, Notes = "Legacy archive library transcoding with low overhead." },
                new HardwareTranscodingProfile { ChannelId = "campus24", EngineName = "MeTVe Stream Accelerator", DeviceName = "Intel Iris Classroom Node", AccelerationApi = "Intel Quick Sync", InputFormats = "MP4, WMV, RTSP, TS", OutputProfiles = "720p WebRTC + HLS classroom", Active = true, CpuUsage = 28, GpuUsage = 37, LatencyMs = 120, Notes = "Low-latency classroom delivery with hardware acceleration." },
                new HardwareTranscodingProfile { ChannelId = "creatorx-live", EngineName = "MeTVe Stream Accelerator", DeviceName = "NVIDIA RTX Studio", AccelerationApi = "NVENC low-latency", InputFormats = "AVI, MPEG2, WMV, live TS", OutputProfiles = "1080p/720p adaptive RTMP + HLS + WebRTC", Active = true, CpuUsage = 24, GpuUsage = 63, LatencyMs = 96, Notes = "High-performance creator streaming path with overlay-safe encoding." }
            });

            snapshot.MediaServerConnections.AddRange(new[]
            {
                new MediaServerConnection { Id = "server-plex-shared", ChannelScope = "shared", Name = "MeTVe Plex Vault", Platform = "Plex", BaseUrl = "http://plex.metve.local:32400", LibraryName = "Open TV Library", AuthMode = "Token", Reachable = true, SyncStatus = "Synced", SyncedItems = 482, LastSyncUtc = snapshot.SimulatedUtc.AddMinutes(-14), Notes = "Shared long-form library for custom channel builds and playlist expansion." },
                new MediaServerConnection { Id = "server-jellyfin-retro", ChannelScope = "retrovision", Name = "RetroVision Jellyfin", Platform = "Jellyfin", BaseUrl = "http://jellyfin.metve.local:8096", LibraryName = "Retro Restorations", AuthMode = "API Key", Reachable = true, SyncStatus = "Healthy", SyncedItems = 214, LastSyncUtc = snapshot.SimulatedUtc.AddMinutes(-11), Notes = "Classic series and archive cartoons synchronized for RetroVision." },
                new MediaServerConnection { Id = "server-emby-campus", ChannelScope = "campus24", Name = "Campus24 Emby", Platform = "Emby", BaseUrl = "http://emby.metve.local:8097", LibraryName = "Lecture Capture", AuthMode = "User Login", Reachable = true, SyncStatus = "Indexed", SyncedItems = 168, LastSyncUtc = snapshot.SimulatedUtc.AddMinutes(-8), Notes = "Lecture capture and subtitle-ready educational media." },
                new MediaServerConnection { Id = "server-plex-creatorx", ChannelScope = "creatorx-live", Name = "CreatorX Plex Bridge", Platform = "Plex", BaseUrl = "http://creatorx.metve.local:32400", LibraryName = "Music Videos", AuthMode = "Token", Reachable = true, SyncStatus = "Streaming", SyncedItems = 96, LastSyncUtc = snapshot.SimulatedUtc.AddMinutes(-4), Notes = "Music video and subtitle assets kept in sync for the jukebox workflow." },
                new MediaServerConnection { Id = "server-dlna-prime", ChannelScope = "metve-prime", Name = "Prime DLNA Mirror", Platform = "DLNA", BaseUrl = "udp://239.14.10.4:1900", LibraryName = "Channel Mirror", AuthMode = "LAN Discovery", Reachable = true, SyncStatus = "Mirror ready", SyncedItems = 54, LastSyncUtc = snapshot.SimulatedUtc.AddMinutes(-6), Notes = "Additional media-server style bridge for IPTV and home-device playback." }
            });
        }

        private static void SeedTeleAutomation(AppSnapshot snapshot)
        {
            foreach (var item in snapshot.Schedule)
            {
                MediaAsset asset = snapshot.Assets.FirstOrDefault(a => a.Id == item.AssetId);

                if (item.FixedStart)
                {
                    item.TriggerMode = "Fixed Time";
                    item.TriggerBinding = item.StartUtc.ToLocalTime().ToString("HH:mm:ss");
                }
                else if (item.Kind == ScheduleKind.Live)
                {
                    item.TriggerMode = "Manual / GPI / Hot Key";
                    item.TriggerBinding = "F9 / GPI-1";
                }
                else
                {
                    item.TriggerMode = "End of Previous";
                    item.TriggerBinding = "Auto follow";
                }

                item.SourceType = "Clip";
                if (asset != null)
                {
                    if (asset.Kind == MediaKind.Audio)
                    {
                        item.SourceType = "Audio Clip";
                    }
                    else if (asset.Kind == MediaKind.Game || string.Equals(asset.Format, "SWF", StringComparison.OrdinalIgnoreCase))
                    {
                        item.SourceType = "Flash / Interactive";
                    }
                    else if (asset.IsExternal)
                    {
                        item.SourceType = "External Stream";
                    }
                    else if (asset.Kind == MediaKind.Archive)
                    {
                        item.SourceType = "Archive Clip";
                    }
                }

                if (item.Kind == ScheduleKind.Live)
                {
                    item.ClipColor = "Crimson";
                }
                else if (item.Kind == ScheduleKind.Ad)
                {
                    item.ClipColor = "Amber";
                }
                else if (item.Kind == ScheduleKind.Override)
                {
                    item.ClipColor = "Red";
                }
                else if (item.Kind == ScheduleKind.Filler)
                {
                    item.ClipColor = "Blue";
                }
                else
                {
                    item.ClipColor = "Aqua";
                }

                item.CyclicPlayback = item.LoopUntilFilled || item.Kind == ScheduleKind.Filler || (asset != null && (asset.Kind == MediaKind.Bumper || asset.Kind == MediaKind.Game));
                item.VoteDriven = item.ChannelId == "creatorx-live" && item.Title.IndexOf("Music", StringComparison.OrdinalIgnoreCase) >= 0;
                item.Verified = asset == null || !asset.IsExternal;
                item.SubstituteAssetId = item.Kind == ScheduleKind.Live ? "asset-news" : "asset-filler";
                item.AudioTrack = asset != null && asset.Kind == MediaKind.Audio ? "Stereo Master" : (item.ChannelId == "retrovision" ? "Track 1" : "Stereo");

                if (asset != null && (asset.Kind == MediaKind.Archive || asset.IsExternal || asset.Category == "Education"))
                {
                    item.SubtitlePath = @"D:\Media\Subtitles\" + item.AssetId + ".srt";
                }
                else
                {
                    item.SubtitlePath = string.Empty;
                }

                if (item.Kind == ScheduleKind.Live)
                {
                    item.EditProfile = "Straight splice | proc amp safe | ducking";
                    item.SecondaryEventProfile = "Logo + lower third + clocks + PIP";
                }
                else if (item.Kind == ScheduleKind.Ad)
                {
                    item.EditProfile = "Commercial safe | full level audio";
                    item.SecondaryEventProfile = "Sponsor bug + campaign counter";
                }
                else if (item.Kind == ScheduleKind.Filler)
                {
                    item.EditProfile = "Loop safe | auto fill";
                    item.SecondaryEventProfile = "Clock + logo";
                }
                else
                {
                    item.EditProfile = "Trim + splice + color safe";
                    item.SecondaryEventProfile = "Now/Next + logo + crawl";
                }

                if (asset != null && asset.Kind == MediaKind.Game)
                {
                    item.Notes = item.Notes + " | Flash/interactive wrapper ready for manual studio execution.";
                }
                else if (asset != null && asset.IsExternal)
                {
                    item.Notes = item.Notes + " | External import monitored with automatic substitution if unavailable.";
                }
                else if (item.Kind == ScheduleKind.Live)
                {
                    item.Notes = item.Notes + " | Live trigger supports GPI hot keys and mixed-mode studio switching.";
                }
            }

            snapshot.RssFeeds.AddRange(new[]
            {
                new RssFeedProfile { Id = "rss-prime-news", ChannelId = "metve-prime", Name = "Prime News RSS", FeedUrl = "https://feeds.metve.local/prime/news.xml", BlockName = "Breaking News Block", Active = true, UpdateIntervalSeconds = 55, LastUpdateUtc = snapshot.SimulatedUtc.AddSeconds(-44), LatestHeadline = "Breaking News Block: studio rundown updated", StoryCount = 6, OutputMode = "Automatic block + lower third" },
                new RssFeedProfile { Id = "rss-prime-weather", ChannelId = "metve-prime", Name = "Prime Weather RSS", FeedUrl = "https://feeds.metve.local/prime/weather.xml", BlockName = "Weather Forecast", Active = true, UpdateIntervalSeconds = 90, LastUpdateUtc = snapshot.SimulatedUtc.AddSeconds(-38), LatestHeadline = "Weather Forecast: 210000+ city template package online", StoryCount = 4, OutputMode = "Clock + crawl + lower third" },
                new RssFeedProfile { Id = "rss-retro-archive", ChannelId = "retrovision", Name = "Retro Archive Wire", FeedUrl = "https://feeds.metve.local/retro/archive.xml", BlockName = "Archive Headlines", Active = true, UpdateIntervalSeconds = 120, LastUpdateUtc = snapshot.SimulatedUtc.AddSeconds(-82), LatestHeadline = "Archive Headlines: restoration schedule refreshed", StoryCount = 3, OutputMode = "Roll + static graphic" },
                new RssFeedProfile { Id = "rss-campus-weather", ChannelId = "campus24", Name = "Campus Weather Feed", FeedUrl = "https://feeds.metve.local/campus/weather.xml", BlockName = "Campus Forecast", Active = true, UpdateIntervalSeconds = 75, LastUpdateUtc = snapshot.SimulatedUtc.AddSeconds(-49), LatestHeadline = "Campus Forecast: studio weather board synchronized", StoryCount = 5, OutputMode = "Weather title + temperature" },
                new RssFeedProfile { Id = "rss-creatorx-live", ChannelId = "creatorx-live", Name = "CreatorX Live Feed", FeedUrl = "https://feeds.metve.local/creatorx/live.xml", BlockName = "Community Live Wire", Active = true, UpdateIntervalSeconds = 45, LastUpdateUtc = snapshot.SimulatedUtc.AddSeconds(-22), LatestHeadline = "Community Live Wire: audience vote scale updated", StoryCount = 7, OutputMode = "Live crawl + chart title" }
            });

            var primeMorning = snapshot.Schedule.FirstOrDefault(s => s.ChannelId == "metve-prime" && s.AssetId == "asset-morning");
            var primeUplink = snapshot.Schedule.FirstOrDefault(s => s.ChannelId == "metve-prime" && s.AssetId == "asset-uplink");
            var retroArchive = snapshot.Schedule.FirstOrDefault(s => s.ChannelId == "retrovision" && s.AssetId == "asset-archive");
            var campusLive = snapshot.Schedule.FirstOrDefault(s => s.ChannelId == "campus24" && s.AssetId == "asset-campuslive");
            var creatorLive = snapshot.Schedule.FirstOrDefault(s => s.ChannelId == "creatorx-live" && s.AssetId == "asset-live");
            var creatorMusic = snapshot.Schedule.FirstOrDefault(s => s.ChannelId == "creatorx-live" && s.Title == "VidLii Music Hour");

            snapshot.SecondaryEvents.AddRange(new[]
            {
                new SecondaryEventItem { Id = "se-prime-clock", ChannelId = "metve-prime", ScheduleItemId = primeMorning != null ? primeMorning.Id : string.Empty, Name = "PAL/NTSC Clock Stack", EventType = "Clock + Safe Area", Layer = "Top Left", TriggerMode = "At clip start", Timing = "Frame 0-End", ContentSummary = "Analog clock, digital time and safe-area marks for SD/HD output.", Active = false },
                new SecondaryEventItem { Id = "se-prime-screen", ChannelId = "metve-prime", ScheduleItemId = primeUplink != null ? primeUplink.Id : string.Empty, Name = "DVB-S Control Monitor", EventType = "Screen Cap", Layer = "Soft Edge Box", TriggerMode = "Manual or schedule", Timing = "Frame 120-End", ContentSummary = "Desktop capture of DVB-S frequency, audio/video PID and redundancy monitor.", Active = false },
                new SecondaryEventItem { Id = "se-retro-now-next", ChannelId = "retrovision", ScheduleItemId = retroArchive != null ? retroArchive.Id : string.Empty, Name = "Now & Coming Next", EventType = "Template Title", Layer = "Lower Third", TriggerMode = "At clip start", Timing = "Frame 0-150", ContentSummary = "Static picture now/next title for archive marathons.", Active = false },
                new SecondaryEventItem { Id = "se-campus-weather", ChannelId = "campus24", ScheduleItemId = campusLive != null ? campusLive.Id : string.Empty, Name = "Weather and Temperature", EventType = "Title + Sensor", Layer = "Right Panel", TriggerMode = "Manual / news break", Timing = "Frame 20-End", ContentSummary = "Weather forecast title, temperature reading and live studio notes.", Active = false },
                new SecondaryEventItem { Id = "se-creatorx-pip", ChannelId = "creatorx-live", ScheduleItemId = creatorLive != null ? creatorLive.Id : string.Empty, Name = "Interactive PIP Layout", EventType = "PIP + Titles", Layer = "Multi Box", TriggerMode = "Hot key / GPI", Timing = "Frame 0-End", ContentSummary = "Split screen, live timer, chat title and clip window for studio broadcasts.", Active = false },
                new SecondaryEventItem { Id = "se-creatorx-music", ChannelId = "creatorx-live", ScheduleItemId = creatorMusic != null ? creatorMusic.Id : string.Empty, Name = "Music Vote Crawl", EventType = "Crawl + Logo", Layer = "Bottom", TriggerMode = "At clip start", Timing = "Frame 0-End", ContentSummary = "Double-line crawl with masked caller ID, votes and next-song teaser.", Active = false }
            });

            snapshot.ApplicationHooks.AddRange(new[]
            {
                new ApplicationHook { Id = "app-prime-vb", ChannelId = "metve-prime", Name = "Prime Mixed-Mode Scheduler", Language = "Visual Basic", EntryPoint = @"Scripts\prime-mixed-mode.vb", TriggerScope = "Schedule merge + live assist", Enabled = true, LastRunUtc = snapshot.SimulatedUtc.AddMinutes(-28), Notes = "Built-in mixed-mode script bridge for combining automation with manual events." },
                new ApplicationHook { Id = "app-retro-vbs", ChannelId = "retrovision", Name = "Archive File Verifier", Language = "VBScript", EntryPoint = @"Html\retro-verify.htm", TriggerScope = "Preflight + virtual file manager", Enabled = true, LastRunUtc = snapshot.SimulatedUtc.AddMinutes(-42), Notes = "Checks virtual or dummy files and prepares automatic substitutions." },
                new ApplicationHook { Id = "app-campus-news", ChannelId = "campus24", Name = "Campus News Titler", Language = "Visual Basic", EntryPoint = @"Scripts\campus-news.vb", TriggerScope = "On-the-fly titles", Enabled = true, LastRunUtc = snapshot.SimulatedUtc.AddMinutes(-16), Notes = "Drives live news, weather and studio titles during educational broadcasts." },
                new ApplicationHook { Id = "app-creatorx-vote", ChannelId = "creatorx-live", Name = "Interactive Vote Wall", Language = "VBScript / HTML", EntryPoint = @"Html\creatorx-vote-wall.htm", TriggerScope = "SMS + telephone voting", Enabled = true, LastRunUtc = snapshot.SimulatedUtc.AddMinutes(-6), Notes = "Publishes live voting totals, commercial blocks and sponsor messages on air." }
            });

            snapshot.ExternalDevices.AddRange(new[]
            {
                new ExternalDeviceProfile { Id = "dev-prime-dvbs", ChannelId = "metve-prime", Name = "DVB-S Uplink Simulator", InterfaceType = "DVB-S / UDP", Role = "Frequency 11512 V / 27500", Status = "Locked", TriggerMode = "Scheduled", Notes = "Simulated satellite uplink with video/audio monitoring, PAL/NTSC checks and time-delay control." },
                new ExternalDeviceProfile { Id = "dev-prime-atem", ChannelId = "metve-prime", Name = "Blackmagic ATEM Bridge", InterfaceType = "RS-232 / GPI", Role = "Emergency switching", Status = "Ready", TriggerMode = "Manual + breaking news", Notes = "External switcher commands for studio cut-over and redundancy events." },
                new ExternalDeviceProfile { Id = "dev-retro-kramer", ChannelId = "retrovision", Name = "Kramer Router", InterfaceType = "RS-232", Role = "Router control", Status = "Standby", TriggerMode = "Scheduled", Notes = "Routes archive clips, VOB/DVD tracks and alternate output paths." },
                new ExternalDeviceProfile { Id = "dev-campus-dv", ChannelId = "campus24", Name = "DV Capture Bridge", InterfaceType = "IEEE-1394 DV", Role = "External DV ingest", Status = "Connected", TriggerMode = "Manual / GPI", Notes = "Allows direct on-air DV stream capture without pre-copying to disk." },
                new ExternalDeviceProfile { Id = "dev-creatorx-ndi", ChannelId = "creatorx-live", Name = "Studio NDI/SDI Node", InterfaceType = "NDI + SDI + HDMI", Role = "PIP and layout outputs", Status = "On air", TriggerMode = "Manual + automatic", Notes = "Drives split-screen, social layout and multi-logo HD/SD simulcast output." },
                new ExternalDeviceProfile { Id = "dev-creatorx-logger", ChannelId = "creatorx-live", Name = "Compliance Logger", InterfaceType = "H264/H265 Logger", Role = "Logger / ingest", Status = "Recording", TriggerMode = "24/7", Notes = "Captures low-res logger files and resumes automatically after signal loss." }
            });

            snapshot.VoteAutomationProfiles.AddRange(new[]
            {
                new VoteAutomationProfile { ChannelId = "creatorx-live", Enabled = true, VoteSource = "SMS + Telephone", MajorityPercent = 51, TelephoneVoteEnabled = true, CurrentLeaderTitle = "Northern Hearts", CurrentLeaderVotes = 97, LastPromotedUtc = snapshot.SimulatedUtc.AddMinutes(-12), Notes = "Automatic clip rotation promotes the song that gains majority votes first." },
                new VoteAutomationProfile { ChannelId = "metve-prime", Enabled = false, VoteSource = "SMS", MajorityPercent = 55, TelephoneVoteEnabled = false, CurrentLeaderTitle = "Satellite Theme", CurrentLeaderVotes = 45, LastPromotedUtc = snapshot.SimulatedUtc.AddMinutes(-60), Notes = "Standby profile for special event tele-voting blocks." }
            });
        }

        private static void SeedLogs(AppSnapshot snapshot)
        {
            snapshot.Alerts.Add(new SystemAlert { TimeUtc = snapshot.SimulatedUtc.AddMinutes(-20), ChannelId = "metve-prime", Severity = AlertSeverity.Info, Source = "Automation", Message = "Prime channel switched to filler-safe mode during a 2-minute gap." });
            snapshot.Alerts.Add(new SystemAlert { TimeUtc = snapshot.SimulatedUtc.AddMinutes(-11), ChannelId = "campus24", Severity = AlertSeverity.Warning, Source = "Media QC", Message = "Lecture backup proxy created for slower classroom uplink." });
            snapshot.Alerts.Add(new SystemAlert { TimeUtc = snapshot.SimulatedUtc.AddMinutes(-4), ChannelId = "creatorx-live", Severity = AlertSeverity.Info, Source = "Graphics", Message = "Countdown overlay armed for the next live segment." });
            snapshot.Alerts.Add(new SystemAlert { TimeUtc = snapshot.SimulatedUtc.AddMinutes(-1), ChannelId = "creatorx-live", Severity = AlertSeverity.Info, Source = "ForAir-16", Message = "Traffic and playlist synchronization completed. SMS and titler events updated automatically." });

            snapshot.AsRunLog.Add(new AsRunEntry { TimeUtc = snapshot.SimulatedUtc.AddMinutes(-14), ChannelId = "metve-prime", Title = "Morning Satellite Wake-Up", Kind = ScheduleKind.Program, Result = "Completed", DurationSeconds = 1800 });
            snapshot.AsRunLog.Add(new AsRunEntry { TimeUtc = snapshot.SimulatedUtc.AddMinutes(-10), ChannelId = "retrovision", Title = "Archive Capsule 2004", Kind = ScheduleKind.Program, Result = "On air", DurationSeconds = 2700 });
            snapshot.AsRunLog.Add(new AsRunEntry { TimeUtc = snapshot.SimulatedUtc.AddMinutes(-6), ChannelId = "campus24", Title = "Campus Lecture: Design Systems", Kind = ScheduleKind.Program, Result = "On air", DurationSeconds = 3600 });
            snapshot.AsRunLog.Add(new AsRunEntry { TimeUtc = snapshot.SimulatedUtc.AddMinutes(-3), ChannelId = "creatorx-live", Title = "Live Studio Window", Kind = ScheduleKind.Live, Result = "Live assist", DurationSeconds = 900 });

            snapshot.AuditTrail.Add(new AuditEntry { TimeUtc = snapshot.SimulatedUtc.AddMinutes(-28), UserName = "operator", Action = "Loaded demo network", Detail = "Initialized multi-channel playout sample." });
            snapshot.AuditTrail.Add(new AuditEntry { TimeUtc = snapshot.SimulatedUtc.AddMinutes(-17), UserName = "scheduler", Action = "Queued promo block", Detail = "Weekend Promo Carousel inserted on MeTVe Prime." });
            snapshot.AuditTrail.Add(new AuditEntry { TimeUtc = snapshot.SimulatedUtc.AddMinutes(-9), UserName = "graphics", Action = "Prepared live overlay", Detail = "Lower third and ticker queued for CreatorX Live." });
            snapshot.AuditTrail.Add(new AuditEntry { TimeUtc = snapshot.SimulatedUtc.AddMinutes(-3), UserName = "traffic", Action = "Synced ForAir-16 rundown", Detail = "Playlist, commercials, and online schedule published across the MeTVe screens." });
        }
    }
}
