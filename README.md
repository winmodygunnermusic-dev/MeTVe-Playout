# MeTVe Playout Suite

Legacy-oriented WinForms open-source virtual TV playout platform targeting `.NET Framework 4.0` with an old-style project layout for Windows XP, Vista, 7, 8, and 8.1 era tooling. MeTVe transforms a personal media library into live, custom TV channels with classic scheduling, IPTV/EPG support, hardware-accelerated streaming, media-server integration, TELE-style broadcast automation, titling, multi-device delivery paths, and a local Windows-user-aware account system for demo or full-version operator sessions.

## Key Features

- Custom Channels: create, schedule, and launch live TV channels directly from the media library
- IPTV & EPG: publish channel guides and route IPTV inputs/outputs with schedule-aware EPG support
- Hardware Transcoding: monitor hardware-accelerated streaming profiles for adaptive all-device delivery
- Media Server Integration: connect Plex, Jellyfin, Emby, DLNA-style mirrors, and shared library bridges
- Music & Subtitles: mix music videos, songs, and subtitle-ready tracks inside the MeTVe jukebox workflow
- Virtual Playout Automation: simulate 24/7 non-stop rundown control, RSS blocks, mixed-mode VB/VBScript hooks, PIP, external devices, and TELE-style secondary events
- Five-Year Demo Showcase: seeded monthly schedule data across a rolling five-year window for long-range demo planning and EPG browsing
- Open Source: free, open, and community-driven MeTVe platform messaging across the operator console
- Windows Users & Accounts: launch into a local sign-in/sign-up screen with Windows-linked onboarding and MeTVe Pro Full demo accounts

## Included

- MeTVe MAIN SCREEN, PROGRAM SCREEN, SCHEDULE SCREEN, ONLINE SCHEDULE SCREEN, and VIDEO TITLER SCREEN
- MeTVe PERSONAL TV SCREEN for library-driven live-TV curation, EPG, and all-device stream access
- One-click `Build TV` workflow that generates live custom channels directly from the selected media library
- MeTVe JUKEBOX SCREEN for songs, spot ads, banners, scrolls, snapshots, and modem monitoring
- Multi-channel control room with live-updating channel cards
- Simulated playout engine with current/next items, filler-safe continuity, alerts, and as-run logs
- IPTV input desk with routable channel feeds, reconnect monitoring, and live-assist switching
- Live stream output desk for RTMP, HLS, and WebRTC style distribution monitoring and start/stop control
- Hardware transcoding desk showing accelerator status, device usage, output ladders, and latency
- Media server integration panel for Plex, Jellyfin, Emby, and shared library bridges
- Personalized TV profiles that turn the media library into channel experiences with curated lineups
- Custom TV channel builder with classic scheduling blocks, open-source profile metadata, and derived channel tracking
- Electronic Program Guide generation from the active schedule with publishable EPG paths
- Device-ready endpoints for desktop, browser, mobile, tablet, and smart-TV style playback
- Drag-reorder schedule page for channel day rundowns
- Program rundown page with now/next and surrounding events
- Online schedule publishing page with public path and status per channel
- Global media library with shared/local scope, versions, archive/external items, and status flags
- Embedded Windows Media Player SDK monitor for native legacy playback preview when current clip paths are available
- Graphics page for overlays, live badges, ticker/lower-third/countdown triggers, and active layers
- Live studio desk with interaction feeds and viewer metrics
- MeTVe VIRTUAL PLAYOUT SCREEN for complete playout control with RSS blocks, mixed-mode automation hooks, secondary events, and broadcast-device simulation
- Five-year demo schedule window with seeded showcase days for current and future months
- GSM SMS inbox workflow for greeting overlays and chat crawl simulation
- Nokia-style GSM modem simulation with sponsor auto-reply SMS, masked caller IDs, and inbox cleanup
- Music request automation with multi-select song queueing and automatic spot-ad interleaving
- Music video and subtitle-aware track listing with language visibility inside the jukebox screen
- Banner ad rotation with randomized effect names and two-line smooth scroller content
- Snapshot grabber workflow for auto/manual image grabs from song/video events
- Live editing of song title/path/snapshot plus an in-app on-screen keyboard
- Mouse-based positioning for preview clock, logo, and vote graph overlays
- SMS poll/election sessions with chart overlay simulation
- Love Meter and Friends Meter overlays
- Title templates, manual titler composer, and automatic title events
- ForAir-16 style traffic automation profile, schedule publishing, silence detection alerts, and email-warning simulation
- TELE/Alpha-Pro style operator simulation with crawls, rolls, screen-cap titles, PAL/NTSC-safe clock layers, DVB-S/UDP monitoring, vote-driven music rotation, and external device control
- Monetization dashboard with campaign budgets, revenue, impressions, and completion rates
- Startup `MeTVe Pro Accounts` screen with sign in, sign up, Windows Login, and seeded full-version demo accounts
- Windows-linked local account creation for the current PC user with MeTVe Pro Full edition mapping
- Admin page with channel inventory, Windows users and accounts list, and audit trail
- Branding assets based on the supplied MeTVe artwork

## Build Output

- Debug EXE: `MeTVePlayout/bin/Debug/MeTVePlayout.exe`
- Release EXE: `MeTVePlayout/bin/Release/MeTVePlayout.exe`

## Notes

- The current implementation is a professional simulation/MVP layer, with Windows Media Player SDK used as the built-in legacy playback surface when supported media paths are available.
- Built-in demo credentials: `metvepro / metvepro`, `windowsdemo / windowsdemo`, and `guestdemo / guestdemo`; `Windows Login` will auto-create a linked MeTVe Pro Full account for the active Windows user on first use.
- Live streaming protocols, hardware I/O, true frame-accurate switching, Flash sandbox hosting, DVB-S tuner control, and cloud sync would need dedicated native integrations beyond this WinForms-only foundation.
- Snapshot data persists to `Data/snapshot.xml` once the application is run.
