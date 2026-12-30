#pragma warning disable CA1416

using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace TBH_Trainer;

internal sealed partial class MainForm : Form
{
    private readonly GameMemory _mem = new();
    private AntiCheatPatcher? _patcher;
    private readonly TrainerBridge _bridge = new();
    private int _pid = -1;
    private bool _injected;

    // Controls
    private Label _lblStatus = null!;
    private Button _btnAttach = null!;
    private Button _btnBypass = null!;
    private Label _lblBypassStatus = null!;

    /// <summary>Left edge of the Ko-fi link; the header tag line has to stop before it.</summary>
    private const int KofiLeft = 424;

    private readonly ToolTip _tips = new() { AutoPopDelay = 20000, InitialDelay = 400, ReshowDelay = 120 };
    private GroupBox _grpSpeed = null!;
    private GroupBox _grpBoxes = null!;

    private CheckBox _chkSpeed = null!;
    private Panel _pnlSpeed = null!;
    private TrackBar _trkSpeed = null!;
    private Label _lblSpeedValue = null!;
    private TextBox _txtSpeed = null!;
    private Label _lblSpeedStatus = null!;
    private bool _suppressSlider;

    private Button _btnScanHeroes = null!;
    private HeroScanBridge? _heroScanBridge;
    private TextBox _txtHeroReport = null!;
    private ComboBox _cmbHeroIndex = null!;
    private ComboBox _cmbHeroStat = null!;
    private TextBox _txtHeroValue = null!;
    private Button _btnWriteHeroStat = null!;
    private Button _btnMaxHeroStats = null!;
    private Button _btnSelfCheck = null!;
    private CheckBox _chkOneHitKill = null!;
    private CheckBox _chkGodMode = null!;
    private CheckBox _chkAutoOpenBoxes = null!;
    private CheckBox _chkBagToStash = null!;
    private Button _btnBagToStashNow = null!;
    private CheckBox _chkAutoCorrode = null!;
    private Button _btnCorrodeNow = null!;
    private Button _btnSortStash = null!;
    // Polls the hook while "Corrode now" / "Sort stash" run (UI thread, so the channel is never shared).
    private System.Windows.Forms.Timer? _corrodeWatch;
    private System.Windows.Forms.Timer? _layoutWatch;
    // The Chest upgrades button is gone: writing the drop-chance upgrade up to +1,000,000%
    // measured the same as leaving it alone. `do chestupgrades` and `do chestread` still work
    // through the debug channel if it is ever worth re-testing.
    private Button _btnChestLog = null!;
    private Button _btnStashList = null!;
    private Button _btnSlotProbe = null!;
    private Button _btnMatMoveTest = null!;
    private Button _btnMetaDump = null!;

    private ItemScanBridge? _scanBridge;

    private TextBox _txtLog = null!;
    private Panel _header = null!;
    private TabControl _tabs = null!;

    // Detected game build
    private GameBuildProfile _buildProfile = GameBuildProfile.V1008;
    private bool _buildDetected;

    // === theme palette (cyber HUD, see HudControls.cs) ===
    private static readonly Color BgForm     = Hud.Bg;
    private static readonly Color BgInput    = Color.FromArgb(8, 12, 19);
    private static readonly Color BtnBg      = Hud.PanelHi;
    private static readonly Color AccentCyan = Hud.Cyan;
    private static readonly Color AccentPurp = Hud.Purple;
    private static readonly Color AccentDim  = Hud.CyanDim;
    private static readonly Color TextMain   = Hud.Text;
    private static readonly Color TextDim    = Hud.TextDim;
    private static readonly Color LogFore    = Color.FromArgb(110, 231, 200);

    private static readonly Bitmap? Logo = LoadEmbedded<Bitmap>("logo.png");

    /// <summary>
    /// itemKey -> display name, extracted once from the game's localisation bundles (see
    /// item_names.tsv). The item database only carries the key "ItemName_&lt;itemKey&gt;", and
    /// resolving that in the game would mean driving Unity's async localisation API for a
    /// table that does not change between patches.
    /// </summary>
    private static Dictionary<int, string> ItemNames => _itemNames ??= LoadItemNames();
    private static Dictionary<int, string>? _itemNames;

    private static Dictionary<int, string> LoadItemNames()
    {
        var map = new Dictionary<int, string>();
        try
        {
            var asm = System.Reflection.Assembly.GetExecutingAssembly();
            string? name = asm.GetManifestResourceNames()
                              .FirstOrDefault(n => n.EndsWith("item_names.tsv", StringComparison.Ordinal));
            if (name == null) return map;
            using var stream = asm.GetManifestResourceStream(name)!;
            using var reader = new StreamReader(stream, Encoding.UTF8);
            while (reader.ReadLine() is { } line)
            {
                if (line.Length == 0 || line[0] == '#') continue;
                int tab = line.IndexOf('\t');
                if (tab > 0 && int.TryParse(line[..tab], out int key))
                    map[key] = line[(tab + 1)..].Trim();
            }
        }
        catch { }
        return map;
    }

    /// <summary>Items whose name contains <paramref name="query"/>, or the one with that key.</summary>
    private static List<(int Key, string Name)> FindItemsByName(string query)
    {
        var hits = new List<(int, string)>();
        if (int.TryParse(query, out int exact))
        {
            if (ItemNames.TryGetValue(exact, out string? only)) hits.Add((exact, only));
            return hits;
        }
        foreach (var (key, name) in ItemNames)
            if (name.Contains(query, StringComparison.OrdinalIgnoreCase))
                hits.Add((key, name));
        hits.Sort((a, b) => a.Item1.CompareTo(b.Item1));
        return hits;
    }

