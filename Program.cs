using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using DiscordRPC;
using DiscordRPC.Message;
using Microsoft.Win32;

namespace DiscordRP;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

public class MainForm : Form
{
    private DiscordRpcClient? _client;
    private RichPresence _presence = new();
    private bool _darkMode = true;
    private bool _connected = false;
    private Thread? _monitorThread;
    private bool _monitorRunning = false;

    private Label _lblTitle = new();
    private Label _lblStatus = new();
    private Label _lblIcon = new();
    private Label _lblActivityType = new();
    private Label _lblActivityDetail = new();
    private Label _lblError = new();
    private Label _lblHelp = new();

    private System.Windows.Forms.Button _btnTheme = new();
    private System.Windows.Forms.Button _btnConnect = new();
    private System.Windows.Forms.Button _btnDonate = new();
    private Panel _header = new();
    private Panel _activityCard = new();
    private Panel _footer = new();
    private Panel _centerPanel = new();
    private NotifyIcon? _notifyIcon;
    private ContextMenuStrip? _trayMenu;
    private bool _minimizeToTray = true;
    private string _logFilePath = "";

    private readonly Dictionary<string, string> _iconMap = new()
    {
        { "anime", "🎬" }, { "manga", "📚" }, { "coding", "💻" },
        { "social", "💬" }, { "media", "🎵" }, { "gaming", "🎮" },
        { "design", "🎨" }, { "idle", "🎯" }, { "work", "💼" }, { "hangingout", "🎉" }
    };

    private readonly HashSet<string> _codingApps = new(StringComparer.OrdinalIgnoreCase) { 
        "code", "cursor", "opencode", "pycharm", "intellij", "sublime", "atom", "notepad++", 
        "devenv", "visualstudio", "msdev", "androidstudio", "studio", "eclipse", "netbeans",
        "rider", "datagrip", "webstorm", "phpstorm", "goland", "clion", "appcode", "rubymine",
        "texstudio", "texmaker", "vscode", "vscodium", "brackets", "vim", "emacs", "nano",
        "notepad", "wordpad", "evernote", "obsidian", "notion", "bear", "simplenote",
        "Terminal", "powershell", "cmd", "WindowsTerminal", "iterm", "hyper", "alacritty",
        "github", "git", "gitkraken", "sourcetree", "gitdesktop", "docker", "kubectl",
        "postman", "insomnia", "swagger", "gradle", "maven", "npm", "yarn", "node",
        "python", "java", "ruby", "go", "rust", "php", "perl", "scala", "kotlin",
        "unity", "unreal", "godot", "Godot", "xcode", "xcodegen",
        "azure", "aws", "gcp", "heroku", "vercel", "netlify", "digitalocean",
        "jmeter", "loadrunner", "selenium", "fiddler", "wireshark"
    };
    private readonly HashSet<string> _socialApps = new(StringComparer.OrdinalIgnoreCase) { 
        "discord", "slack", "teams", "telegram", "whatsapp", "signal", "messenger",
        "messenger", "zoom", "skype", "viber", "line", "wechat", "imo",
        "facebook", "fb", "instagram", "ig", "messenger", "twitter", "x", "tiktok",
        "snapchat", "linkedin", "reddit", "pinterest", "tumblr", "discord",
        "twitch", "youtube"
    };
    private readonly HashSet<string> _mediaApps = new(StringComparer.OrdinalIgnoreCase) { 
        "spotify", "vlc", "netflix", "obs", "twitch", "music", "wmplayer", "groove",
        "applemusic", "itunes", "soundcloud", "deezer", "tidal", "amazonmusic",
        "youtube", "vimeo", "player", "media", "potplayer", "mpc", "kmplayer"
    };
    private readonly HashSet<string> _gamingApps = new(StringComparer.OrdinalIgnoreCase) { 
        "steam", "epicgames", "epic", "battle.net", "battlenet", "leagueoflegends", "league",
        "valorant", "riot", "origin", "uplay", "galaxy", "gog", "humble", "itch",
        "minecraft", "curseforge", "mod organizer", "poly", "launcher"
    };
    private readonly HashSet<string> _designApps = new(StringComparer.OrdinalIgnoreCase) { 
        "figma", "photoshop", "premiere", "afterfx", "blender", "illustrator", "sketch",
        "xd", "indesign", "lightroom", "audition", "animate", "substance", "davinci",
        "resolve", "fusion", " Vegas", "movie", "krita", "painttool", "sai", "clip"
    };
    private readonly HashSet<string> _browsers = new(StringComparer.OrdinalIgnoreCase) { "chrome", "msedge", "firefox", "brave", "opera" };

