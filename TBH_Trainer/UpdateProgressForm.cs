#pragma warning disable CA1416

using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace TBH_Trainer;

/// <summary>One step of an update. Total is null when the size is unknown or there is nothing to count.</summary>
internal readonly record struct UpdateProgress(string Stage, long Done, long? Total);

/// <summary>
/// Progress box shown while an update downloads and unpacks. It owns the work: the job starts
/// when the box appears, and the box closes itself when the job ends, fails or is cancelled.
/// </summary>
internal sealed class UpdateProgressForm : Form
{
    private readonly Func<IProgress<UpdateProgress>, CancellationToken, Task> _job;
    private readonly CancellationTokenSource _cts = new();
    private readonly Stopwatch _clock = new();
    private readonly System.Windows.Forms.Timer _sweep = new() { Interval = 30 };
    private readonly Rectangle _bar = new(20, 78, 420, 20);
    private readonly HudButton _cancel;

    private UpdateProgress _now = new("Connecting to GitHub…", 0, null);
    private int _sweepPos;
    private bool _finished;
    private Exception? _error;

    private UpdateProgressForm(string tag, Func<IProgress<UpdateProgress>, CancellationToken, Task> job)
    {
        _job = job;
        Text = $"Updating to {tag}";
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = MaximizeBox = ShowInTaskbar = false;
        ClientSize = new Size(460, 176);
        BackColor = Hud.Bg;
        ForeColor = Hud.Text;
        Font = new Font(Hud.UiFamily, 9.5f);
        DoubleBuffered = true;

        _cancel = new HudButton { Text = "Cancel", Size = new Size(96, 30), Location = new Point(344, 132) };
        _cancel.Click += (_, _) => RequestCancel();
        Controls.Add(_cancel);
        CancelButton = _cancel;

        _sweep.Tick += (_, _) => { _sweepPos = (_sweepPos + 6) % (_bar.Width + 110); Invalidate(_bar); };
        _sweep.Start();
    }

    /// <summary>Returns false if the user cancelled; rethrows whatever the job threw.</summary>
    public static bool Run(IWin32Window owner, string tag,
                           Func<IProgress<UpdateProgress>, CancellationToken, Task> job)
    {
        using var form = new UpdateProgressForm(tag, job);
        form.ShowDialog(owner);
        if (form._error is OperationCanceledException && form._cts.IsCancellationRequested) return false;
        if (form._error != null)
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(form._error).Throw();
        return true;
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _clock.Start();
        try { await _job(new Progress<UpdateProgress>(Report), _cts.Token); }
        catch (Exception ex) { _error = ex; }
        _finished = true;
        Close();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // The X means cancel. Stay open until the job has let go of its files.
        if (!_finished) { RequestCancel(); e.Cancel = true; }
        base.OnFormClosing(e);
    }

    private void RequestCancel()
    {
        if (_finished || _cts.IsCancellationRequested) return;
        _cancel.Enabled = false;
        _cancel.Text = "Cancelling…";
        _cts.Cancel();
    }

    private void Report(UpdateProgress p)
    {
        if (IsDisposed) return;
        _now = p;
        _sweep.Enabled = p.Total is not > 0;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        using var titleFont = new Font(Hud.UiFamily, 12f, FontStyle.Bold);
        using var monoFont = new Font(Hud.MonoFamily, 9f);
        TextRenderer.DrawText(g, Text, titleFont, new Point(17, 14), Hud.Cyan);
        TextRenderer.DrawText(g, _now.Stage, Font, new Point(17, 46), Hud.Text);

        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Hud.Chamfer(new Rectangle(_bar.X, _bar.Y, _bar.Width - 1, _bar.Height - 1), 6);
        using (var back = new SolidBrush(Hud.Panel)) g.FillPath(back, path);

        double? part = _now.Total is > 0 ? Math.Clamp((double)_now.Done / _now.Total.Value, 0, 1) : null;
        var fill = part is { } f
            ? new Rectangle(_bar.X, _bar.Y, (int)(_bar.Width * f), _bar.Height)
            : new Rectangle(_bar.X + _sweepPos - 110, _bar.Y, 110, _bar.Height);
        if (fill.Width > 0)
        {
            var state = g.Save();
            g.SetClip(path);
            using var brush = new LinearGradientBrush(_bar, Hud.CyanDim, Hud.Cyan, 0f);
            g.FillRectangle(brush, fill);
            g.Restore(state);
        }
        using (var pen = new Pen(Hud.CyanDim)) g.DrawPath(pen, path);

        if (part is { } p)
            TextRenderer.DrawText(g, $"{(int)(p * 100)}%", monoFont,
                new Rectangle(_bar.X, _bar.Bottom + 6, _bar.Width, 20), Hud.Cyan, TextFormatFlags.Right);
        if (_now.Done > 1)   // 1 of 1 just means "full bar"
        {
            string text = $"{_now.Done / 1048576.0:0.0}";
            if (_now.Total is > 0) text += $" / {_now.Total.Value / 1048576.0:0.0}";
            text += " MB";
            if (_clock.Elapsed.TotalSeconds > 0.5)
                text += $"   {_now.Done / 1048576.0 / _clock.Elapsed.TotalSeconds:0.0} MB/s";
            TextRenderer.DrawText(g, text, monoFont, new Point(_bar.X - 3, _bar.Bottom + 6), Hud.TextDim);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _sweep.Dispose(); _cts.Dispose(); }
        base.Dispose(disposing);
    }
}
