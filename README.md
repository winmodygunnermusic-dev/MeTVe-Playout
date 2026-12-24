# MeTVe Playout Suite

Legacy-oriented WinForms virtual TV playout application targeting .NET Framework 4.0 and x86.

## Alpha release

Current alpha line: **0.1.0-alpha**. See RELEASE_NOTES.txt for scope and limitations.

Intended Windows environments:
- Windows XP SP3
- Windows Vista SP2
- Windows 7 SP1
- Windows 8 / 8.1
- Windows 10

The app targets .NET Framework 4.0. Actual compatibility depends on service packs, installed runtime, Windows Media Player components, codecs, and drivers. This alpha has not been built or tested on every listed OS.

## Key features

- Custom channel and schedule workflows
- Multi-channel virtual playout control room
- Media library, program rundown, and EPG simulation
- Graphics, lower thirds, tickers, and title templates
- IPTV input and output monitoring simulations
- Viewer interaction, SMS, poll, and moderation simulations
- Local demo accounts and Windows-user onboarding
- Local XML snapshot persistence

## Build

Open MeTVePlayout.sln in a Visual Studio version that supports old-style .NET Framework 4.0 projects, then build the Release configuration for x86.

## Important limitations

This is an alpha simulation/MVP. RTMP/HLS encoding, hardware I/O, true frame-accurate switching, DVB-S tuner control, Flash hosting, and cloud sync require separate integrations. Windows Media Player ActiveX preview is optional and depends on OS components and codecs.