    private readonly HashSet<string> _animeSites = new(StringComparer.OrdinalIgnoreCase) { 
        "adkami", "animationdigitalnetwork", "allmanga", "an1me", "anicrush", "anidream", "anigo",
        "smotret-anime", "animeav1", "animebuff", "animefire", "animeflv", "animego", "animeheaven",
        "animeid", "animekai", "animekhor", "animeko", "animelib", "animelon", "anime.nexus",
        "animenosub", "anime-odcinki", "animeonegai", "animeonsen", "animepahe", "animesonline",
        "anime-sama", "animetoast", "animeunity", "animevost", "animewho", "animeworld", "animexin",
        "animezone", "aninexus", "aniworld", "anixl", "aniyan", "anizium", "anizm", "anizone",
        "anoboye", "betteranime", "bs.to", "bilibili", "crunchyroll", "desu-online", "docchi",
        "emby", "fireani", "franime", "french-anime", "frixysubs", "fumetsu", "gaiaflix", "animetsu",
        "hdrezka", "hianime", "hidive", "hinatasoul", "hulu", "jellyfin", "jkanime", "kaguya",
        "kickassanime", "kuudere", "latanime", "luciferdonghua", "miruro", "moeclip", "monoschinos",
        "myanimelist", "netflix", "ogladajanime", "okanime", "otakufr", "otakustv", "plex",
        "proxer", "shinden", "sovetromantica", "tioanime", "toonanime", "topanimes", "tranimeizle",
        "turkanime", "voir-anime", "witanime", "9anime", "gogoanime", "zoro", "vrv", "aniwave",
        "animedao", "kickassanime", "kissanime", "animesuge", "1ani", "allanime", "anify",
        "gogoanime", "streamtube", "vidplay", "streamsb", "filemoon", "streamwish", "vidoza",
        "upstream", "vtube", "fastream", "animeout", "yugen", "anify", "hianime", "miruro"
    };
    private readonly HashSet<string> _mangaSites = new(StringComparer.OrdinalIgnoreCase) { 
        "silentquill", "arvencomics", "asmotoon", "asuracomic", "atsu.moe", "aurorascans", "bato",
        "bentomanga", "bigsolo", "manga.bilibili", "bluesolo", "comic-days", "comic-top",
        "comic-walker", "comikey", "comix", "danke.moe", "deathtollscans", "disasterscans",
        "drakecomic", "dynasty-scans", "falconscans", "flamecomics", "fmteam", "furyosociety",
        "gdscans", "genzupdates", "guya.moe", "hachi.moe", "immortalupdates", "japscan", "jestful",
        "kagane", "kakuseiproject", "kappabeast", "kavitareader", "kaynscan", "komga", "lagoonscans",
        "lhtranslation", "luacomic", "lynxscans", "madarascans", "manga4life", "mangaball",
        "mangabuddy", "demonicscans", "mangadenizi", "mangadex", "mangafire", "fanfox", "mangahere",
        "mangahub", "mangajar", "mangakatana", "mangalib", "mangalivre", "manganato", "mangapark",
        "mangapill", "mangaplus", "mangaread", "mangareader", "mangasee", "mangas-origines",
        "mangasushi", "mangataro", "mangatx", "mangtto", "manhuafast", "manhuaplus", "manhuaus",
        "mgeko", "neoxscans", "novelfire", "philiascans", "projectsuki", "qiscans", "ragescans",
        "ranobelib", "rawkuma", "readm", "readmanhua", "reaperscans", "reset-scans", "rezoscan",
        "ritharscans", "rokaricomics", "roliascan", "sadscans", "sakuramangas", "sanascan",
        "scyllacomics", "serimanga", "setsuscans", "stonescape", "suwayomi", "taiyo", "tcbonepiece",
        "team-shadowi", "templetoons", "thunderscans", "zonatmo", "toonily", "tritinia", "utoon",
        "violetscans", "viz", "hivetoons", "vortexscans", "weebcentral", "weebdex", "witchscans",
        "writerscans", "wuxiaworld", "zscans", "mangakakalot", "mangareader", "comick", "toonily", "asmodev"
    };

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    public MainForm()
    {
        Text = "Discord RPC Tracker";
        Size = new Size(800, 480);
        MinimumSize = new Size(800, 480);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        string iconPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "app.ico");
        if (File.Exists(iconPath))
            Icon = new Icon(iconPath);

