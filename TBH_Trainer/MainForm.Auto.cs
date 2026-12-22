using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TBH_Trainer;

// Auto connect, and what runs by itself after a Connect.
internal sealed partial class MainForm
{
    private readonly TrainerSettings _settings = TrainerSettings.Load();
    private CheckBox _chkAutoConnect = null!;
    private CheckBox _chkConnectClean = null!;

    private System.Windows.Forms.Timer? _autoConnectWatch;
    private int _autoSkipPid = -1;        // the player pressed Disconnect on this one, or it cannot be used
    private int _autoSetupTries;
    private bool _autoBusy;

    private System.Windows.Forms.Timer? _connectCleanWatch;

    /// <summary>
    /// Injecting while Unity is still starting is asking for trouble, so the game gets this long
    /// (and must have its window up) before the trainer connects by itself.
    /// </summary>
    private static readonly TimeSpan GameSettleTime = TimeSpan.FromSeconds(25);

    [DllImport("user32.dll")]
    private static extern bool IsWindowEnabled(IntPtr hWnd);

    /// <summary>Called after the startup update check: connecting first would lock TBHHook.dll and block the update.</summary>
    private void StartAutoConnect()
    {
        _autoConnectWatch = new System.Windows.Forms.Timer { Interval = 3000 };
        _autoConnectWatch.Tick += (_, _) =>
        {
            // A disabled window means a dialog is open (update prompt, process picker).
            if (_autoBusy || !_chkAutoConnect.Checked || !IsWindowEnabled(Handle)) return;
            _autoBusy = true;
            try { AutoConnectTick(); }
            catch (Exception ex) { Log($"Auto connect: {ex.Message}"); }
            finally { _autoBusy = false; }
        };
        _autoConnectWatch.Start();
    }

    private void AutoConnectTick()
    {
        if (_mem.IsAttached)
        {
            if (!IsRunning(_pid))
            {
                Log("The game was closed. Auto connect is waiting for it to start again.");
                OnAttach(null, EventArgs.Empty);   // the Disconnect half: clears the old game's state
            }
            else if (!_bridge.IsConnected && _autoSetupTries < 3)
            {
                // Connected while the game was still loading and the hook was not ready yet.
                _autoSetupTries++;
                AutoSetupAfterConnect();
                if (_bridge.IsConnected) StartConnectClean();
            }
            return;
        }

        int pid = FindGamePid();
        if (pid < 0 || pid == _autoSkipPid) return;

        string? dll = null;
        using (var game = Process.GetProcessById(pid))
        {
            if (DateTime.Now - game.StartTime < GameSettleTime || game.MainWindowHandle == IntPtr.Zero) return;
            foreach (ProcessModule m in game.Modules)
                if (m.ModuleName.Equals("GameAssembly.dll", StringComparison.OrdinalIgnoreCase)) dll = m.FileName;
        }
        if (dll == null) return;

        // Only a build this trainer was mapped for. After a game update the player decides.
        var build = GameBuildProfile.DetectFromDisk(dll);
        if (build == null || !build.GameApiVerified)
        {
            _autoSkipPid = pid;
            Log("Auto connect skipped: this game build is not supported yet. Press Connect to try it anyway.");
            return;
        }

        Log("Auto connect: game found.");
        OnAttach(null, EventArgs.Empty);
        if (!_mem.IsAttached) _autoSkipPid = pid;   // the reason is already in the log
    }

    private static bool IsRunning(int pid)
    {
        try { using var p = Process.GetProcessById(pid); return !p.HasExited; }
        catch { return false; }
    }

    /// <summary>
    /// "On connect: empty bag, then corrode": waits until the bag can be read (the game is past
    /// its loading screen), empties it, and only when that worked corrodes what is left below lv90.
    /// </summary>
    private void StartConnectClean()
    {
        StopConnectClean();
        if (!_chkConnectClean.Checked || !_btnCorrodeNow.Enabled || !_bridge.IsConnected) return;

        int pid = _pid, tries = 0;
        _connectCleanWatch = new System.Windows.Forms.Timer { Interval = 3000 };
        _connectCleanWatch.Tick += (_, _) =>
        {
            if (!_mem.IsAttached || _pid != pid || !_chkConnectClean.Checked) { StopConnectClean(); return; }
            if (!IsWindowEnabled(Handle)) return;
            _connectCleanWatch!.Stop();            // the calls below can take longer than one tick

            var (running, gear) = ReadCorrodeStatus();
            // While the game loads the bag can also read as empty, so wait for heroes on the field.
            if (gear < 0 || !HeroesOnField())
            {
                if (++tries < 40) { _connectCleanWatch.Start(); return; }   // about 2 minutes
                Log("On connect: the game was not in a stage within 2 minutes, so nothing was moved or corroded.");
                StopConnectClean();
                return;
            }
            StopConnectClean();
            if (running) { Log("On connect: corrosion is already running, left alone."); return; }

            Log("On connect: emptying the bag, then corroding gear below lv90.");
            if (!OnBagToStashNow())
            {
                Log("On connect: the bag was not emptied, so nothing was corroded.");
                return;
            }
            if (!_chkAutoCorrode.Checked) _chkAutoCorrode.Checked = true;
            // Pressing the button while a batch runs means "stop", so look again first.
            if (!ReadCorrodeStatus().running) OnCorrodeNow();
        };
        _connectCleanWatch.Start();
    }

    private void StopConnectClean()
    {
        _connectCleanWatch?.Dispose();
        _connectCleanWatch = null;
    }

    /// <summary>gear = -1 when the bag cannot be read yet.</summary>
    private (bool running, int gear) ReadCorrodeStatus()
    {
        _heroScanBridge ??= new HeroScanBridge();
        if (!_heroScanBridge.TryConnect(1000)) return (false, -1);
        string? status = _heroScanBridge.WriteValue(71, 0, 0f, timeoutMs: 8000);
        if (status == null || !status.StartsWith("CORRODE")) return (false, -1);
        string first = status.Split('\n')[0].Trim();
        return (ReadField(first, "running") == 1, ReadField(first, "gear"));
    }

    /// <summary>From the hook's self-check report: "heroes 3/3".</summary>
    private bool HeroesOnField()
    {
        string? report = _heroScanBridge?.WriteValue(31, 0, 0f, timeoutMs: 8000);
        var m = System.Text.RegularExpressions.Regex.Match(report ?? "", @"heroes (\d)/3");
        return m.Success && m.Groups[1].Value != "0";
    }

    private void SaveSettings()
    {
        _settings.AutoConnect = _chkAutoConnect.Checked;
        _settings.EmptyBagThenCorrodeOnConnect = _chkConnectClean.Checked;
        if (_settings.Save() is { } why) Log($"Could not save the settings: {why}");
    }
}
