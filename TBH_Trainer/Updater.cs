using System.Diagnostics;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace TBH_Trainer;

internal static class AppInfo
{
    /// <summary>
    /// Read from the assembly, i.e. &lt;Version&gt; in TBH_Trainer.csproj, so there is one place to
    /// bump. v3.3.0 shipped with a hardcoded "3.2.0" here: it kept offering itself as an update.
    /// </summary>
    public static readonly string Version =
        (typeof(AppInfo).Assembly.GetName().Version ?? new Version(0, 0, 0)).ToString(3);
}

/// <summary>
/// Checks the GitHub repo for a newer release and installs it.
/// The repo is public, so the release list and the zip are fetched without any login:
/// nothing is stored, nothing is prompted for, and no GitHub account is needed.
/// </summary>
internal static class Updater
{
    private const string Repo = "KEWI-hub/TBH-Trainer";
    public const string ReleasesUrl = "https://github.com/KEWI-hub/TBH-Trainer/releases";

    /// <summary>Credential left behind by the versions that needed a token; removed on first run.</summary>
    private const string OldCredentialTarget = "TBH Trainer/GitHub";

    private sealed record Release(string Tag, Version Version, string Notes, string AssetApiUrl, string AssetName);

    /// <summary>
    /// Looks for a newer release. <paramref name="interactive"/> = false is the startup check and
    /// stays quiet unless there is something to install; the tray menu passes true and also
    /// reports "up to date" or why the check failed.
    /// </summary>
    public static async Task CheckAsync(Form owner, Action<string> log, bool interactive)
    {
        DeleteOldToken();

        Release? latest;
        try
        {
            latest = await GetLatestReleaseAsync();
        }
        catch (Exception ex)
        {
            // No network, GitHub down, or the anonymous rate limit (60 requests per hour per IP).
            log($"Update check failed: {ex.Message}");
            if (interactive)
                LinkMessageBox.Show(owner, "Check for updates",
                    $"Could not reach GitHub to check for updates:\n{ex.Message}\n\n" +
                    "You can always download the latest release from:",
                    ReleasesUrl, ReleasesUrl);
            return;
        }

        var current = Version.Parse(AppInfo.Version);
        if (latest == null || latest.Version <= current)
        {
            log($"Trainer is up to date (v{AppInfo.Version}).");
            if (interactive)
                MessageBox.Show(owner, $"KEWI_TBH v{AppInfo.Version} is the latest version.",
                    "Check for updates", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        log($"Update available: {latest.Tag} (current v{AppInfo.Version}).");
        string notes = PlainText(latest.Notes);
        if (notes.Length > 600) notes = notes[..600] + " …";
        if (MessageBox.Show(owner,
                $"KEWI_TBH {latest.Tag} is available (you have v{AppInfo.Version}).\n\n{notes}\n\nDownload and install now?",
                "Update available", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            return;

        // TBHHook.dll stays loaded (and locked) inside the game after injection.
        if (Process.GetProcessesByName("TaskBarHero").Length > 0)
        {
            MessageBox.Show(owner, "Close Taskbar Hero first — TBHHook.dll is locked while the game is running.\n" +
                                   "Then reopen the trainer to install the update.",
                "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            log($"Downloading {latest.AssetName}…");
            string staging = "";
            if (!UpdateProgressForm.Run(owner, latest.Tag, async (progress, cancel) =>
                    staging = await DownloadAndExtractAsync(latest, progress, cancel)))
            {
                log("Update cancelled.");
                return;
            }
            log("Installing update — the trainer will restart.");
            LaunchInstaller(staging);
            Application.Exit();
        }
        catch (Exception ex)
        {
            log($"Update failed: {ex.Message}");
            LinkMessageBox.Show(owner, "Update",
                $"Update failed:\n{ex.Message}\n\nDownload it by hand from:",
                ReleasesUrl, ReleasesUrl, MessageBoxIcon.Error);
        }
    }

    // ---------------------------------------------------------------- GitHub API

    /// <summary>Release notes are Markdown; a MessageBox shows them raw, so drop the markup.</summary>
    private static string PlainText(string md)
    {
        var sb = new StringBuilder();
        foreach (string raw in md.Replace("\r\n", "\n").Split('\n'))
        {
            string line = raw.TrimStart('#', ' ');
            if (line.StartsWith("|---") || line.StartsWith("|:--")) continue;     // table rule rows
            line = line.Replace("**", "").Replace("`", "");
            // [text](url) -> text
            line = System.Text.RegularExpressions.Regex.Replace(line, @"\[([^\]]*)\]\([^)]*\)", "$1");
            sb.Append(line).Append('\n');
        }
        return sb.ToString().Trim();
    }

    private static HttpClient CreateClient()
    {
        // No Authorization header: the repo is public, so GitHub serves this to anyone.
        var http = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd($"TBH-Trainer/{AppInfo.Version}");
        http.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");
        return http;
    }

    private static async Task<Release?> GetLatestReleaseAsync()
    {
        using var http = CreateClient();
        http.Timeout = TimeSpan.FromSeconds(15);
        using var req = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{Repo}/releases/latest");
        req.Headers.Accept.ParseAdd("application/vnd.github+json");
        using var resp = await http.SendAsync(req);
        resp.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        var root = doc.RootElement;
        string tag = root.GetProperty("tag_name").GetString() ?? "";
        if (!Version.TryParse(tag.TrimStart('v', 'V'), out var version)) return null;

        foreach (var asset in root.GetProperty("assets").EnumerateArray())
        {
            string name = asset.GetProperty("name").GetString() ?? "";
            if (name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                return new Release(tag, version, root.GetProperty("body").GetString() ?? "",
                    asset.GetProperty("url").GetString()!, name);
        }
        return null; // release without a zip: nothing to install
    }

    private static async Task<string> DownloadAndExtractAsync(
        Release release, IProgress<UpdateProgress> progress, CancellationToken cancel)
    {
        string staging = Path.Combine(Path.GetTempPath(), "TBHTrainerUpdate");
        TryDelete(staging);
        Directory.CreateDirectory(staging);
        string zipPath = Path.Combine(staging, release.AssetName);

        using (var http = CreateClient())
        using (var req = new HttpRequestMessage(HttpMethod.Get, release.AssetApiUrl))
        {
            req.Headers.Accept.ParseAdd("application/octet-stream");
            using var resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, cancel);
            resp.EnsureSuccessStatusCode();
            await using var file = File.Create(zipPath);
            await using var body = await resp.Content.ReadAsStreamAsync(cancel);

            string stage = $"Downloading {release.AssetName}";
            long? total = resp.Content.Headers.ContentLength;
            long done = 0;
            var sinceReport = Stopwatch.StartNew();
            var buffer = new byte[128 * 1024];
            int read;
            while ((read = await body.ReadAsync(buffer, cancel)) > 0)
            {
                await file.WriteAsync(buffer.AsMemory(0, read), cancel);
                done += read;
                if (sinceReport.ElapsedMilliseconds < 60) continue;   // ~16 repaints a second is plenty
                progress.Report(new UpdateProgress(stage, done, total));
                sinceReport.Restart();
            }
            progress.Report(new UpdateProgress(stage, done, total));
        }

        string extracted = Path.Combine(staging, "files");
        progress.Report(new UpdateProgress("Unpacking…", 0, null));
        await Task.Run(() => ZipFile.ExtractToDirectory(zipPath, extracted), cancel);
        cancel.ThrowIfCancellationRequested();
        // Not matched by name: the trainer's exe was renamed once already (TBH Trainer -> KEWI_TBH)
        // and a hardcoded name here is what makes a rename break the update path for everyone
        // still on the old build. Any single exe in the zip is the trainer.
        if (Directory.GetFiles(extracted, "*.exe").Length == 0)
            throw new InvalidDataException("the release zip does not contain a trainer exe");
        // The box closes next and the trainer restarts a few seconds later; say so first.
        progress.Report(new UpdateProgress("Installing — the trainer will restart by itself", 1, 1));
        await Task.Delay(1200, cancel);
        return extracted;
    }

    /// <summary>
    /// The running exe can't overwrite itself: a hidden cmd waits for this process to exit,
    /// copies the new files over the install folder and starts the new trainer.
    /// </summary>
    private static void LaunchInstaller(string extracted)
    {
        string target = AppContext.BaseDirectory.TrimEnd('\\');
        // Restart whatever the new zip calls itself, not whatever this build is called: an
        // update that renames the exe would otherwise relaunch the old file it just replaced.
        string exe = Directory.GetFiles(extracted, "*.exe") is [var only]
            ? Path.Combine(target, Path.GetFileName(only))
            : Environment.ProcessPath ?? Path.Combine(target, "KEWI_TBH.exe");
        string script = Path.Combine(Path.GetTempPath(), "TBHTrainerUpdate.cmd");
        int pid = Environment.ProcessId;
        // A literal % in a path has to be doubled inside a batch file.
        static string Q(string path) => "\"" + path.Replace("%", "%%") + "\"";
        // UTF-8 with chcp, because the install folder can have Thai (or any non-ASCII) letters.
        // The copy is retried: antivirus or a slow exit can hold the exe for a moment after the
        // process is gone. Whatever happens, the trainer is started again at the end.
        File.WriteAllText(script,
            "@echo off\r\n" +
            "chcp 65001 >nul\r\n" +
            "set \"SYS=%SystemRoot%\\System32\"\r\n" +
            "set TRIES=0\r\n" +
            ":wait\r\n" +
            $"\"%SYS%\\tasklist.exe\" /FI \"PID eq {pid}\" | \"%SYS%\\find.exe\" \"{pid}\" >nul && (\"%SYS%\\ping.exe\" -n 2 127.0.0.1 >nul & goto wait)\r\n" +
            ":copy\r\n" +
            $"\"%SYS%\\xcopy.exe\" /Y /Q {Q(extracted + "\\*")} {Q(target + "\\")} >nul && goto start\r\n" +
            "set /a TRIES+=1\r\n" +
            "if %TRIES% LSS 10 (\"%SYS%\\ping.exe\" -n 2 127.0.0.1 >nul & goto copy)\r\n" +
            ":start\r\n" +
            $"start \"\" /D {Q(target)} {Q(exe)}\r\n" +
            $"rmdir /S /Q {Q(Path.GetDirectoryName(extracted)!)}\r\n" +
            "del \"%~f0\"\r\n", new UTF8Encoding(false));

        Process.Start(new ProcessStartInfo("cmd.exe", $"/c \"{script}\"")
        {
            CreateNoWindow = true,
            UseShellExecute = false,
            WindowStyle = ProcessWindowStyle.Hidden,
        });
    }

    // ---------------------------------------------------------------- leftovers

    /// <summary>
    /// Updates used to need a personal access token, kept in Windows Credential Manager.
    /// It is useless now that the repo is public, so do not leave the user's token on disk.
    /// </summary>
    private static void DeleteOldToken()
    {
        try { CredDelete(OldCredentialTarget, CRED_TYPE_GENERIC, 0); } catch { }
    }

    private const int CRED_TYPE_GENERIC = 1;

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CredDelete(string target, int type, int flags);

    private static void TryDelete(string path)
    {
        try
        {
            if (Directory.Exists(path)) Directory.Delete(path, true);
            else if (File.Exists(path)) File.Delete(path);
        }
        catch { }
    }
}
