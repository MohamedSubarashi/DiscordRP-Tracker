# Discord RPC Tracker

A Windows desktop application that automatically tracks your activity and displays it as a Discord Rich Presence.

## Features

- **Automatic Activity Detection** - Detects what you're doing (working, watching anime, gaming, etc.)
- **Browser Integration** - Recognizes anime and manga websites (100+ sites supported)
- **Application Detection** - Identifies code editors, social apps, media players, and games
- **Dark/Light Theme** - Toggle between dark and light mode
- **System Tray** - Runs in background with system tray support
- **Auto-start** - Option to start with Windows
- **Logging** - Activity logs saved for debugging

## Supported Activities

| Type | Apps/Sites |
|------|------------|
| **Coding/Working** | VS Code, Visual Studio, Android Studio, IntelliJ, PyCharm, Sublime, Terminal, PowerShell, etc. |
| **Anime** | Crunchyroll, 9anime, Gogoanime, Zoro, Netflix, YouTube, and 100+ more |
| **Manga** | MangaDex, MangaReader, Toonily, and many more |
| **Social** | Discord, Slack, Teams, Facebook, Instagram, Twitter, Reddit, etc. |
| **Media** | Spotify, VLC, YouTube, Netflix, etc. |
| **Gaming** | Steam, Epic Games, League of Legends, Minecraft, etc. |
| **Design** | Figma, Photoshop, Blender, DaVinci Resolve, etc. |

## Discord Rich Presence Images

Make sure to upload these images to your Discord application's Rich Presence assets:

| Image Key | Description |
|-----------|-------------|
| `work` | For coding/working activities |
| `anime` | For watching anime |
| `manga` | For reading manga |
| `social` | For social media |
| `music` | For music/media |
| `gaming` | For gaming |
| `design` | For design work |
| `hangingout` | When idle |

## Installation

1. Download the latest release from the [Releases](https://github.com/MohamedSubarashi/DiscordRP-Tracker/releases) page
2. Extract the zip file
3. Run `DiscordRP.exe`
4. Click "Connect" to start tracking

## Requirements

- Windows 10/11
- .NET 8.0 Runtime
- Discord desktop app running

## Building from Source

```bash
# Clone the repository
git clone https://github.com/MohamedSubarashi/DiscordRP-Tracker.git
cd DiscordRP-Tracker

# Restore and build
dotnet restore
dotnet build -c Release

# Run
dotnet run
```

## Usage

1. Launch the application
2. Click "Connect" to connect to Discord
3. The app will automatically detect your active window
4. Your Discord Rich Presence will update based on what you're doing

### System Tray

- Close the window to minimize to system tray
- Right-click the tray icon to access menu
- Double-click to restore the window

### Auto-start

- Check "Start with Windows" in the footer to enable auto-start

## Configuration

Activity logs are saved to: `%LOCALAPPDATA%\DiscordRP\logs.txt`

## Technologies

- .NET 8.0
- Windows Forms
- DiscordRPC library

## License

MIT License

## Donate

☕ [Donate with Ko-fi](https://ko-fi.com/mohamedsubarashi)