        _logFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DiscordRP", "logs.txt");
        string logDir = Path.GetDirectoryName(_logFilePath)!;
        if (!Directory.Exists(logDir))
            Directory.CreateDirectory(logDir);

        _log("Application started");

        _setupTray();
        _setupUI();
        _applyTheme();
    }

    private void _log(string message)
    {
        try
        {
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
        }
        catch { }
    }

    private void _setupTray()
    {
        _trayMenu = new ContextMenuStrip();
        
        var showItem = new ToolStripMenuItem("Show", null, (s, e) => { Show(); WindowState = FormWindowState.Normal; Activate(); });
        var statusItem = new ToolStripMenuItem("Status: Disconnected") { Enabled = false };
        var separator = new ToolStripSeparator();
        var exitItem = new ToolStripMenuItem("Exit", null, (s, e) => { _cleanup(); Application.Exit(); });
        
        _trayMenu.Items.AddRange(new ToolStripItem[] { showItem, statusItem, separator, exitItem });

        string trayIconPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "app.ico");
        if (File.Exists(trayIconPath))
        {
            _notifyIcon = new NotifyIcon
            {
                Icon = new Icon(trayIconPath),
                Text = "Discord RPC Tracker",
                Visible = true,
                ContextMenuStrip = _trayMenu
            };
            _notifyIcon.DoubleClick += (s, e) => { Show(); WindowState = FormWindowState.Normal; Activate(); };
        }
    }

    private void _cleanup()
    {
        _log("Application closing");
        _stopMonitoring();
        _client?.Dispose();
        _notifyIcon?.Dispose();
    }

    private void _updateTrayStatus(string status)
    {
        if (_trayMenu?.Items.Count >= 2)
        {
            _trayMenu.Items[1].Text = $"Status: {status}";
        }
    }

    private void _setupUI()
    {
        _header = new Panel() { Dock = DockStyle.Top, Height = 80 };
        Controls.Add(_header);

        _lblTitle = new Label()
        {
            Text = "Discord RPC Tracker",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            AutoSize = true
        };
        _lblTitle.Location = new Point(20, 15);
        _header.Controls.Add(_lblTitle);

        var btnFrame = new Panel() { Dock = DockStyle.Right, Width = 170 };
        _header.Controls.Add(btnFrame);

        _btnTheme = new System.Windows.Forms.Button()
        {
            Text = "Light Mode",
            Font = new Font("Segoe UI", 9),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Size = new Size(100, 28)
        };
        _btnTheme.FlatAppearance.BorderSize = 0;
        _btnTheme.Location = new Point(10, 8);
        _btnTheme.Click += (s, e) => _toggleTheme();
        btnFrame.Controls.Add(_btnTheme);

        _btnConnect = new System.Windows.Forms.Button()
        {
            Text = "Connect",
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Size = new Size(100, 30)
        };
        _btnConnect.FlatAppearance.BorderSize = 0;
        _btnConnect.Location = new Point(10, 42);
        _btnConnect.Click += BtnConnect_Click;
        btnFrame.Controls.Add(_btnConnect);

        _lblStatus = new Label()
        {
            Text = "Disconnected",
            Font = new Font("Segoe UI", 10),
            AutoSize = true
        };
        _lblStatus.Location = new Point(20, 58);
        _header.Controls.Add(_lblStatus);

        _activityCard = new Panel()
        {
            Dock = DockStyle.Fill
        };
        Controls.Add(_activityCard);

        _centerPanel = new Panel()
        {
            Size = new Size(600, 250),
            BackColor = Color.Transparent
        };
        _centerPanel.Location = new Point((ClientSize.Width - 600) / 2, (ClientSize.Height - 250) / 2 - 20);
        _activityCard.Controls.Add(_centerPanel);

        _lblIcon = new Label()
        {
            Text = "🎯",
            Font = new Font("Segoe UI", 48),
            AutoSize = true,
            TextAlign = ContentAlignment.TopCenter
        };
        _lblIcon.Location = new Point(250, 0);
        _centerPanel.Controls.Add(_lblIcon);

        _lblActivityType = new Label()
        {
            Text = "No Activity",
            Font = new Font("Segoe UI", 24, FontStyle.Bold),
            AutoSize = true,
            TextAlign = ContentAlignment.TopCenter
        };
        _lblActivityType.Location = new Point(0, 70);
        _lblActivityType.Size = new Size(600, 30);
        _centerPanel.Controls.Add(_lblActivityType);

        _lblActivityDetail = new Label()
        {
            Text = "Click Connect to start tracking",
            Font = new Font("Segoe UI", 14),
            AutoSize = true,
            TextAlign = ContentAlignment.TopCenter
        };
        _lblActivityDetail.Location = new Point(0, 110);
        _lblActivityDetail.Size = new Size(600, 25);
        _centerPanel.Controls.Add(_lblActivityDetail);

        _lblError = new Label()
        {
            Text = "",
            Font = new Font("Segoe UI", 10),
            AutoSize = true,
            TextAlign = ContentAlignment.TopCenter,
            ForeColor = Color.FromArgb(255, 107, 107)
        };
        _lblError.Location = new Point(0, 145);
        _lblError.Size = new Size(600, 20);
        _centerPanel.Controls.Add(_lblError);

        _lblHelp = new Label()
        {
            Text = "Go to Discord Settings → Activity Settings → Add it",
            Font = new Font("Segoe UI", 9),
            AutoSize = true,
            TextAlign = ContentAlignment.TopCenter
        };
        _lblHelp.Location = new Point(0, 175);
        _lblHelp.Size = new Size(600, 20);
        _centerPanel.Controls.Add(_lblHelp);

        _footer = new Panel() { Dock = DockStyle.Bottom, Height = 50 };
        Controls.Add(_footer);

        var settingsPanel = new Panel() { Location = new Point(20, 12), Size = new Size(250, 30) };
        _footer.Controls.Add(settingsPanel);

        var chkAutoStart = new CheckBox()
        {
            Text = "Start with Windows",
            AutoSize = true,
            Location = new Point(0, 5)
        };
        chkAutoStart.Checked = _isAutoStartEnabled();
        chkAutoStart.CheckedChanged += (s, e) => _setAutoStart(chkAutoStart.Checked);
        settingsPanel.Controls.Add(chkAutoStart);

        _btnDonate = new System.Windows.Forms.Button()
        {
            Text = "☕ Donate with Ko-fi",
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Size = new Size(160, 32)
        };
        _btnDonate.FlatAppearance.BorderSize = 0;
        _btnDonate.Location = new Point(620, 9);
        _btnDonate.Click += (s, e) => Process.Start(new ProcessStartInfo { FileName = "https://ko-fi.com/mohamedsubarashi", UseShellExecute = true });
        _footer.Controls.Add(_btnDonate);
    }

    private bool _isAutoStartEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", false);
            return key?.GetValue("DiscordRP") != null;
        }
        catch { return false; }
    }

    private void _setAutoStart(bool enable)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
            if (key == null) return;
            
            if (enable)
            {
                string exePath = Process.GetCurrentProcess().MainModule?.FileName ?? "";
                key.SetValue("DiscordRP", $"\"{exePath}\"");
                _log("Auto-start enabled");
            }
            else
            {
                key.DeleteValue("DiscordRP", false);
                _log("Auto-start disabled");
            }
        }
        catch (Exception ex)
        {
            _log($"Failed to set auto-start: {ex.Message}");
        }
    }

    private void _toggleTheme()
    {
        _darkMode = !_darkMode;
        _applyTheme();
    }

    private void _applyTheme()
    {
        Color bg, surface, card, accent, text, textDim, success, error, helpText;

        if (_darkMode)
        {
            bg = Color.FromArgb(26, 26, 46);
            surface = Color.FromArgb(22, 33, 62);
            card = Color.FromArgb(15, 52, 96);
            accent = Color.FromArgb(233, 69, 96);
            text = Color.FromArgb(234, 234, 234);
            textDim = Color.FromArgb(139, 139, 139);
            success = Color.FromArgb(78, 204, 163);
            error = Color.FromArgb(255, 107, 107);
            helpText = Color.FromArgb(136, 136, 136);
            _btnTheme.Text = "Light Mode";
            _btnTheme.BackColor = card;
            _btnTheme.ForeColor = text;
        }
        else
        {
            bg = Color.FromArgb(245, 245, 245);
            surface = Color.FromArgb(255, 255, 255);
            card = Color.FromArgb(255, 255, 255);
            accent = Color.FromArgb(233, 69, 96);
            text = Color.FromArgb(26, 26, 46);
            textDim = Color.FromArgb(102, 102, 102);
            success = Color.FromArgb(46, 204, 113);
            error = Color.FromArgb(231, 76, 60);
            helpText = Color.FromArgb(136, 136, 136);
            _btnTheme.Text = "Dark Mode";
            _btnTheme.BackColor = Color.FromArgb(224, 224, 224);
            _btnTheme.ForeColor = text;
        }

        BackColor = bg;
        _activityCard.BackColor = bg;
        _header.BackColor = surface;
        _footer.BackColor = surface;

        _lblTitle.ForeColor = text;
        _lblActivityType.ForeColor = text;
        _lblActivityDetail.ForeColor = textDim;
        _lblHelp.ForeColor = helpText;
        _lblError.ForeColor = error;

        _btnDonate.BackColor = accent;
        _btnDonate.ForeColor = Color.White;

        if (_connected)
        {
            _btnConnect.Text = "Disconnect";
            _btnConnect.BackColor = success;
            _btnConnect.ForeColor = Color.White;
            _lblStatus.Text = "Connected";
            _lblStatus.ForeColor = success;
        }
        else
        {
            _btnConnect.Text = "Connect";
            _btnConnect.BackColor = accent;
            _btnConnect.ForeColor = Color.White;
            _lblStatus.Text = "Disconnected";
            _lblStatus.ForeColor = textDim;
        }
    }

    private void BtnConnect_Click(object? sender, EventArgs e)
    {
        if (_connected)
        {
            _stopMonitoring();
            _client?.Dispose();
            _client = null;
            _connected = false;
            _lblActivityType.Text = "No Activity";
            _lblActivityDetail.Text = "Click Connect to start tracking";
            _lblIcon.Text = "🎯";
            _lblError.Text = "";
            _applyTheme();
            _updateTrayStatus("Disconnected");
            _log("Disconnected from Discord");
            return;
        }

        string appId = "1491837750133919744";

        try
        {
            _client = new DiscordRpcClient(appId);

            _client.OnReady += (_, _) =>
            {
                Invoke(() =>
                {
                    _connected = true;
                    _lblActivityDetail.Text = "Tracking your activity...";
                    _startMonitoring();
                    _applyTheme();
                    _updateTrayStatus("Connected");
                    _log("Connected to Discord");
                });
            };

            _client.OnError += (_, err) =>
            {
                Invoke(() => 
                { 
                    _lblError.Text = $"Error: {err.Message}";
                    _log($"Discord error: {err.Message}");
                });
            };

            _client.Initialize();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to connect: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void _startMonitoring()
    {
        _monitorRunning = true;
        _monitorThread = new Thread(_monitorLoop) { IsBackground = true };
        _monitorThread.Start();
    }

    private void _stopMonitoring()
    {
        _monitorRunning = false;
        _monitorThread?.Join(2000);
    }

    private void _monitorLoop()
    {
        string? lastActivity = null;

        while (_monitorRunning)
        {
            try
            {
                if (_client?.IsInitialized == true)
                {
                    var activity = _detectActivity();
                    string currentActivity = activity.type + "|" + activity.site;

                    if (currentActivity != lastActivity)
                    {
                        lastActivity = currentActivity;
                        Invoke(() => _updateUI(activity));
                    }
                }
            }
            catch { }
            Thread.Sleep(2500);
        }
    }

    private (string type, string site, string content) _detectActivity()
    {
        try
        {
            IntPtr hwnd = GetForegroundWindow();
            if (hwnd == IntPtr.Zero) return ("idle", "Hanging Out", "Just hanging out");

            StringBuilder sb = new StringBuilder(256);
            GetWindowText(hwnd, sb, 256);
            string title = sb.ToString();

            if (string.IsNullOrWhiteSpace(title)) return ("idle", "Hanging Out", "Just hanging out");

            GetWindowThreadProcessId(hwnd, out uint pid);
            string procName = "";
            try
            {
                Process proc = Process.GetProcessById((int)pid);
                procName = proc.ProcessName.ToLower();
            }
            catch { }

            string titleLower = title.ToLower();
            string procLower = procName.ToLower();

            bool isBrowser = _browsers.Any(b => procLower.Contains(b));

            if (isBrowser)
            {
                foreach (var site in _animeSites)
                {
                    if (titleLower.Contains(site))
                    {
                        string content = _cleanTitle(title, site);
                        return ("anime", site.ToUpper(), content);
                    }
                }

                foreach (var site in _mangaSites)
                {
                    if (titleLower.Contains(site))
                    {
                        string content = _cleanTitle(title, site);
                        return ("manga", site.ToUpper(), content);
                    }
                }
            }

            foreach (var app in _codingApps)
            {
                if (procLower.Contains(app))
                    return ("coding", _getAppName(procName), title);
            }

            foreach (var app in _socialApps)
            {
                if (procLower.Contains(app))
                    return ("social", _getAppName(procName), title);
            }

            foreach (var app in _mediaApps)
            {
                if (procLower.Contains(app))
                    return ("media", _getAppName(procName), title);
            }

            foreach (var app in _gamingApps)
            {
                if (procLower.Contains(app))
                    return ("gaming", _getAppName(procName), title);
            }

            foreach (var app in _designApps)
            {
                if (procLower.Contains(app))
                    return ("design", _getAppName(procName), title);
            }

            if (titleLower.Contains("visual studio") || titleLower.Contains("debugging"))
                return ("coding", "VS Code", title);

            return ("work", _getAppName(procName), title);
        }
        catch
        {
            return ("idle", "Hanging Out", "Just hanging out");
        }
    }

    private string _cleanTitle(string title, string site)
    {
        string[] separators = { " - ", " | ", " — ", " – ", " :: " };
        foreach (var sep in separators)
        {
            int idx = title.LastIndexOf(sep);
            if (idx > 0)
            {
                string part = title.Substring(0, idx).Trim();
                if (part.Length > 2 && !part.ToLower().Contains(site.ToLower()))
                    return part;
            }
        }
        return title.Length > 100 ? title.Substring(0, 100) : title;
    }

    private string _getAppName(string procName)
    {
        string lower = procName.ToLower();
        
        if (lower.Contains("code") || lower.Contains("vscode") || lower.Contains("codium"))
            return "VS Code";
        if (lower.Contains("cursor")) return "Cursor";
        if (lower.Contains("devenv") || lower.Contains("visualstudio") || lower.Contains("msdev"))
            return "Visual Studio";
        if (lower.Contains("androidstudio") || lower.Contains("studio")) return "Android Studio";
        if (lower.Contains("intellij") || lower.Contains("idea")) return "IntelliJ IDEA";
        if (lower.Contains("pycharm")) return "PyCharm";
        if (lower.Contains("rider")) return "JetBrains Rider";
        if (lower.Contains("datagrip")) return "DataGrip";
        if (lower.Contains("webstorm")) return "WebStorm";
        if (lower.Contains("phpstorm")) return "PHPStorm";
        if (lower.Contains("goland")) return "GoLand";
        if (lower.Contains("clion")) return "CLion";
        if (lower.Contains("rubymine")) return "RubyMine";
        if (lower.Contains("appcode")) return "AppCode";
        if (lower.Contains("pycharm")) return "PyCharm";
        if (lower.Contains("sublime")) return "Sublime Text";
        if (lower.Contains("atom")) return "Atom";
        if (lower.Contains("brackets")) return "Brackets";
        if (lower.Contains("vim")) return "Vim";
        if (lower.Contains("emacs")) return "Emacs";
        if (lower.Contains("eclipse")) return "Eclipse";
        if (lower.Contains("netbeans")) return "NetBeans";
        if (lower.Contains("xcode")) return "Xcode";
        if (lower.Contains("unity")) return "Unity";
        if (lower.Contains("unreal")) return "Unreal Engine";
        if (lower.Contains("godot")) return "Godot";
        if (lower.Contains("blender")) return "Blender";
        if (lower.Contains("figma")) return "Figma";
        if (lower.Contains("photoshop")) return "Photoshop";
        if (lower.Contains("illustrator")) return "Illustrator";
        if (lower.Contains("premiere")) return "Premiere Pro";
        if (lower.Contains("afterfx") || lower.Contains("after effects")) return "After Effects";
        if (lower.Contains("davinci") || lower.Contains("resolve")) return "DaVinci Resolve";
        if (lower.Contains("obs")) return "OBS";
        if (lower.Contains("discord")) return "Discord";
        if (lower.Contains("slack")) return "Slack";
        if (lower.Contains("teams")) return "Microsoft Teams";
        if (lower.Contains("spotify")) return "Spotify";
        if (lower.Contains("steam")) return "Steam";
        if (lower.Contains("epicgames") || lower.Contains("epic")) return "Epic Games";
        if (lower.Contains("origin")) return "EA Origin";
        if (lower.Contains("uplay") || lower.Contains("ubisoft")) return "Ubisoft Connect";
        if (lower.Contains("battle.net") || lower.Contains("battlenet")) return "Battle.net";
        if (lower.Contains("chrome")) return "Chrome";
        if (lower.Contains("msedge") || lower.Contains("edge")) return "Microsoft Edge";
        if (lower.Contains("firefox")) return "Firefox";
        if (lower.Contains("brave")) return "Brave";
        if (lower.Contains("opera")) return "Opera";
        if (lower.Contains("notepad++")) return "Notepad++";
        if (lower.Contains("notepad")) return "Notepad";
        if (lower.Contains("powershell")) return "PowerShell";
        if (lower.Contains("cmd")) return "Command Prompt";
        if (lower.Contains("terminal")) return "Terminal";
        if (lower.Contains("git")) return "Git";
        if (lower.Contains("github")) return "GitHub";
        if (lower.Contains("docker")) return "Docker";
        if (lower.Contains("postman")) return "Postman";
        if (lower.Contains("insomnia")) return "Insomnia";
        if (lower.Contains("obsidian")) return "Obsidian";
        if (lower.Contains("notion")) return "Notion";
        if (lower.Contains("evernote")) return "Evernote";
        if (lower.Contains("facebook") || lower.Contains("fb")) return "Facebook";
        if (lower.Contains("instagram") || lower.Contains("ig")) return "Instagram";
        if (lower.Contains("twitter") || lower.Contains("x.com")) return "Twitter";
        if (lower.Contains("tiktok")) return "TikTok";
        if (lower.Contains("snapchat")) return "Snapchat";
        if (lower.Contains("linkedin")) return "LinkedIn";
        if (lower.Contains("reddit")) return "Reddit";
        if (lower.Contains("pinterest")) return "Pinterest";
        if (lower.Contains("youtube")) return "YouTube";
        if (lower.Contains("explorer")) return "File Explorer";
        
        return procName;
    }

    private void _updateUI((string type, string site, string content) activity)
    {
        string icon = _iconMap.GetValueOrDefault(activity.type, "🎯");
        _lblIcon.Text = icon;
        _lblActivityType.Text = activity.site;
        _lblActivityDetail.Text = activity.content;
        _updatePresence(activity);
        _log($"Activity detected: {activity.type} - {activity.site}");
    }

    private void _updatePresence((string type, string site, string content) activity)
    {
        if (_client == null || !_client.IsInitialized) return;

        string imageKey = activity.type switch
        {
            "coding" => "work",
            "work" => "work",
            "social" => "social",
            "idle" => "hangingout",
            "gaming" => "gaming",
            "design" => "design",
            "media" => "music",
            "anime" => "anime",
            "manga" => "manga",
            _ => "hangingout"
        };

        _presence.State = activity.type == "idle" ? null : activity.type;
        _presence.Details = activity.content;
        _presence.Assets = new Assets
        {
            LargeImageKey = imageKey,
            LargeImageText = activity.content
        };
        _presence.Timestamps = null;

        _client.SetPresence(_presence);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_minimizeToTray && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            _log("Minimized to tray");
        }
        else
        {
            _cleanup();
            base.OnFormClosing(e);
        }
    }
}