    private static T? LoadEmbedded<T>(string endsWith) where T : class
    {
        var asm = typeof(MainForm).Assembly;
        var name = asm.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith(endsWith, StringComparison.OrdinalIgnoreCase));
        if (name == null) return null;
        using var s = asm.GetManifestResourceStream(name);
        if (s == null) return null;
        if (typeof(T) == typeof(Bitmap)) return new Bitmap(s) as T;
        if (typeof(T) == typeof(Icon)) return new Icon(s) as T;
        return null;
    }

    private static string DllPath => Path.Combine(AppContext.BaseDirectory, "TBHHook.dll");

    /// <summary>Speedhack ceiling; TBHHook clamps timeScale to the same value.</summary>
    // 20x stalled stages and got heroes killed on 1.3.0 even with god mode on; 5x is the
    // fastest that stays stable, and stranded monsters stop happening there at all.
    private const float MaxSpeed = 5f;
    private const float MinSpeed = 1f;   // below 1x would only slow the game down

    public MainForm()
    {
        InitializeComponent();
        InitializeTrayIcon();
        Shown += async (_, _) =>
        {
            await Updater.CheckAsync(this, Log, interactive: false);
            if (_startupDllPath != null)
                WarnIfUnsupportedBuild(_startupDiskBuild, _startupDllPath);

            StartAutoConnect();

            // Startup allocates far more than the trainer needs to sit idle; give it back once.
            var settle = new System.Windows.Forms.Timer { Interval = 60_000 };
            settle.Tick += (_, _) => { settle.Stop(); settle.Dispose(); TrimMemory(); };
            settle.Start();
        };
    }

    // Minimize hides the window to the notification area instead of the taskbar.
    private NotifyIcon _trayIcon = null!;

    /// <summary>
    /// Keeps the trainer out of Alt+Tab (and off the taskbar - Windows ties the two together;
    /// a window cannot have a taskbar button without also appearing in the switcher). The tray
    /// icon is always visible to make up for it.
    ///
    /// An invisible owner window does the same job and keeps the normal caption, but it made
    /// the form come up minimised and hidden, so this takes the plain route instead: Windows
    /// draws a tool window with a shorter title bar and no icon in it.
    /// </summary>
    protected override CreateParams CreateParams
    {
        get
        {
            const int WS_EX_TOOLWINDOW = 0x00000080;
            var cp = base.CreateParams;
            cp.ExStyle |= WS_EX_TOOLWINDOW;
            return cp;
        }
    }

    private void InitializeTrayIcon()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Show trainer", null, (_, _) => RestoreFromTray());
        menu.Items.Add("Hide to tray", null, (_, _) => HideToTray());
        menu.Items.Add("Check for updates", null, async (_, _) =>
        {
            RestoreFromTray();
            await Updater.CheckAsync(this, Log, interactive: true);
        });
        menu.Items.Add("Exit", null, (_, _) => Close());

        _trayIcon = new NotifyIcon
        {
            Icon = Icon ?? SystemIcons.Application,
            Text = "KEWI_TBH",
            ContextMenuStrip = menu,
            Visible = true,   // the window has no taskbar button now, so this is the way back
        };
        _trayIcon.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) RestoreFromTray(); };

        Resize += (_, _) =>
        {
            if (WindowState != FormWindowState.Minimized) return;
            HideToTray();
        };
    }

    /// <summary>Out of sight, still running. The tray icon is how it comes back.</summary>
    private void HideToTray()
    {
        Hide();
        TrimMemory();
    }

    private void RestoreFromTray()
    {
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    // Installed-build detection at startup, shown as a pop-up once the window is visible.
    private string? _startupDllPath;
    private GameBuildProfile? _startupDiskBuild;
    private bool _warnedBuild;

    /// <summary>
    /// Pop-up (once per session) when the installed game is not a fully supported build,
    /// so the trainer gets updated before anything is patched.
    /// </summary>
    private void WarnIfUnsupportedBuild(GameBuildProfile? build, string? dllPath)
    {
        if (_warnedBuild) return;
        List<string> disabled = build == null ? new() : DisabledFeatures(build);
        if (build != null && disabled.Count == 0) return;
        _warnedBuild = true;

        if (build == null)
        {
            string gameVersion = ReadGameVersion(dllPath) ?? "unknown";
            string supported = string.Join(", ", GameBuildProfile.All.Select(p => p.VersionLabel));
            MessageBox.Show(this,
                $"Taskbar Hero version {gameVersion} is not supported by this trainer.\n\n" +
                $"Supported builds: {supported}\n\n" +
                "The game was probably updated. Download the latest trainer release:\n" +
                Updater.ReleasesUrl + "\n\n" +
                "Until then, ACTk bypass and all item / hero features will refuse to run.",
                "Unsupported game version", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        else if (build.FromScan)
        {
            string gameVersion = ReadGameVersion(dllPath) ?? "unknown";
            MessageBox.Show(this,
                $"Taskbar Hero {gameVersion} is newer than this trainer, but the six ACTk detectors " +
                "were located by scanning the game, so:\n\n" +
                "  • ACTk bypass and Speedhack work\n" +
                "  • Hero stats, item spawn and the scans stay off until the offsets for this build " +
                "are verified\n\n" +
                "Check for a trainer update to get the rest back:\n" + Updater.ReleasesUrl,
                "New game version — partial support", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show(this,
                $"Taskbar Hero {build.VersionLabel} is supported except:\n\n" +
                string.Join("\n", disabled.Select(d => "  • " + d)),
                "Partially supported game version", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    /// <summary>Features that stay disabled on a detected build until its offsets are mapped.</summary>
    private static List<string> DisabledFeatures(GameBuildProfile build)
    {
        var list = new List<string>();
        if (!build.GameApiVerified) list.Add("Stash item spawn / export catalog");
        else if (!build.ItemScanSupported && !build.InventoryScanSupported) list.Add("Scan items (use Export catalog for itemKeys)");
        if (!build.HeroStatsVerified) list.Add("Hero stats (HP / Attack Speed lock)");
        return list;
    }

    /// <summary>Reads the game's Version.txt next to GameAssembly.dll (e.g. "1.2.4").</summary>
    private static string? ReadGameVersion(string? dllPath)
    {
        try
        {
            var dir = Path.GetDirectoryName(dllPath);
            if (dir == null) return null;
            var file = Path.Combine(dir, "Version.txt");
            return File.Exists(file) ? File.ReadAllText(file).Trim() : null;
        }
        catch { return null; }
    }

    /// <summary>
    /// Opens centred on DISPLAY1 rather than on the primary monitor. The trainer runs elevated,
    /// so nothing outside it can move its window afterwards - UIPI refuses SetWindowPos from a
    /// process at a lower integrity level - which makes the starting position the only one it
    /// will ever have. Falls back to the primary monitor on a single-screen machine.
    /// </summary>
    private void PlaceOnFirstMonitor()
    {
        var screen = Array.Find(Screen.AllScreens,
                         s => s.DeviceName.EndsWith("DISPLAY1", StringComparison.OrdinalIgnoreCase))
                     ?? Screen.PrimaryScreen;
        if (screen == null) return;
        var area = screen.WorkingArea;
        Location = new Point(area.X + Math.Max(0, (area.Width - Width) / 2),
                             area.Y + Math.Max(0, (area.Height - Height) / 2));
    }

    private void InitializeComponent()
    {
        Text = $"KEWI_TBH v{AppInfo.Version}";
        Size = new Size(584, 920);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        AutoScaleMode = AutoScaleMode.None;
        StartPosition = FormStartPosition.Manual;   // see PlaceOnFirstMonitor
        BackColor = BgForm;
        ForeColor = TextMain;
        Font = new Font("Segoe UI", 9.5f);
        try { Icon = LoadEmbedded<Icon>("icon.ico"); } catch { }

        PlaceOnFirstMonitor();

        _header = new Panel { Location = new Point(0, 0), Size = new Size(584, 76), BackColor = BgForm };
        _header.Paint += PaintHeader;

        // Support link, top right of the banner. Opens in the default browser.
        var lnkKofi = new LinkLabel
        {
            Text = "☕ Support on Ko-fi",
            Location = new Point(KofiLeft, 52), AutoSize = true,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            LinkColor = AccentCyan, ActiveLinkColor = AccentPurp, VisitedLinkColor = AccentCyan,
            LinkBehavior = LinkBehavior.HoverUnderline,
            BackColor = BgForm, Cursor = Cursors.Hand
        };
        lnkKofi.LinkClicked += (_, _) =>
        {
            try
            {
                Process.Start(new ProcessStartInfo("https://ko-fi.com/kewiv") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Log($"could not open the Ko-fi page: {ex.Message}");
            }
        };
        _header.Controls.Add(lnkKofi);

        // A tool window gets no minimize button from Windows (that is the price of staying out
        // of Alt+Tab), so hiding to the tray needs a control of its own.
        var btnHide = new HudButton
        {
            Text = "Hide to tray",
            Location = new Point(448, 10), Size = new Size(120, 26),
            BackColor = BtnBg, ForeColor = TextMain,
            Font = new Font(Hud.UiFamily, 8.5f, FontStyle.Bold)
        };
        btnHide.Click += (_, _) => HideToTray();
        _header.Controls.Add(btnHide);
        Controls.Add(_header);

        // === Tabs ===
        _tabs = new HudTabControl
        {
            Location = new Point(8, 84), Size = new Size(560, 618),
            DrawMode = TabDrawMode.OwnerDrawFixed, SizeMode = TabSizeMode.Fixed,
            ItemSize = new Size(270, 30), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };
        _tabs.DrawItem += OnDrawTab;
        var tabRuntime = new TabPage("ACTk bypass")   { BackColor = BgForm, ForeColor = TextMain };
        var tabHeroes  = new TabPage("Hero Stats") { BackColor = BgForm, ForeColor = TextMain };
        _tabs.TabPages.Add(tabRuntime);
        _tabs.TabPages.Add(tabHeroes);
        Controls.Add(_tabs);

        // Log must exist before the tab builders and startup detection call Log().
        var grpLog = new HudGroupBox
        {
            Text = "System log", Location = new Point(8, 710), Size = new Size(560, 150),
            ForeColor = AccentCyan, Font = new Font(Hud.UiFamily, 9, FontStyle.Bold)
        };
        _txtLog = new TextBox
        {
            Location = new Point(10, 24), Size = new Size(540, 116),
            Multiline = true, ScrollBars = ScrollBars.Vertical, ReadOnly = true,
            MaxLength = 0,   // default is 32767 chars, after which a TextBox silently drops new text
            BackColor = BgInput, ForeColor = LogFore,
            Font = new Font(Hud.MonoFamily, 8.5f), BorderStyle = BorderStyle.None
        };
        grpLog.Controls.Add(_txtLog);
        Controls.Add(grpLog);

        BuildRuntimeTab(tabRuntime);
        BuildHeroStatsTab(tabHeroes);
        DetectInstalledBuild();

        // Watch the channel rather than trusting it. Writes to a dead view are accepted
        // silently, which is indistinguishable from the trainer hanging.
        _bridgeWatch = new System.Windows.Forms.Timer { Interval = 4000 };
        _bridgeWatch.Tick += (_, _) => CheckBridgeAlive();
        _bridgeWatch.Start();

        // One line. The ACTK BYPASS tab hint lives in README.md now.
        Log(_startupDiskBuild != null ? $"Trainer ready (game build {_startupDiskBuild.VersionLabel})." : "Trainer ready.");

        // Local test channel. Starts on one machine only; silent everywhere else.
        _debug = new DebugServer(HandleDebugCommand);
        if (_debug.Start()) Log($"Debug channel open at {DebugServer.ChannelDir}.");
        else { _debug.Dispose(); _debug = null; }
    }

    private void BuildRuntimeTab(TabPage page)
    {
        int y = 8;

        // === 1. Connect ===
        var grp1 = MakeGroup(page, "1. Connect to Game", ref y, 100);
        _btnAttach = MakeBtn("Connect", 15, 22, 110);
        _btnAttach.Click += OnAttach;
        var btnLaunch = MakeBtn("Launch Game", 132, 22, 110);
        btnLaunch.Click += OnLaunchGame;
        _lblStatus = new Label { Text = "Disconnected", ForeColor = Color.FromArgb(255, 100, 100), Location = new Point(252, 27), AutoSize = true };
        // Known issue: closing the game while the hook is active can crash it on exit.
        var lblCloseNote = new Label
        {
            Text = "⚠ Press Disconnect before closing the game (otherwise the game may crash on exit).",
            ForeColor = Color.FromArgb(255, 200, 50), Location = new Point(15, 52), AutoSize = true,
            Font = new Font("Segoe UI", 8.5f)
        };
        _chkAutoConnect = new HudCheckBox
        {
            Text = "Auto connect when the game is running", Location = new Point(15, 74), AutoSize = true,
            ForeColor = TextMain, Checked = _settings.AutoConnect
        };
        _tips.SetToolTip(_chkAutoConnect,
            "Connects about 25 seconds after the game starts, and again when the game is restarted."
            + "\r\nPress Disconnect to stay disconnected until the next game start.");
        _chkAutoConnect.CheckedChanged += (_, _) => { _autoSkipPid = -1; SaveSettings(); };
        grp1.Controls.AddRange(new Control[] { _btnAttach, btnLaunch, _lblStatus, lblCloseNote, _chkAutoConnect });

        // === 2. Anti-Cheat Bypass ===
        var grp2 = MakeGroup(page, "2. Anti-Cheat Bypass (ACTk)", ref y, 55);
        _btnBypass = MakeBtn("Disable ACTk", 15, 22, 150);
        _btnBypass.Click += OnBypass;
        _btnBypass.Enabled = false;
        _lblBypassStatus = new Label { Text = "ACTk active", ForeColor = Color.FromArgb(255, 200, 50), Location = new Point(175, 27), AutoSize = true };
        grp2.Controls.AddRange(new Control[] { _btnBypass, _lblBypassStatus });

        // === 3. Game Speed (Speedhack) ===
        _grpSpeed = MakeGroup(page, "3. Game Speed (Speedhack)", ref y, 140);
        var grp3 = _grpSpeed;
        _chkSpeed = new HudCheckBox
        {
            Text = "Enable Speedhack", Location = new Point(15, 24), AutoSize = true,
            ForeColor = TextMain
        };
        _chkSpeed.CheckedChanged += OnSpeedToggle;
        grp3.Controls.Add(_chkSpeed);

        // All speed controls live in a panel that is hidden until Speedhack is enabled.
        _pnlSpeed = new Panel
        {
            Location = new Point(3, 48), Size = new Size(536, 88),
            BackColor = Hud.Panel, Visible = false
        };

        _trkSpeed = new TrackBar
        {
            Location = new Point(6, 0), Size = new Size(522, 45), BackColor = Hud.Panel,
            Minimum = (int)MinSpeed, Maximum = (int)MaxSpeed, Value = 1, TickFrequency = 1
        };
        _trkSpeed.ValueChanged += OnSpeedSlider;

        _pnlSpeed.Controls.Add(new Label { Text = "Speed:", Location = new Point(12, 55), AutoSize = true });
        _txtSpeed = MakeTxt(67, 52, 80);
        _txtSpeed.Text = "1.0";
        _txtSpeed.KeyDown += OnSpeedKeyDown;
        _txtSpeed.Leave += (_, _) => CommitTypedSpeed();
        _lblSpeedValue = new Label { Text = "Speed  1.00", Location = new Point(160, 54), AutoSize = true, ForeColor = AccentCyan, Font = new Font(Hud.MonoFamily, 10.5f, FontStyle.Bold) };
        _lblSpeedStatus = new Label { Text = $"({MinSpeed:0}x - {MaxSpeed:0}x  -  type and press Enter, or drag)", Location = new Point(265, 56), AutoSize = true, ForeColor = TextDim, Font = new Font(Hud.UiFamily, 8.5f) };

        _pnlSpeed.Controls.AddRange(new Control[] { _trkSpeed, _txtSpeed, _lblSpeedValue, _lblSpeedStatus });
        grp3.Controls.Add(_pnlSpeed);

        // === 4. Boxes & Stash (TBHHook + il2cpp) ===
        // "&&" because a lone & in a GroupBox caption is read as a keyboard mnemonic and eaten.
        _grpBoxes = MakeGroup(page, "4. Boxes && Stash", ref y, 151);
        var grp6 = _grpBoxes;

        // Opens stage boxes one at a time: box found -> wait 2s -> open -> 2s -> next.
        _chkAutoOpenBoxes = new HudCheckBox
        {
            Text = "Auto open boxes (every 2s)", Location = new Point(15, 26), AutoSize = true,
            ForeColor = TextMain, Checked = true
        };
        _chkAutoOpenBoxes.CheckedChanged += (_, _) => ApplyCombatToggle(16, _chkAutoOpenBoxes.Checked);

        // Empties the bag into the stash once it fills up, so boxes keep opening.
        // Materials go to the Material Stash tab (DLC) through the game's own move handler, and
        // to the ordinary stash when the tab is not owned or turns a material away. Gear is only
        // kept at level 90+ and lower gear stays in the bag.
        _chkBagToStash = new HudCheckBox
        {
            Text = "Bag → stash when full", Location = new Point(230, 26), AutoSize = true,
            ForeColor = TextMain, Checked = true
        };
        // The rules are too long for the caption, which ran past the edge of the group.
        _tips.SetToolTip(_chkBagToStash,
            "Materials go to the Material Stash tab (DLC) through the game's own move handler,"
            + "\r\nand to the ordinary stash when the tab is not owned or turns a material away."
            + "\r\nGear is only kept at level 90+ (relics always); lower gear stays in the bag.");
        _chkBagToStash.CheckedChanged += (_, _) => ApplyCombatToggle(33, _chkBagToStash.Checked);

        _btnBagToStashNow = MakeBtn("Empty bag now", 15, 56, 150);
        _btnBagToStashNow.Enabled = false;
        _btnBagToStashNow.Click += (_, _) => OnBagToStashNow();
        // Corrodes gear below lv90 in the bag now, without waiting for it to fill (asks first).
        _btnCorrodeNow = MakeBtn("Corrode < lv90 now", 175, 56, 150);
        _btnCorrodeNow.Enabled = false;
        _btnCorrodeNow.Click += (_, _) => OnCorrodeNow();
        _tips.SetToolTip(_btnCorrodeNow,
            "Corrodes every gear item of level 1-89 in the bag through the cube, lowest grade first,"
            + "\r\nfor contamination points. Deletes them for good. Relics and lv90+ are never touched."
            + "\r\nShows the count and asks before it starts; press again while it runs to stop.");

        // Moves what is already in the stash onto the tabs bag -> stash uses, then sorts each tab.
        _btnSortStash = MakeBtn("Sort stash by tabs", 335, 56, 150);
        _btnSortStash.Enabled = false;
        _btnSortStash.Click += (_, _) => OnSortStash();
        _tips.SetToolTip(_btnSortStash,
            "Tabs: weapons + armour 1 -> 4 -> 7, accessories 2 -> 5 -> 7, relics 3 -> 6 -> 7, everything else 7."
            + "\r\nMaterials in the stash go to the Material Stash (DLC) first when it takes them; each move is"
            + "\r\nchecked and the job stops on anything unexpected. Then the game's own sort runs on every tab.");

        // Off by default: corrosion deletes gear for good.
        _chkAutoCorrode = new HudCheckBox
        {
            Text = "Auto corrode gear < lv90 when the bag is full", Location = new Point(15, 92), AutoSize = true,
            ForeColor = TextMain, Checked = false
        };
        _tips.SetToolTip(_chkAutoCorrode,
            "When boxes stop opening and the bag is still full after bag -> stash,"
            + "\r\ncorrode 10 gear items of level 1-89 (lowest grade first). Game 1.3.2, 1.4.0, 1.4.2, 1.4.3 and 1.4.4.");
        _chkAutoCorrode.CheckedChanged += (_, _) => ApplyCombatToggle(72, _chkAutoCorrode.Checked);

        // Off by default for the same reason.
        _chkConnectClean = new HudCheckBox
        {
            Text = "On connect: empty bag, then corrode gear < lv90", Location = new Point(15, 118), AutoSize = true,
            ForeColor = TextMain, Checked = _settings.EmptyBagThenCorrodeOnConnect
        };
        _tips.SetToolTip(_chkConnectClean,
            "Runs once after every Connect: Empty bag now, then Corrode < lv90 now, then turns Auto corrode on."
            + "\r\nDeletes that gear for good, any grade. Relics and lv90+ are never touched."
            + "\r\nNothing is corroded when the bag could not be emptied.");
        _chkConnectClean.CheckedChanged += (_, _) => SaveSettings();

        _btnChestLog = MakeBtn("Chest log", 325, 56, 120);
        _btnChestLog.Enabled = false;
        _btnChestLog.Visible = false;   // debug only - still built, and still reachable from the debug channel
        _btnChestLog.Click += (_, _) => OnChestLog();
        // Read-only: lists every stash slot, so a before/after pair shows whether auto stash
        // ever lost or swapped anything.
        _btnStashList = MakeBtn("Stash list", 15, 88, 150);
        _btnStashList.Enabled = false;
        _btnStashList.Visible = false;   // debug only - still built, and still reachable from the debug channel
        _btnStashList.Click += (_, _) => OnStashList();
        // Read-only metadata probe (command 41) for the game's own move-to-Material-Stash path.
        _btnSlotProbe = MakeBtn("Slot action probe", 175, 88, 140);
        _btnSlotProbe.Enabled = false;
        _btnSlotProbe.Visible = false;   // debug only - still built, and still reachable from the debug channel
        _btnSlotProbe.Click += (_, _) => OnHookReport(41, "Slot action probe");

        // Moves ONE material from the bag into the Material Stash through the game's own move
        // handler (command 42) and reports before/after, so the path can be checked by eye.
        _btnMatMoveTest = MakeBtn("Test mat move (1)", 325, 88, 140);
        _btnMatMoveTest.Enabled = false;
        _btnMatMoveTest.Visible = false;   // debug only - still built, and still reachable from the debug channel
        _btnMatMoveTest.Click += (_, _) => OnHookReport(42, "Mat move test");

        // Metadata-only dump of every class / field / method (command 43), written next to
        // TBHHook.dll. Works on any build - it is how a new game build's RVAs get found.
        _btnMetaDump = MakeBtn("Dump metadata", 15, 120, 150);
        _btnMetaDump.Enabled = false;
        _btnMetaDump.Visible = false;   // debug only - still built, and still reachable from the debug channel
        _btnMetaDump.Click += (_, _) => OnMetadataDump();

        grp6.Controls.AddRange(new Control[] { _chkAutoOpenBoxes, _chkBagToStash, _btnBagToStashNow, _btnCorrodeNow, _btnSortStash, _chkAutoCorrode, _chkConnectClean, _btnChestLog, _btnStashList, _btnSlotProbe, _btnMatMoveTest, _btnMetaDump });

        LayoutSpeedGroup();   // starts unticked, so the speed box starts collapsed
    }

    /// <summary>
    /// The speed controls are only shown while Speedhack is on, and the group was left at its
    /// full height either way, so an empty box sat between sections 2 and 4. It now shrinks to
    /// the checkbox and section 4 follows it up.
    /// </summary>
    private void LayoutSpeedGroup()
    {
        const int open = 140, shut = 52;
        int want = _chkSpeed.Checked ? open : shut;
        if (_grpSpeed.Height == want) return;
        _grpBoxes.Top += want - _grpSpeed.Height;
        _grpSpeed.Height = want;
    }

    /// <summary>Finds the installed GameAssembly.dll and its build for the startup version pop-up.</summary>
    private void DetectInstalledBuild()
    {
        _startupDllPath = GameBuildProfile.FindInstalledGameAssembly();
        if (_startupDllPath == null)
        {
            Log("GameAssembly.dll not found in any Steam library — version check runs on Connect.");
            return;
        }
        _startupDiskBuild = GameBuildProfile.DetectFromDisk(_startupDllPath);
        if (_startupDiskBuild != null) return; // "Trainer ready" names it
        // Newer than this trainer: say up front whether the detector scan will carry it.
        var scan = ActkScanner.Scan(_startupDllPath);
        Log(scan.Ok
            ? $"Installed game build: unknown, but the ACTk detectors were found by scanning ({scan.Detail}) — " +
              "ACTk bypass and Speedhack will work on Connect."
            : $"Installed game build: unknown and the detector scan did not find them ({scan.Detail}).");
    }

    private void BuildHeroStatsTab(TabPage page)
    {
        page.Controls.Add(new Label
        {
            Text = "Enter a run with active heroes, connect to the game, then scan or apply a persistent lock.",
            Location = new Point(14, 14), AutoSize = true, ForeColor = TextDim,
            MaximumSize = new Size(515, 0)
        });

        _btnScanHeroes = MakeBtn("Scan active heroes", 14, 45, 160);
        _btnScanHeroes.Enabled = false;
        _btnScanHeroes.Click += OnScanHeroes;
        page.Controls.Add(_btnScanHeroes);

        _cmbHeroIndex = new SafeComboBox
        {
            Location = new Point(185, 48), Size = new Size(90, 25),
            DropDownStyle = ComboBoxStyle.DropDownList, BackColor = BgInput, ForeColor = TextMain
        };
        _cmbHeroIndex.Items.AddRange(["Hero 1", "Hero 2", "Hero 3"]);
        _cmbHeroIndex.SelectedIndex = 0;

        _cmbHeroStat = new SafeComboBox
        {
            Location = new Point(285, 48), Size = new Size(120, 25),
            DropDownStyle = ComboBoxStyle.DropDownList, BackColor = BgInput, ForeColor = TextMain
        };
        _cmbHeroStat.Items.AddRange(["HP Lock", "Attack Speed Lock", "Attack Dmg Lock", "Crit Chance Lock",
            "Crit Dmg Lock", "CDR Lock", "Armor Lock", "Move Speed Lock", "Cast Speed Lock",
            "Area of Effect Lock", "Skill Range Lock", "Projectile Count Lock", "Multistrike Lock",
            "Clear Hero Locks"]);
        _cmbHeroStat.SelectedIndex = 0;

        _txtHeroValue = MakeTxt(415, 48, 70);
        _txtHeroValue.Text = "2000000000";
        _btnWriteHeroStat = MakeBtn("Apply", 490, 45, 48);
        _btnWriteHeroStat.Enabled = false;
        _btnWriteHeroStat.Click += OnWriteHeroStat;
        page.Controls.AddRange(new Control[] { _cmbHeroIndex, _cmbHeroStat, _txtHeroValue, _btnWriteHeroStat });

        // Combat toggles: on by default, applied automatically on Connect.
        _chkOneHitKill = new HudCheckBox
        {
            Text = "One-hit kill (monsters at 1 HP)", Location = new Point(14, 84), AutoSize = true,
            ForeColor = TextMain, Checked = true
        };
        _chkOneHitKill.CheckedChanged += (_, _) => ApplyCombatToggle(12, _chkOneHitKill.Checked);
        _chkGodMode = new HudCheckBox
        {
            Text = "God mode (HP refill 33ms + Armor)", Location = new Point(280, 84), AutoSize = true,
            ForeColor = TextMain, Checked = true
        };
        _chkGodMode.CheckedChanged += (_, _) => ApplyCombatToggle(13, _chkGodMode.Checked);
        page.Controls.AddRange(new Control[] { _chkOneHitKill, _chkGodMode });

        _btnMaxHeroStats = MakeBtn("Max stats (all heroes)", 14, 108, 180);
        _btnMaxHeroStats.Enabled = false;
        _btnMaxHeroStats.Click += (_, _) => OnMaxHeroStats(true);
        Button btnClearMax = MakeBtn("Release", 200, 108, 70);
        btnClearMax.Click += (_, _) => OnMaxHeroStats(false);
        _btnSelfCheck = MakeBtn("Self-check", 278, 108, 92);
        _btnSelfCheck.Enabled = false;
        _btnSelfCheck.Click += (_, _) => OnSelfCheck();
        Label lblMax = new()
        {
            Text = "Atk Dmg/Spd, Crit, CDR, Armor, Move, Cast, AoE, Skill Range, Projectiles, Multistrike,"
                   + Environment.NewLine
                   + "Damage Reduction, Fire / Cold / Lightning / Chaos Resistance",
            Location = new Point(14, 140), AutoSize = true, ForeColor = TextDim,
            Font = new Font("Segoe UI", 8f)
        };
        page.Controls.AddRange(new Control[] { _btnMaxHeroStats, btnClearMax, _btnSelfCheck, lblMax });

        _txtHeroReport = new TextBox
        {
            Location = new Point(14, 162), Size = new Size(514, 410),
            Multiline = true, ScrollBars = ScrollBars.Both, WordWrap = false, ReadOnly = true,
            BackColor = BgInput, ForeColor = LogFore,
            Font = new Font(Hud.MonoFamily, 8.5f), BorderStyle = BorderStyle.FixedSingle
        };
        page.Controls.Add(_txtHeroReport);
    }

    private void OnDrawTab(object? sender, DrawItemEventArgs e)
    {
        var page = _tabs.TabPages[e.Index];
        bool selected = e.Index == _tabs.SelectedIndex;
        var g = e.Graphics;
        var r = e.Bounds;
        using (var bg = new SolidBrush(Hud.Bg)) g.FillRectangle(bg, Rectangle.Inflate(r, 2, 2));
        var plate = new Rectangle(r.X + 1, r.Y + 1, r.Width - 3, r.Height - 3);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using (var path = Hud.Chamfer(plate, 7))
        {
            using (var fill = new System.Drawing.Drawing2D.LinearGradientBrush(plate,
                       selected ? Hud.Mix(Hud.PanelHi, Hud.Cyan, 0.22f) : Hud.Panel,
                       selected ? Hud.PanelHi : Hud.Bg, 90f))
                g.FillPath(fill, path);
            using var edge = new Pen(selected ? Hud.Cyan : Hud.Line);
            g.DrawPath(edge, path);
        }
        if (selected)
        {
            // Glowing underline under the active tab.
            using var glow = new Pen(Color.FromArgb(90, Hud.Cyan), 4f);
            g.DrawLine(glow, plate.Left + 10, plate.Bottom - 1, plate.Right - 10, plate.Bottom - 1);
            using var line = new Pen(Hud.Cyan, 2f);
            g.DrawLine(line, plate.Left + 10, plate.Bottom - 1, plate.Right - 10, plate.Bottom - 1);
        }
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
        string label = (selected ? "▸ " : "") + page.Text.ToUpperInvariant();
        TextRenderer.DrawText(
            g, label, _tabs.Font, plate,
            selected ? Hud.Cyan : TextDim,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private GroupBox MakeGroup(Control parent, string text, ref int y, int height)
    {
        var g = new HudGroupBox
        {
            Text = text, Location = new Point(4, y), Size = new Size(544, height),
            ForeColor = AccentCyan, Font = new Font(Hud.UiFamily, 9, FontStyle.Bold)
        };
        parent.Controls.Add(g);
        y += height + 6;
        return g;
    }

    private Button MakeBtn(string text, int x, int y, int w)
    {
        return new HudButton
        {
            Text = text, Location = new Point(x, y), Size = new Size(w, 30),
            BackColor = BtnBg, ForeColor = TextMain, Font = new Font(Hud.UiFamily, 9, FontStyle.Bold)
        };
    }

    private TextBox MakeTxt(int x, int y, int w) => new()
    {
        Location = new Point(x, y), Width = w,
        BackColor = BgInput, ForeColor = AccentCyan,
        BorderStyle = BorderStyle.FixedSingle, Font = new Font(Hud.MonoFamily, 10, FontStyle.Bold)
    };

    private void PaintHeader(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        var rect = _header.ClientRectangle;

        using (var bg = new System.Drawing.Drawing2D.LinearGradientBrush(
            rect, Color.FromArgb(10, 16, 26), Color.FromArgb(30, 18, 52), 8f))
            g.FillRectangle(bg, rect);
        // HUD grid: faint cyan lines every 16 px, fading out toward the right.
        for (int gx = 0; gx < rect.Width; gx += 16)
        {
            int a = Math.Max(4, 22 - gx / 30);
            using var gp = new Pen(Color.FromArgb(a, Hud.Cyan));
            g.DrawLine(gp, gx, 0, gx, rect.Height);
        }
        for (int gy = 0; gy < rect.Height; gy += 16)
        {
            using var gp = new Pen(Color.FromArgb(14, Hud.Cyan));
            g.DrawLine(gp, 0, gy, rect.Width, gy);
        }

        int tx = 14;
        if (Logo != null)
        {
            const int sz = 58;
            g.DrawImage(Logo, new Rectangle(12, 9, sz, sz));
            tx = 12 + sz + 10;
        }

        using var titleFont = new Font("Segoe UI", 22, FontStyle.Bold);
        var titleRect = new Rectangle(tx, 4, 360, 44);
        using (var tb = new System.Drawing.Drawing2D.LinearGradientBrush(
            titleRect, AccentCyan, AccentPurp, 0f))
            g.DrawString("KEWI", titleFont, tb, tx, 6);

        float dw = g.MeasureString("KEWI", titleFont).Width;
        using var subFont = new Font("Segoe UI", 11, FontStyle.Bold);
        // Carries the wordmark's gradient on, picking up where KEWI leaves off.
        var subRect = new Rectangle((int)(tx + dw - 10), 18, 70, 22);
        using (var db = new System.Drawing.Drawing2D.LinearGradientBrush(
            subRect, AccentPurp, AccentCyan, 0f))
            g.DrawString("_TBH", subFont, db, tx + dw - 10, 20);

        using var tagFont = new Font("Segoe UI", 8.5f);
        // The Ko-fi link sits on this line too, so the tag has to end before it. The long form
        // is drawn when it fits and the short one otherwise, rather than being cut off mid-word
        // the way the full build list was.
        int room = KofiLeft - tx - 10;
        string tag = $"Taskbar Hero 1.00.08–1.00.09, 1.2.4–1.4.4   •   ACTk + Speed + Hero + Stash";
        if (g.MeasureString(tag, tagFont).Width > room)
            tag = "Taskbar Hero 1.00.08–1.4.4   •   ACTk + Speed + Hero + Stash";
        if (g.MeasureString(tag, tagFont).Width > room)
            tag = "ACTk + Speed + Hero + Stash";
        using (var tg = new SolidBrush(TextDim))
            g.DrawString(tag, tagFont, tg, tx, 50);

        // Base line: a glow band under a crisp neon line, with a brighter segment on the left.
        using (var glow = new Pen(Color.FromArgb(60, Hud.Cyan), 5))
            g.DrawLine(glow, 0, rect.Height - 2, rect.Width, rect.Height - 2);
        using (var pen = new Pen(Hud.CyanDim, 1))
            g.DrawLine(pen, 0, rect.Height - 2, rect.Width, rect.Height - 2);
        using (var hot = new System.Drawing.Drawing2D.LinearGradientBrush(
                   new Rectangle(0, rect.Height - 3, rect.Width, 3), Hud.Cyan, Hud.Purple, 0f))
            g.FillRectangle(hot, 0, rect.Height - 3, rect.Width * 2 / 3, 2);
    }

    // The log used to grow for the whole session - a trainer left open overnight ends up with
    // a TextBox holding megabytes of text that it still has to lay out and scroll. The oldest
    // half is dropped once it gets long. (MaxLength is set to 0 as well, but only for good
    // measure: AppendText is not subject to it, so the old log was never actually truncated.)
    private const int LogTrimAt = 24000;

    private System.Windows.Forms.Timer? _bridgeWatch;
    private bool _bridgeWasAlive;

    /// <summary>
    /// Says it out loud when the channel to the hook dies, and reconnects if the game is still
    /// there. Without this the buttons stay enabled and do nothing.
    /// </summary>
    private void CheckBridgeAlive()
    {
        if (!_bridge.IsConnected) { _bridgeWasAlive = false; return; }

        bool alive = _bridge.IsAlive();
        if (alive) { _bridgeWasAlive = true; return; }
        if (!_bridgeWasAlive) return;          // already reported; do not repeat every tick

        _bridgeWasAlive = false;
        Log("WARNING: the hook stopped answering - the game was probably restarted.");
        _bridge.Drop();
        _injected = false;

        bool gameGone = true;
        try { gameGone = _pid < 0 || Process.GetProcessById(_pid).HasExited; } catch { }
        Log(gameGone
            ? "  Press Connect once the game is running again."
            : "  Reconnecting...");
        if (!gameGone && EnsureSpeedReady())
        {
            Log("  Reconnected.");
            _bridgeWasAlive = true;
        }
    }

    private DebugServer? _debug;

    /// <summary>
    /// One line in, one block of text out. Everything that touches the UI or the bridge is
    /// marshalled onto the UI thread, because the channel runs on a background task.
    /// </summary>
    private string HandleDebugCommand(string request)
    {
        string[] parts = request.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        string cmd = parts.Length > 0 ? parts[0].ToLowerInvariant() : string.Empty;
        string arg = parts.Length > 1 ? parts[1].Trim() : string.Empty;

        switch (cmd)
        {
            case "ping":
                return "pong " + AppInfo.Version;

            case "log":
            {
                int want = int.TryParse(arg, out int n) && n > 0 ? n : 80;
                lock (_logRing)
                    return string.Join("\n", _logRing.Reverse().Take(want).Reverse());
            }

            case "status":
                return RunOnUi(DescribeStatus);

            case "do":
                return RunOnUi(() => RunDebugAction(arg));

            case "help":
            default:
                return "commands: ping | log [lines] | status | do <action> | help\n" +
                       "actions:\n" +
                       "  game     attach | bypass | onehit on|off | godmode on|off\n" +
                       "  heroes   maxstats | clearmax | scanheroes | herolayout\n" +
                       "  items    bagstash | invscan | stashlist | finditem <name> | spawn <key> [n]\n" +
                       "  chests   chestlog | chestupgrades | chestread\n" +
                       "  checks   selfcheck | speedwatch [secs] [speed]\n" +
                       "  material pull <stashSlot> | matmove | slotprobe\n" +
                       "           mattest <slot> | matadd <slot> [1|2] [bag]";
        }
    }

    private string RunOnUi(Func<string> fn)
    {
        if (!InvokeRequired) return fn();
        string result = string.Empty;
        Invoke(() => { try { result = fn(); } catch (Exception ex) { result = "ERROR " + ex.Message; } });
        return result;
    }

    private string DescribeStatus()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"version      {AppInfo.Version}");
        sb.AppendLine($"build        {(_buildDetected ? _buildProfile.VersionLabel : "not detected")}");
        sb.AppendLine($"game api     {(GameApiAllowed ? "allowed" : "off for this build")}");
        sb.AppendLine($"bridge       {(_bridge.IsConnected ? "connected" : "not connected")}");
        sb.AppendLine($"stash api    {(_bridge.StashResolved ? "resolved" : "not resolved")}");
        sb.AppendLine($"matstash dlc rva 0x{_buildProfile.MatStashDlcRva:X}");
        return sb.ToString().TrimEnd();
    }

    /// <summary>Presses one of the trainer's own buttons. The log carries the result.</summary>
    private string RunDebugAction(string action)
    {
        string[] bits = action.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        string verb = bits.Length > 0 ? bits[0].ToLowerInvariant() : string.Empty;
        string arg = bits.Length > 1 ? bits[1].Trim() : string.Empty;
        switch (verb)
        {
            case "attach":        OnAttach(this, EventArgs.Empty); return "attach requested";
            case "bypass":        OnBypass(this, EventArgs.Empty); return "bypass requested";
            case "bagstash":      OnBagToStashNow();      return "bag -> stash requested";
            case "chestlog":      OnChestLog();           return "chest log requested";
            case "chestupgrades": OnChestUpgrades();      return "chest upgrades requested";
            case "droptap":
            {
                _heroScanBridge ??= new HeroScanBridge();
                if (!_heroScanBridge.TryConnect(3000)) return "hook channel missing";
                return _heroScanBridge.WriteValue(69, 0, 0f, timeoutMs: 15000)?.Trim() ?? "timed out";
            }
            case "accptr":
            {
                _heroScanBridge ??= new HeroScanBridge();
                if (!_heroScanBridge.TryConnect(3000)) return "hook channel missing";
                return _heroScanBridge.WriteValue(68, 0, 0f, timeoutMs: 15000)?.Trim() ?? "timed out";
            }
            case "chestread":
            {
                _heroScanBridge ??= new HeroScanBridge();
                if (!_heroScanBridge.TryConnect(3000)) return "hook channel missing";
                return _heroScanBridge.WriteValue(34, 0, 0f, timeoutMs: 15000)?.Trim() ?? "timed out";
            }
            case "scanheroes":    OnScanHeroes(this, EventArgs.Empty); return "hero scan requested";
            case "maxstats":      OnMaxHeroStats(true);   return "max stats requested";
            case "clearmax":      OnMaxHeroStats(false);  return "clear max requested";
            case "selfcheck":     OnSelfCheck();          return "self check requested";
            case "herolayout":    OnDumpHeroLayout();     return "hero layout dump requested";
            case "invscan":       RunInventoryScan();     return "inventory scan requested";
            case "matadd":
            {
                // Command 61: offer one stash slot to a Material Stash adder candidate.
                // "do matadd <stash slot> [1|2]" - 1 = kbx, 2 = kby.
                string[] a = arg.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (a.Length < 1 || !int.TryParse(a[0], out int mslot) || mslot < 0)
                    return "usage: do matadd <stash slot> [1=kbx|2=kby]";
                int which = a.Length > 1 && int.TryParse(a[1], out int w) ? w : 1;
                _heroScanBridge ??= new HeroScanBridge();
                if (!_heroScanBridge.TryConnect(3000)) return "hook channel missing";
                // 61 = the slot is in the stash, 62 = it is in the bag.
                bool fromBag = a.Length > 2 && a[2].Equals("bag", StringComparison.OrdinalIgnoreCase);
                return _heroScanBridge.WriteValue(fromBag ? 62 : 61, mslot, which, timeoutMs: 30000)?.Trim()
                       ?? "material stash adder test timed out";
            }
            case "finditem":
            {
                // Name lookup, done in the trainer against the extracted name table.
                if (arg.Length == 0) return "usage: do finditem <name or key>";
                var hits = FindItemsByName(arg);
                if (hits.Count == 0) return $"no item matches \"{arg}\" ({ItemNames.Count} names loaded)";
                var sb = new System.Text.StringBuilder();
                foreach (var (key, name) in hits.Take(40)) sb.AppendLine($"{key}\t{name}");
                if (hits.Count > 40) sb.AppendLine($"... {hits.Count} matches, showing 40");
                return sb.ToString().TrimEnd();
            }
            case "spawn":
            {
                // Command 25. A spawned item is flagged by the game and cannot be sold.
                string[] sp = arg.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (sp.Length < 1 || !int.TryParse(sp[0], out int spawnKey) || spawnKey <= 0)
                    return "usage: do spawn <itemKey> [count]";
                int count = sp.Length > 1 && int.TryParse(sp[1], out int c) ? c : 1;
                _heroScanBridge ??= new HeroScanBridge();
                if (!_heroScanBridge.TryConnect(3000)) return "hook channel missing";
                return _heroScanBridge.WriteValue(65, spawnKey, count, timeoutMs: 30000)?.Trim()
                       ?? "spawn timed out";
            }
            case "speedwatch":
            {
                // Command 66: sample the heroes for N seconds while the speed is up.
                // "do speedwatch <secs> [speed]". A speed given here is driven by the hook for
                // the watch window only, so the 20x failure can be reproduced on purpose.
                string[] sw = arg.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                int secs = sw.Length > 0 && int.TryParse(sw[0], out int sv) && sv >= 3 ? sv : 15;
                int speed = sw.Length > 1 && int.TryParse(sw[1], out int sp) && sp > 0 ? sp : 0;
                _heroScanBridge ??= new HeroScanBridge();
                if (!_heroScanBridge.TryConnect(3000)) return "hook channel missing";
                return _heroScanBridge.WriteValue(66, speed, secs, timeoutMs: (secs + 25) * 1000)?.Trim()
                       ?? "speed watch timed out";
            }
            case "itemsearch":
            {
                // Command 64: search the game's item database by name or key.
                if (arg.Length == 0) return "usage: do itemsearch <name or key>";
                _heroScanBridge ??= new HeroScanBridge();
                if (!_heroScanBridge.TryConnect(3000)) return "hook channel missing";
                return _heroScanBridge.RunQuery(64, arg)?.Trim() ?? "item search timed out";
            }
            case "onehit":
            case "godmode":
            {
                // Commands 12 and 13. Needed to tell whether a symptom belongs to a feature:
                // turning one off and watching is the only honest way to attribute it.
                bool want = !arg.Equals("off", StringComparison.OrdinalIgnoreCase);
                _heroScanBridge ??= new HeroScanBridge();
                if (!_heroScanBridge.TryConnect(3000)) return "hook channel missing";
                int cmd = verb == "onehit" ? 12 : 13;
                return _heroScanBridge.WriteValue(cmd, 0, want ? 1f : 0f, timeoutMs: 15000)?.Trim()
                       ?? "toggle timed out";
            }
            case "pull":
            {
                // Command 63: move one stash slot into the first free bag slot.
                if (!int.TryParse(arg, out int pslot) || pslot < 0) return "usage: do pull <stash slot>";
                _heroScanBridge ??= new HeroScanBridge();
                if (!_heroScanBridge.TryConnect(3000)) return "hook channel missing";
                return _heroScanBridge.WriteValue(63, pslot, 0f, timeoutMs: 30000)?.Trim()
                       ?? "pull timed out";
            }
            case "matmove":
            {
                // Command 42: one material out of the bag through the game's own move handler,
                // the path that actually lands in the tab. The buttons had this and the debug
                // channel did not, which is how it went untested from here.
                _heroScanBridge ??= new HeroScanBridge();
                if (!_heroScanBridge.TryConnect(3000)) return "hook channel missing";
                return _heroScanBridge.WriteValue(42, 0, 0f, timeoutMs: 30000)?.Trim()
                       ?? "mat move timed out";
            }
            case "slotprobe":
            {
                // Command 41: every move type tried against one slot, written to a file.
                _heroScanBridge ??= new HeroScanBridge();
                if (!_heroScanBridge.TryConnect(3000)) return "hook channel missing";
                return _heroScanBridge.WriteValue(41, 0, 0f, timeoutMs: 30000)?.Trim()
                       ?? "slot probe timed out";
            }
            case "mattest":
            {
                // Command 60: move one stash slot into the Material Stash and straight back.
                if (!int.TryParse(arg, out int slot) || slot < 0) return "usage: do mattest <stash slot>";
                _heroScanBridge ??= new HeroScanBridge();
                if (!_heroScanBridge.TryConnect(3000)) return "hook channel missing";
                return _heroScanBridge.WriteValue(60, slot, 0f, timeoutMs: 30000)?.Trim()
                       ?? "material stash test timed out";
            }
            case "stashlist":
            {
                // Command 19 is the hook's read-only stash listing; it has no button of its own.
                _heroScanBridge ??= new HeroScanBridge();
                if (!_heroScanBridge.TryConnect(3000)) return "hook channel missing";
                return _heroScanBridge.WriteValue(19, 0, 0f, timeoutMs: 20000)?.Trim()
                       ?? "stash list timed out";
            }
            default:              return "unknown action: " + action;
        }
    }

    private void Log(string msg)
    {
        if (_txtLog == null) return;
        string line = $"[{DateTime.Now:HH:mm:ss}] {msg}\r\n";
        if (_txtLog.InvokeRequired) _txtLog.Invoke(() => AppendLog(line));
        else AppendLog(line);
    }

    // The TextBox is trimmed to keep the trainer's footprint down, and its handle does not
    // even exist until its tab is shown, so the debug channel reads this ring instead.
    private readonly Queue<string> _logRing = new();
    private const int LogRingLines = 600;

    private void AppendLog(string line)
    {
        lock (_logRing)
        {
            _logRing.Enqueue(line.TrimEnd('\r', '\n'));
            while (_logRing.Count > LogRingLines) _logRing.Dequeue();
        }

        if (_txtLog.TextLength + line.Length > LogTrimAt)
        {
            string text = _txtLog.Text;
            int cut = text.IndexOf('\n', text.Length / 2);
            _txtLog.Text = cut >= 0 ? text[(cut + 1)..] : string.Empty;
        }
        _txtLog.AppendText(line);
    }

    /// <summary>
    /// Hands the working set back to Windows. The pages are still ours and come back on the
    /// next touch - this only stops an idle trainer sitting on ~100 MB of resident memory
    /// while the game and everything else fight over what is left.
    /// </summary>
    private static void TrimMemory()
    {
        // Off the UI thread, and without WaitForPendingFinalizers. Both callers (the tray
        // minimize handler and the startup timer) run on the UI thread, and a finalizer that
        // needs to marshal back to that thread would then deadlock it - a WinForms hang, not a
        // crash, which is what the first version risked. Neither GC.Collect nor EmptyWorkingSet
        // needs the UI thread, so none of this belongs there.
        ThreadPool.QueueUserWorkItem(_ =>
        {
            try
            {
                GC.Collect();
                EmptyWorkingSet(Process.GetCurrentProcess().Handle);
            }
            catch { }
        });
    }

    [DllImport("psapi.dll", SetLastError = true)]
    private static extern bool EmptyWorkingSet(IntPtr hProcess);

    private void OnAttach(object? sender, EventArgs e)
    {
        if (_mem.IsAttached)
        {
            StopConnectClean();
            _corrodeWatch?.Stop();
            _autoSkipPid = _pid;     // stay disconnected from this game until it is restarted
            _bridge.SetSpeed(false, 1.0f);
            _bridge.Pause();
            Thread.Sleep(150);   // let the hook finish its current step before we let go
            _bridge.Dispose();
            _scanBridge?.Dispose();
            _scanBridge = null;
            _heroScanBridge?.Dispose();
            _heroScanBridge = null;
            _mem.Detach();
            _patcher = null;
            _pid = -1;
            _injected = false;
            _btnAttach.Text = "Connect";
            _lblStatus.Text = "Disconnected";
            _lblStatus.ForeColor = Color.FromArgb(255, 100, 100);
            _btnBypass.Enabled = false;
            _chkSpeed.Checked = false;
            _pnlSpeed.Visible = false;
            _btnScanHeroes.Enabled = false;
            _btnWriteHeroStat.Enabled = false;
            _btnMaxHeroStats.Enabled = false;
            _btnSelfCheck.Enabled = false;
        SetGameApiControlsEnabled(false);
            Log("Disconnected. The hook is idle now — it is safe to close the game.");
            return;
        }

        // Auto-select the game when exactly one TaskBarHero process is running;
        // otherwise (none, several, or attach failed) fall back to the manual picker.
        int pid = FindGamePid();
        if (pid < 0 || !_mem.AttachToPid(pid))
        {
            if (pid < 0) Log("TaskBarHero not found automatically — pick the game process.");
            using var picker = new ProcessPickerForm();
            if (picker.ShowDialog(this) != DialogResult.OK || picker.SelectedPid < 0)
            {
                Log("Process selection cancelled.");
                return;
            }
            pid = picker.SelectedPid;
            if (!_mem.AttachToPid(pid)) pid = -1;
        }

        if (pid >= 0)
        {
            _pid = pid;

            var gaPath = GameBuildProfile.ResolveDllPath(_mem, _startupDllPath);
            var detected = GameBuildProfile.DetectForAttach(_mem, gaPath);
            _buildDetected = detected != null;
            if (detected != null)
            {
                _buildProfile = detected;
                if (_buildProfile.FromScan)
                {
                    Log("Unknown game build — located the ACTk detectors by scanning GameAssembly.dll " +
                        $"({GameBuildProfile.LastScanDetail}).");
                    Log("  ACTk bypass and Speedhack work. Hero stats, item spawn and scans stay off " +
                        "until the offsets for this build are verified.");
                }
                foreach (var feature in DisabledFeatures(_buildProfile))
                    Log($"  Not available on {_buildProfile.VersionLabel}: {feature}.");
            }
            else
            {
                _buildProfile = GameBuildProfile.V1008;
                Log($"WARNING: Unknown game build — none of {string.Join(" / ", GameBuildProfile.All.Select(p => p.VersionLabel))} matched.");
                Log("  ACTk will refuse to patch (signature check). Game-API features are disabled.");
                Log("  Update GameBuildProfile from an Il2CppDumper dump (see README.md).");
            }
            WarnIfUnsupportedBuild(detected, gaPath);

            _patcher = new AntiCheatPatcher(_mem, _buildProfile, gaPath);
            _btnAttach.Text = "Disconnect";
            _lblStatus.Text = $"Connected: {_mem.ProcessName} | GA @ 0x{_mem.GameAssemblyBase.ToInt64():X}";
            _lblStatus.ForeColor = Color.FromArgb(100, 255, 100);
            _btnBypass.Enabled = true;
            // Unverified builds get a metadata-only layout dump instead of the live hero scan.
            _btnScanHeroes.Enabled = true;
            _btnScanHeroes.Text = HeroApiAllowed ? "Scan active heroes" : "Dump hero layout";
            _btnWriteHeroStat.Enabled = HeroApiAllowed;
            _btnMaxHeroStats.Enabled = HeroApiAllowed;
            _btnSelfCheck.Enabled = true;
            _btnMetaDump.Enabled = true;
            SetGameApiControlsEnabled(GameApiAllowed);
            Log($"Connected: PID {_pid}, game build {(_buildDetected ? _buildProfile.VersionLabel : "unknown")}.");
            _autoSetupTries = 0;
            AutoSetupAfterConnect();
            StartConnectClean();
        }
        else
        {
            Log("ERROR: could not attach (process has no GameAssembly.dll?).");
            Log("  Make sure the trainer runs as Administrator.");
        }
    }

    /// <summary>PID of the single running TaskBarHero process, or -1 if none / ambiguous.</summary>
    private const string SteamAppId = "3678970";

    /// <summary>Starts the game through Steam (keeps Steam overlay / cloud saves working).</summary>
    private void OnLaunchGame(object? sender, EventArgs e)
    {
        if (FindGamePid() >= 0 || System.Diagnostics.Process.GetProcessesByName("TaskBarHero").Length > 0)
        {
            Log("Taskbar Hero is already running — press Connect.");
            return;
        }
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo($"steam://rungameid/{SteamAppId}")
            {
                UseShellExecute = true,
            });
            Log(_chkAutoConnect.Checked
                ? "Launching Taskbar Hero through Steam… the trainer connects by itself once it has loaded."
                : "Launching Taskbar Hero through Steam… press Connect once you are in the game.");
        }
        catch (Exception ex)
        {
            Log($"Could not launch the game through Steam: {ex.Message}");
        }
    }

    private static int FindGamePid()
    {
        var procs = System.Diagnostics.Process.GetProcessesByName("TaskBarHero");
        try { return procs.Length == 1 ? procs[0].Id : -1; }
        finally { foreach (var p in procs) p.Dispose(); }
    }

    /// <summary>
    /// One-click setup on Connect: ACTk bypass → inject hook → immortal heroes
    /// (HP + Attack Speed locks, re-applied by the hook every ~0.2s).
    /// Only on a detected build with verified hero offsets; ACTk must be fully bypassed first.
    /// </summary>
    private void AutoSetupAfterConnect()
    {
        if (!HeroApiAllowed) return;
        // Quiet while it runs: each step adds to _setupOn and only failures print in full,
        // then one summary line. The buttons still print their whole reports.
        _setupOn = new List<string>();
        _setupHeroes = "";
        try
        {
            if (!RunBypass())
            {
                Log("Auto setup stopped: ACTk bypass incomplete.");
                return;
            }
            if (!EnsureSpeedReady()) return;
            if (!AutoApplyHeroLocks()) return;
            Log($"Auto setup done: ACTk off, hook in{_setupHeroes} | ON: {string.Join(", ", _setupOn)}.");
        }
        finally
        {
            _setupOn = null;
        }
    }

    /// <summary>Non-null while Connect's auto setup runs (quiet mode): names of what got turned on.</summary>
    private List<string>? _setupOn;
    private string _setupHeroes = "";

    private void OnBypass(object? sender, EventArgs e) => RunBypass();

    /// <returns>True when every ACTk detector is neutralized.</returns>
    private bool RunBypass()
    {
        if (_patcher == null) return false;

        var report = _patcher.PatchDetectors();
        int ok = report.Count(r => r.ok);
        bool quiet = _setupOn != null && ok == report.Count;
        if (!quiet)
        {
            Log($"--- ACTk Bypass: {ok}/{report.Count} detectors neutralized ---");
            foreach (var (name, success, detail) in report)
                Log($"  [{(success ? "OK" : "SKIP")}] {name} - {detail}");
        }

        if (ok == report.Count)
        {
            _lblBypassStatus.Text = "ACTk DISABLED (verified)";
            _lblBypassStatus.ForeColor = Color.FromArgb(100, 255, 100);
            if (!quiet)
            {
                Log("All detectors neutralized, including SpeedHackDetector.");
                Log("--- ACTk Bypass: end ---");
            }
            return true;
        }
        else if (ok > 0)
        {
            _lblBypassStatus.Text = $"ACTk PARTIAL ({ok}/{report.Count})";
            _lblBypassStatus.ForeColor = Color.FromArgb(255, 200, 50);
            Log("WARNING: some patches failed. Run as Administrator.");
        }
        else
        {
            _lblBypassStatus.Text = "ACTk active (failed)";
            _lblBypassStatus.ForeColor = Color.FromArgb(255, 100, 100);
            Log("ERROR: no patch applied.");
        }
        Log("--- ACTk Bypass: end ---");
        return false;
    }

    /// <summary>Injects TBHHook.dll (once) and connects the shared-memory bridge.</summary>
    private bool EnsureSpeedReady()
    {
        if (_bridge.IsConnected) return true;
        if (_pid < 0) { Log("Connect to the game first."); return false; }

        if (!_injected)
        {
            bool quiet = _setupOn != null;
            if (!quiet) Log($"Injecting TBHHook.dll into PID {_pid}...");
            var (ok, msg) = Injector.Inject(_pid, DllPath);
            if (!quiet || !ok) Log($"  {msg}");
            if (!ok) return false;
            _injected = true;
        }

        if (!_bridge.Connect())
        {
            Log("ERROR: injected DLL did not create the shared channel.");
            return false;
        }

        if (!_bridge.WaitHeartbeat())
        {
            Log("ERROR: DLL is loaded but its worker thread is not responding.");
            return false;
        }

        _bridge.PublishBuildProfile(_buildProfile, allowGameApi: GameApiAllowed);

        if (_setupOn == null)
            Log($"Bridge connected. build={_buildProfile.VersionLabel} il2cpp={_bridge.Il2CppReady}, Time={_bridge.TimeResolved}, Stash={_bridge.StashResolved}.");
        if (!_bridge.TimeResolved)
            Log("WARNING: UnityEngine.Time::set_timeScale not resolved; speed may not apply.");
        // Normal right after Connect (the game is still loading); it resolves by itself.
        if (GameApiAllowed && !_bridge.StashResolved && _setupOn == null)
            Log("Stash API not resolved yet; bag → stash starts working once the game is fully loaded.");
        return true;
    }

    /// <summary>Stash / item / hero features need a detected build with verified game-API offsets.</summary>
    private bool GameApiAllowed => _buildDetected && _buildProfile.GameApiVerified;

    /// <summary>Hero Stats need only the verified Unit / health-controller offsets.</summary>
    private bool HeroApiAllowed => _buildDetected && _buildProfile.HeroStatsVerified;

    private bool EnsureGameApiAllowed(string feature, bool heroOnly = false)
    {
        if (heroOnly ? HeroApiAllowed : GameApiAllowed) return true;
        Log(_buildDetected
            ? $"{feature}: not supported on game build {_buildProfile.VersionLabel} yet (offsets not verified)."
            : $"{feature}: disabled — game build was not recognised.");
        return false;
    }

    private void SetGameApiControlsEnabled(bool enabled)
    {
        _btnBagToStashNow.Enabled = enabled && _buildProfile.SlotMoveRva > 0;
        // The cube path is mapped for 1.3.2, 1.4.0 (tested on one lv80 item 2026-12-18) and 1.4.2 (dry run only).
        bool cubeMapped = _buildProfile.BuildId is 10302 or 10400 or 10402 or 10403 or 10404;
        _btnCorrodeNow.Enabled = enabled && cubeMapped && _buildProfile.SlotMoveRva > 0;
        _chkAutoCorrode.Enabled = enabled && cubeMapped;
        _btnSortStash.Enabled = enabled && _buildProfile.SlotMoveRva > 0;
        _btnChestLog.Enabled = enabled && _buildProfile.BoxCountRva > 0;
        _btnStashList.Enabled = enabled && _buildProfile.SlotUidRva > 0;
        _btnSlotProbe.Enabled = enabled;
        _btnMatMoveTest.Enabled = enabled && _buildProfile.SlotMoveRva > 0;
    }

    private void LogCatalogPreview(string report, int maxLines)
    {
        int n = 0;
        foreach (string raw in report.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("===")) continue;
            if (line.StartsWith("ITEM "))
            {
                Log(line);
                if (++n >= maxLines) break;
            }
        }
        if (n >= maxLines)
            Log("  … (see saved file for full list)");
    }

    // The five values the auto setup used to write by hand are gone: it applies Max stats now,
    // which covers them and the stats they left out. The hook owns those numbers (kMaxAttackDamage
    // and friends in dllmain.cpp), so there is one place to change them instead of two.
    // Live armor is ~9k-90k; stay under the hook's 1e7 re-apply sanity limit.
    private const float GodModeArmorValue = 5_000_000f;

    /// <summary>
    /// Runs when Speedhack is enabled: scans the active heroes, then applies persistent
    /// HP (current + max) and Attack Speed locks to every hero slot.
    /// </summary>
    private bool AutoApplyHeroLocks()
    {
        if (!HeroApiAllowed) return false;

        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(3000))
        {
            Log("Auto hero lock skipped: hero channel missing (restart game with the newest hook).");
            return false;
        }

        OnScanHeroes(null, EventArgs.Empty);

        // Max stats rather than the five locks this used to write. Those left Skill Range at 0,
        // and without reach the heroes never land the killing blow: the stranded-monster handler
        // does it for them, thousands of times an hour. Measured overnight with Max stats on,
        // 90% of 393,171 kills were the heroes' own; the night before it was none of them.
        OnMaxHeroStats(true);

        if (_chkOneHitKill.Checked) ApplyCombatToggle(12, true);
        if (_chkGodMode.Checked) ApplyCombatToggle(13, true);
        if (_chkAutoOpenBoxes.Checked && _buildProfile.BoxCountRva > 0) ApplyCombatToggle(16, true);
        if (_chkBagToStash.Checked && _buildProfile.SlotMoveRva > 0) ApplyCombatToggle(33, true);
        if (_chkAutoCorrode.Checked && _buildProfile.SlotMoveRva > 0) ApplyCombatToggle(72, true);
        return true;
    }

    /// <summary>
    /// Logs a hook answer. In Connect's quiet setup an "OK:" answer only adds <paramref name="name"/>
    /// to the summary; anything else (an error, a timeout) still prints in full.
    /// </summary>
    private void LogSetupResult(string? result, string name, string timeoutText)
    {
        string text = result?.TrimEnd() ?? timeoutText;
        if (_setupOn != null && text.TrimStart().StartsWith("OK:", StringComparison.Ordinal))
        {
            if (name.Length > 0) _setupOn.Add(name);
            return;
        }
        Log(text);
    }

    /// <summary>
    /// Command 12 = one-hit kill, 13 = god mode (plus an Armor lock on every hero slot,
    /// released again when god mode is turned off), 16 = auto open boxes.
    /// </summary>
    private void ApplyCombatToggle(int command, bool on)
    {
        if (!HeroApiAllowed || !_bridge.IsConnected) return;
        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(3000))
        {
            Log("Combat toggle skipped: hero channel missing (restart game with the newest hook).");
            return;
        }

        string? result = _heroScanBridge.WriteValue(command, 0, on ? 1f : 0f);
        string name = command switch
        {
            12 => "one-hit kill", 13 => "god mode", 16 => "auto open boxes", 33 => "bag to stash", 72 => "auto corrode", _ => $"command {command}",
        };
        LogSetupResult(result, name, "ERROR: combat toggle timed out.");
        if (command != 13) return;

        for (int hero = 0; hero < _cmbHeroIndex.Items.Count; hero++)
        {
            string? armor = _heroScanBridge.WriteValue(11, hero, on ? GodModeArmorValue : -1f);
            LogSetupResult(armor == null ? null : "  " + armor.Trim(), "",$"ERROR: Hero {hero + 1} armor lock timed out.");
        }
    }

    /// <summary>
    /// Command 31: one page answering "is everything actually working?" — hook alive, game
    /// running frames, which game APIs resolved, heroes and locks, boxes, stash.
    /// </summary>
    /// <summary>
    /// Command 33 with value 2: moves everything out of the bag right now. Materials to the
    /// Material Stash tab when owned, gear only at level 90+, everything else to the first free
    /// stash slot; the toggle keeps its own state.
    /// </summary>
    /// <returns>True when the hook ran it. It may still have left items, e.g. when the stash is full.</returns>
    private bool OnBagToStashNow()
    {
        if (!EnsureGameApiAllowed("Bag to stash")) return false;
        if (!EnsureSpeedReady()) return false;
        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(3000))
        {
            Log("ERROR: hook channel missing - restart the game with the newest TBHHook.dll.");
            return false;
        }
        _btnBagToStashNow.Enabled = false;
        try
        {
            Log("--- Empty bag ---");
            string? result = _heroScanBridge.WriteValue(33, 0, 2f, timeoutMs: 70000);
            Log(result?.Trim() ?? "ERROR: bag to stash timed out.");
            RunInventoryScan(title: null);
            return result != null && result.TrimStart().StartsWith("OK:", StringComparison.Ordinal);
        }
        finally
        {
            Log("--- Empty bag: end ---");
            _btnBagToStashNow.Enabled = true;
        }
    }

    /// <summary>Connects the hook channel for a Boxes &amp; Stash button; false (and logged) when it cannot.</summary>
    private bool StashBridgeReady(string feature)
    {
        if (!EnsureGameApiAllowed(feature)) return false;
        if (!EnsureSpeedReady()) return false;
        _heroScanBridge ??= new HeroScanBridge();
        if (_heroScanBridge.TryConnect(3000)) return true;
        Log("ERROR: hook channel missing - restart the game with the newest TBHHook.dll.");
        return false;
    }

    /// <summary>
    /// "Corrode &lt; lv90 now" (hook command 71): counts the gear lv1-89 in the bag, logs the
    /// count and corrodes it one item at a time (no popup). Pressed while it runs, it stops.
    /// </summary>
    private void OnCorrodeNow()
    {
        if (!StashBridgeReady("Corrode now")) return;
        string? status = _heroScanBridge!.WriteValue(71, 0, 0f, timeoutMs: 8000);
        if (status == null || !status.StartsWith("CORRODE"))
        {
            Log(status?.Trim() ?? "ERROR: corrode status timed out.");
            return;
        }
        var lines = status.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        int running = ReadField(lines[0], "running"), gear = ReadField(lines[0], "gear");
        string detail = string.Join("\r\n", lines.Skip(1));

        if (running == 1)
        {
            // Pressed again while it runs: stop after the item already in the cube.
            Log(_heroScanBridge.WriteValue(71, 0, 2f)?.Trim() ?? "ERROR: stop timed out.");
            return;
        }
        if (gear < 0) { Log("Corrode now: the bag could not be read (enter the game first)."); return; }
        if (gear == 0) { Log("Corrode now: no gear of level 1-89 in the bag."); return; }

        string grades = lines.Length > 1 ? lines[1] : $"{gear} item(s)";
        Log($"Corrode now: {grades.Trim()} (press again to stop)");

        string? start = _heroScanBridge.WriteValue(71, 0, 1f, timeoutMs: 8000);
        var startLines = (start ?? "").Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        string last = startLines.LastOrDefault() ?? "ERROR: corrode start timed out.";
        Log("--- Corrode now ---");
        Log(last.Trim());
        if (!last.StartsWith("OK: corroding")) { Log("--- Corrode now: end ---"); return; }

        int corrodedBefore = ReadField(startLines[0], "corroded");
        long gainBefore = ReadField(startLines[0], "gain");
        int idle = 0;
        _corrodeWatch?.Dispose();
        _corrodeWatch = new System.Windows.Forms.Timer { Interval = 2000 };
        _corrodeWatch.Tick += (_, _) =>
        {
            string? s = _heroScanBridge?.WriteValue(71, 0, 0f, timeoutMs: 8000);
            if (s == null || !s.StartsWith("CORRODE"))
            {
                if (++idle < 5) return;              // the game may be loading; give it 10 s
                _corrodeWatch!.Stop();
                Log("Corrode now: lost contact with the hook - check Self-check.");
                Log("--- Corrode now: end ---");
                return;
            }
            var l = s.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            if (ReadField(l[0], "running") == 1) return;
            _corrodeWatch!.Stop();
            int done = ReadField(l[0], "corroded") - corrodedBefore;
            long gain = ReadField(l[0], "gain") - gainBefore;
            Log($"Corrode now: done - {done} item(s) corroded, contamination {gain:+#;-#;0}.");
            foreach (string x in l.Skip(1)) Log("  " + x.Trim());
            Log("--- Corrode now: end ---");
        };
        _corrodeWatch.Start();
    }

    /// <summary>
    /// "Sort stash by tabs" (hook command 73): starts the job, then polls until the report
    /// comes back. The hook checks every move itself and stops on anything unexpected.
    /// </summary>
    private void OnSortStash()
    {
        if (_layoutWatch?.Enabled == true) { Log("Sort stash: already running."); return; }
        if (!StashBridgeReady("Sort stash")) return;
        string? start = _heroScanBridge!.WriteValue(73, 0, 1f, timeoutMs: 8000);
        Log("--- Sort stash ---");
        if (start == null || !start.StartsWith("LAYOUT started"))
        {
            Log(start?.Trim() ?? "ERROR: sort stash timed out.");
            Log("--- Sort stash: end ---");
            return;
        }
        Log("Sorting: materials to the Material Stash first, then tabs (weapons+armour 1/4/7, "
            + "accessories 2/5/7, relics 3/6/7, the rest 7), then the game's sort.");
        _btnSortStash.Enabled = false;
        DateTime deadline = DateTime.UtcNow.AddSeconds(200);
        _layoutWatch?.Dispose();
        _layoutWatch = new System.Windows.Forms.Timer { Interval = 1500 };
        _layoutWatch.Tick += (_, _) =>
        {
            string? s = _heroScanBridge?.WriteValue(73, 0, 0f, timeoutMs: 8000);
            bool running = s == null || s.StartsWith("LAYOUT running");
            if (running && DateTime.UtcNow < deadline) return;
            _layoutWatch!.Stop();
            _btnSortStash.Enabled = true;
            Log(running ? "Sort stash: no report after 200 s (is the game in a stage?) - check Self-check."
                        : s!.Trim());
            Log("--- Sort stash: end ---");
        };
        _layoutWatch.Start();
    }

    /// <summary>Reads "name=123" out of a hook status line; -1 when it is not there.</summary>
    private static int ReadField(string line, string name)
    {
        foreach (string part in line.Split(' '))
            if (part.StartsWith(name + "=") && long.TryParse(part.AsSpan(name.Length + 1), out long v))
                return (int)Math.Clamp(v, int.MinValue, int.MaxValue);
        return -1;
    }

    /// <summary>
    /// Reads the game's own chest-drop and Plague-chest account upgrades. It only ever reports
    /// until a design maximum is filled in for an upgrade, so nothing is written by surprise.
    /// </summary>
    private void OnChestUpgrades()
    {
        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(3000))
        {
            Log("ERROR: hook channel missing - restart the game with the newest TBHHook.dll.");
            return;
        }
        // Read only: the hook no longer writes account values. The game reports box drop rates
        // to its server (Box_Normal_Rate / Box_StageBoss_Rate), and raising them to +1,000,000%
        // measured the same as leaving them alone anyway.
        Log("--- Chest upgrades (read only) ---");
        string? result = _heroScanBridge.WriteValue(34, 0, 0f, timeoutMs: 15000);
        Log(result?.Trim() ?? "ERROR: the hook did not answer.");
        Log("--- Chest upgrades: end ---");
    }

    /// <summary>
    /// Read-only timeline of chests landing and being opened, built from the counts the game
    /// keeps. Hold Shift while clicking to clear it and start a fresh run.
    /// </summary>
    private void OnChestLog()
    {
        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(3000))
        {
            Log("ERROR: hook channel missing - restart the game with the newest TBHHook.dll.");
            return;
        }
        bool clear = (ModifierKeys & Keys.Shift) == Keys.Shift;
        string? result = _heroScanBridge.WriteValue(37, 0, clear ? 1f : 0f, timeoutMs: 15000);
        Log(result?.Trim() ?? "ERROR: the hook did not answer.");
        Log("--- Chest log: end ---");
    }

    /// <summary>
    /// Command 43: metadata-only dump, allowed on any build (it is what an unknown build needs).
    /// </summary>
    private void OnMetadataDump()
    {
        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(3000))
        {
            Log("ERROR: hook channel missing - restart the game with the newest TBHHook.dll.");
            return;
        }
        Log("Dumping il2cpp metadata (can take a few seconds)...");
        string? result = _heroScanBridge.WriteValue(43, 0, 0f, timeoutMs: 120000);
        Log(result?.Trim() ?? "ERROR: metadata dump timed out.");
    }

    /// <summary>Command 19: the hook's read-only listing of every stash slot.</summary>
    private void OnStashList() => OnHookReport(19, "Stash list");

    /// <summary>Runs a read-only hook command and logs its report.</summary>
    private void OnHookReport(int command, string feature)
    {
        if (!EnsureGameApiAllowed(feature)) return;
        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(3000))
        {
            Log("ERROR: hook channel missing - restart the game with the newest TBHHook.dll.");
            return;
        }
        string? result = _heroScanBridge.WriteValue(command, 0, 0f, timeoutMs: 30000);
        Log(result?.Trim() ?? $"ERROR: {feature} timed out.");
        // The log trims itself, so keep the full report next to the exe as well.
        if (result != null)
        {
            string file = Path.Combine(AppContext.BaseDirectory,
                feature.Replace(' ', '_').ToLowerInvariant() + ".txt");
            try { File.WriteAllText(file, result); Log($"(saved to {file})"); }
            catch (Exception ex) { Log($"(could not save {file}: {ex.Message})"); }
        }
    }


    private void OnSelfCheck()
    {
        Log($"--- Self-check: trainer v{AppInfo.Version} | game {(_buildDetected ? _buildProfile.VersionLabel : "unknown")}" +
            $"{(_buildProfile.FromScan ? " (detectors found by scan)" : "")} | " +
            $"{(_mem.IsAttached ? $"PID {_pid}" : "not attached")} ---");
        // An end marker so a pasted log shows where the block stops.
        try { SelfCheckBody(); }
        finally { Log("--- Self-check: end ---"); }
    }

    private void SelfCheckBody()
    {
        if (!_bridge.IsConnected)
        {
            Log("  Press Connect first — the rest of the check needs the hook.");
            return;
        }
        // No heartbeat line: the hook's report says whether frames run and which APIs resolved,
        // and a stuck hook shows up as "did not answer" below.

        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(3000))
        {
            Log("  ERROR: hero channel missing — restart the game with the newest TBHHook.dll.");
            return;
        }
        string? report = _heroScanBridge.WriteValue(31, 0, 0f, timeoutMs: 10000);
        if (report == null)
        {
            Log("  ERROR: the hook did not answer (is the game running frames?).");
            return;
        }
        foreach (string line in report.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
            Log("  " + line.TrimEnd());
    }

    /// <summary>
    /// Command 64: sets every hero stat in the list to its maximum stable value on all
    /// three hero slots and keeps it locked (the hook re-applies it every ~0.2s, so heroes
    /// that spawn or revive later get it too). <paramref name="on"/> false releases them.
    /// </summary>
    private void OnMaxHeroStats(bool on)
    {
        if (!EnsureGameApiAllowed("Hero stats", heroOnly: true)) return;
        if (!EnsureSpeedReady()) return;

        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(3000))
        {
            Log("ERROR: hero control channel missing. Restart game with the newest hook.");
            return;
        }

        string? result = _heroScanBridge.WriteValue(24, 0, on ? 1f : 0f);
        LogSetupResult(result, "Max stats", "ERROR: max stats write timed out.");
    }

    private void OnWriteHeroStat(object? sender, EventArgs e)
    {
        if (!float.TryParse(_txtHeroValue.Text, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out float value))
        {
            Log("Invalid hero stat value. Use dot as decimal separator.");
            return;
        }
        if (!EnsureGameApiAllowed("Hero stats", heroOnly: true)) return;
        if (!EnsureSpeedReady()) return;

        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(3000))
        {
            Log("ERROR: hero control channel missing. Restart game with the newest hook.");
            return;
        }

        int command = _cmbHeroStat.SelectedIndex switch
        {
            0 => 5,   // Current + Max HP
            1 => 4,   // Attack Speed
            2 => 3,   // Attack Damage
            3 => 8,   // Critical Chance
            4 => 9,   // Critical Damage
            5 => 10,  // Cooldown Reduction
            6 => 11,  // Armor
            7 => 22,  // Move Speed
            8 => 23,  // Cast Speed
            9 => 25,  // Area of Effect
            10 => 26, // Skill Range
            11 => 27, // Projectile Count
            12 => 28, // Multistrike
            13 => 6,  // Clear locks
            _ => 0
        };
        string? result = _heroScanBridge.WriteValue(command, _cmbHeroIndex.SelectedIndex, value);
        Log(result?.Trim() ?? "ERROR: hero stat write timed out.");
        OnScanHeroes(null, EventArgs.Empty);
    }

    private void OnScanHeroes(object? sender, EventArgs e)
    {
        if (!HeroApiAllowed)
        {
            if (sender != null) OnDumpHeroLayout();
            return;
        }
        if (!EnsureSpeedReady())
        {
            Log("Hero scan aborted: inject TBHHook.dll first.");
            return;
        }

        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(3000))
        {
            Log("ERROR: hero scan channel missing. Restart the game after rebuilding TBHHook.dll.");
            return;
        }

        _btnScanHeroes.Enabled = false;
        try
        {
            if (sender != null) Log("--- Hero diagnostics scan ---");
            string? report = _heroScanBridge.RunScan(10000);
            if (report == null)
            {
                _txtHeroReport.Text = "ERROR: hero scan timed out.";
                Log("ERROR: hero scan timed out.");
                return;
            }

            _txtHeroReport.Text = report;
            _txtHeroReport.SelectionStart = 0;
            _txtHeroReport.SelectionLength = 0;
            string[] lines = report.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            if (sender != null)
            {
                // The button: the whole report, as before.
                foreach (string raw in lines) Log(raw.TrimEnd());
            }
            else
            {
                // Connect's auto setup: one line. The full field dump (~130 lines) made every
                // pasted log huge; it is still in the Hero tab, and the button prints it.
                int found = 0, empty = 0;
                foreach (string raw in lines)
                {
                    if (!raw.StartsWith("HERO[", StringComparison.Ordinal)) continue;
                    if (raw.Contains("empty slot")) ++empty; else ++found;
                }
                string heroes = $"{found} hero(es) on the field" + (empty > 0 ? $", {empty} not spawned yet" : "");
                if (_setupOn != null) _setupHeroes = " | " + heroes;   // goes into the setup summary
                else Log($"  {heroes} (full stat dump: Hero tab, or the \"Scan active heroes\" button)");
            }
        }
        finally
        {
            if (sender != null) Log("--- Hero diagnostics scan: end ---");
            _btnScanHeroes.Enabled = _mem.IsAttached && HeroApiAllowed;
        }
    }

    /// <summary>
    /// Metadata-only dump of StageManager / Hero / Unit / health-controller / ObscuredFloat
    /// layouts, saved next to the trainer so offsets can be re-mapped for a new game build.
    /// </summary>
    private void OnDumpHeroLayout()
    {
        if (!EnsureSpeedReady())
        {
            Log("Layout dump aborted: inject TBHHook.dll first.");
            return;
        }

        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(3000))
        {
            Log("ERROR: hero channel missing. Restart the game after rebuilding TBHHook.dll.");
            return;
        }

        _btnScanHeroes.Enabled = false;
        try
        {
            string? report = _heroScanBridge.RunLayoutDump(10000);
            if (report == null)
            {
                Log("ERROR: layout dump timed out.");
                return;
            }

            _txtHeroReport.Text = report;
            _txtHeroReport.SelectionStart = 0;
            _txtHeroReport.SelectionLength = 0;

            string label = _buildDetected ? _buildProfile.VersionLabel : "unknown";
            string file = Path.Combine(AppContext.BaseDirectory, $"hero_layout_{label}.txt");
            try
            {
                File.WriteAllText(file, report);
                Log($"Hero layout dump saved: {file}");
            }
            catch (Exception ex)
            {
                Log($"Hero layout dump shown below (could not save file: {ex.Message}).");
            }
        }
        finally
        {
            _btnScanHeroes.Enabled = _mem.IsAttached;
        }
    }

    /// <summary>1.2.6+: read-only inventory listing through the game's slot API.</summary>
    /// <param name="title">Start/end marker name; null when a caller (Empty bag) already marks the block.</param>
    private void RunInventoryScan(string? title = "Bag scan")
    {
        if (!EnsureSpeedReady()) return;
        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(3000))
        {
            Log("ERROR: hook channel missing — restart the game with the newest TBHHook.dll.");
            return;
        }
        if (title != null) Log($"--- {title} ---");
        string? report = _heroScanBridge.RunInventoryScan();
        if (report == null) Log("ERROR: inventory scan timed out.");
        else
            foreach (string line in report.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
                Log(line);
        if (title != null) Log($"--- {title}: end ---");
    }

    private void OnSpeedToggle(object? sender, EventArgs e)
    {
        if (_chkSpeed.Checked)
        {
            if (!EnsureSpeedReady())
            {
                _chkSpeed.Checked = false; // re-enters this handler on the unchecked branch
                return;
            }
            _pnlSpeed.Visible = true;
            LayoutSpeedGroup();
            // Ticking the box means "go fast": it opens at the ceiling rather than at whatever
            // the slider was last left on. The slider is still there to come back down.
            ShowSpeed(MaxSpeed);
            float v = MaxSpeed;
            _bridge.SetSpeed(true, v);
            Log($"Speedhack ENABLED at {Fmt(v)}x.");
        }
        else
        {
            _pnlSpeed.Visible = false;
            LayoutSpeedGroup();
            // Put the controls back to 1x as well, so the next tick starts from a known place
            // rather than showing a number the game is not running at.
            ShowSpeed(MinSpeed);
            if (_bridge.IsConnected)
            {
                _bridge.SetSpeed(false, 1.0f);
                Log("Speedhack disabled (speed restored to 1.00x).");
            }
        }
    }

    /// <summary>Moves the slider, the box and the readout together, without pushing to the game.</summary>
    private void ShowSpeed(float v)
    {
        _suppressSlider = true;
        _trkSpeed.Value = (int)Math.Clamp(Math.Round(v), MinSpeed, MaxSpeed);
        _suppressSlider = false;
        _txtSpeed.Text = Fmt(v);
        _lblSpeedValue.Text = $"Speed  {Fmt(v)}";
    }

    // Fires for both user drags and programmatic Value changes; _suppressSlider
    // guards the programmatic update we do from Apply to avoid redundant pushes.
    private void OnSpeedSlider(object? sender, EventArgs e)
    {
        float v = _trkSpeed.Value;
        if (!_suppressSlider)
            _txtSpeed.Text = Fmt(v);
        _lblSpeedValue.Text = $"Speed  {Fmt(v)}";
        if (!_suppressSlider && _chkSpeed.Checked && _bridge.IsConnected)
            _bridge.SetSpeed(true, v);
    }

    private void OnSpeedKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true; // no ding
        CommitTypedSpeed();
    }

    // Applies a value typed in the box (supports fractions like 2.5 that the
    // integer slider can't reach). Pushes the exact typed value when enabled.
    private void CommitTypedSpeed()
    {
        float v = ParseSpeed();
        _txtSpeed.Text = Fmt(v);
        _lblSpeedValue.Text = $"Speed  {Fmt(v)}";

        _suppressSlider = true;
        _trkSpeed.Value = (int)Math.Clamp(Math.Round(v), MinSpeed, MaxSpeed);
        _suppressSlider = false;

        if (_chkSpeed.Checked && _bridge.IsConnected)
        {
            _bridge.SetSpeed(true, v);
            Log($"Applied speed {Fmt(v)}x.");
        }
    }

    // Parse tolerant of both '.' and ',' decimal separators (pt-BR types comma).
    private float ParseSpeed()
    {
        string s = _txtSpeed.Text.Trim().Replace(',', '.');
        if (!float.TryParse(s, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out float v))
            v = 1.0f;
        return Math.Clamp(v, MinSpeed, MaxSpeed);
    }

    private static string Fmt(float v) =>
        v.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

    // Parse tolerant of both '.' and ',' decimal separators, no clamp.
    private static bool TryParseStat(string text, out float value)
    {
        string s = text.Trim().Replace(',', '.');
        return float.TryParse(s, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out value);
    }

#if false
    private void OnApplyHp(object? sender, EventArgs e)
    {
        if (_hero == null) { Log("Connect to the game first."); return; }
        if (!TryParseStat(_txtHp.Text, out float v)) { Log("Invalid HP value."); return; }

        float? before = _hero.ReadHp();
        if (_hero.SetHp(v))
        {
            float? after = _hero.ReadHp();
            Log($"HP set to {Fmt(v)} (was {(before.HasValue ? Fmt(before.Value) : "?")}, now {(after.HasValue ? Fmt(after.Value) : "?")}).");
        }
        else if (_buildProfile.HpStatic == 0)
        {
            Log("HP not configured for 1.00.09 — GameBuildProfile.V1009.HpStatic is 0.");
            Log("  Use Cheat Engine pointer scan (see README.md).");
        }
        else
        {
            Log("Could not write HP. Enter a run/battle first so the hero exists.");
        }
    }

    private void OnApplyAtk(object? sender, EventArgs e)
    {
        if (_hero == null) { Log("Connect to the game first."); return; }
        if (!TryParseStat(_txtAtk.Text, out float v)) { Log("Invalid ATK value."); return; }

        float? before = _hero.ReadAtk();
        if (_hero.SetAtk(v))
        {
            float? after = _hero.ReadAtk();
            Log($"ATK set to {Fmt(v)} (was {(before.HasValue ? Fmt(before.Value) : "?")}, now {(after.HasValue ? Fmt(after.Value) : "?")}).");
        }
        else if (_buildProfile.AtkStatic == 0)
        {
            Log("ATK not configured for 1.00.09 — GameBuildProfile.V1009.AtkStatic is 0.");
            Log("  Use Cheat Engine pointer scan (see README.md).");
        }
        else
        {
            Log("Could not write ATK. Enter a run/battle first so the hero exists.");
        }
    }

#endif

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        try
        {
            if (_bridge.IsConnected)
            {
                _bridge.SetSpeed(false, 1.0f);
                _bridge.Pause();   // closing the trainer also leaves the hook idle
            }
        }
        catch { }
        _heroScanBridge?.Dispose();
        _debug?.Dispose();
        _trayIcon.Visible = false;
        _trayIcon.Dispose();
        _bridge.Dispose();
        _mem.Dispose();
        base.OnFormClosing(e);
    }
}
