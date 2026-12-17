#pragma warning disable CA1416

using System.Drawing.Drawing2D;

namespace TBH_Trainer;

/// <summary>
/// Shared palette and drawing helpers for the "cyber HUD" look: deep navy panels, neon cyan
/// edges, chamfered corners and corner brackets. Every colour lives here so the owner-drawn
/// controls and the form agree, and every disabled state stays readable (contrast &gt; 4.5:1
/// against its own background) instead of falling back to WinForms' near-black grey.
/// </summary>
internal static class Hud
{
    public static readonly Color Bg          = Color.FromArgb(9, 11, 17);
    public static readonly Color Panel       = Color.FromArgb(14, 18, 27);
    public static readonly Color PanelHi     = Color.FromArgb(20, 26, 39);
    public static readonly Color Line        = Color.FromArgb(34, 58, 72);
    public static readonly Color Cyan        = Color.FromArgb(56, 232, 238);
    public static readonly Color CyanDim     = Color.FromArgb(24, 92, 104);
    public static readonly Color Purple      = Color.FromArgb(160, 112, 255);
    public static readonly Color Text        = Color.FromArgb(226, 232, 240);
    public static readonly Color TextDim     = Color.FromArgb(148, 163, 184);
    public static readonly Color TextOff     = Color.FromArgb(118, 128, 146);   // disabled, still legible
    public static readonly Color Off         = Color.FromArgb(17, 20, 28);
    public static readonly Color OffLine     = Color.FromArgb(52, 58, 72);

    public static readonly string MonoFamily = PickFont("Cascadia Mono", "Consolas");
    public static readonly string UiFamily   = PickFont("Segoe UI Variable Text", "Segoe UI");

    private static string PickFont(params string[] names)
    {
        using var fonts = new System.Drawing.Text.InstalledFontCollection();
        foreach (var n in names)
            if (fonts.Families.Any(f => f.Name.Equals(n, StringComparison.OrdinalIgnoreCase))) return n;
        return names[^1];
    }

    /// <summary>Rectangle with the top-left and bottom-right corners cut off.</summary>
    public static GraphicsPath Chamfer(Rectangle r, int cut)
    {
        var p = new GraphicsPath();
        p.AddLines(new[]
        {
            new Point(r.Left + cut, r.Top), new Point(r.Right, r.Top),
            new Point(r.Right, r.Bottom - cut), new Point(r.Right - cut, r.Bottom),
            new Point(r.Left, r.Bottom), new Point(r.Left, r.Top + cut),
        });
        p.CloseFigure();
        return p;
    }

    /// <summary>Short L-shaped brackets on all four corners.</summary>
    public static void Brackets(Graphics g, Rectangle r, Color c, int len, float width = 2f)
    {
        using var pen = new Pen(c, width);
        g.DrawLine(pen, r.Left, r.Top, r.Left + len, r.Top);
        g.DrawLine(pen, r.Left, r.Top, r.Left, r.Top + len);
        g.DrawLine(pen, r.Right, r.Top, r.Right - len, r.Top);
        g.DrawLine(pen, r.Right, r.Top, r.Right, r.Top + len);
        g.DrawLine(pen, r.Left, r.Bottom, r.Left + len, r.Bottom);
        g.DrawLine(pen, r.Left, r.Bottom, r.Left, r.Bottom - len);
        g.DrawLine(pen, r.Right, r.Bottom, r.Right - len, r.Bottom);
        g.DrawLine(pen, r.Right, r.Bottom, r.Right, r.Bottom - len);
    }

    public static Color Mix(Color a, Color b, float t) => Color.FromArgb(
        (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
}

/// <summary>
/// Chamfered neon button. Hover brightens the edge and tints the fill, press flashes cyan,
/// disabled is a flat dark plate with grey text that can still be read.
/// </summary>
internal class HudButton : Button
{
    private bool _hover, _down;

    public HudButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = _down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? Hud.Bg);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        int cut = Math.Min(8, Height / 3);
        using var path = Hud.Chamfer(r, cut);

        Color edge, text, top, bottom;
        if (!Enabled)
        {
            top = bottom = Hud.Off; edge = Hud.OffLine; text = Hud.TextOff;
        }
        else if (_down)
        {
            top = Hud.Mix(Hud.Panel, Hud.Cyan, 0.45f); bottom = Hud.Mix(Hud.Panel, Hud.Cyan, 0.25f);
            edge = Hud.Cyan; text = Color.White;
        }
        else if (_hover)
        {
            top = Hud.Mix(Hud.PanelHi, Hud.Cyan, 0.18f); bottom = Hud.PanelHi;
            edge = Hud.Cyan; text = Color.White;
        }
        else
        {
            top = Hud.PanelHi; bottom = Hud.Panel; edge = Hud.Mix(Hud.CyanDim, Hud.Cyan, 0.55f); text = Hud.Text;
        }

        using (var fill = new LinearGradientBrush(r, top, bottom, 90f)) g.FillPath(fill, path);
        if (Enabled && (_hover || Focused))
        {
            // Soft outer glow: a wider, translucent copy of the edge under the crisp one.
            using var glow = new Pen(Color.FromArgb(70, Hud.Cyan), 3f);
            g.DrawPath(glow, path);
        }
        using (var pen = new Pen(edge, 1f)) g.DrawPath(pen, path);
        if (Enabled)
        {
            // Accent tick on the cut corner.
            using var tick = new Pen(Hud.Cyan, 2f);
            g.DrawLine(tick, 1, cut + 3, cut + 3, 1);
        }

        TextRenderer.DrawText(g, Text, Font, r, text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

/// <summary>Square neon check box whose label stays readable when disabled.</summary>
internal class HudCheckBox : CheckBox
{
    private bool _hover;

    public HudCheckBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        Padding = new Padding(4, 0, 0, 0);
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnEnabledChanged(EventArgs e) { Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); base.OnEnabledChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? Hud.Bg);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int s = 15;
        var box = new Rectangle(0, (Height - s) / 2, s, s);

        Color edge = !Enabled ? Hud.OffLine : (_hover || Focused) ? Hud.Cyan : Hud.Mix(Hud.CyanDim, Hud.Cyan, 0.5f);
        using (var bg = new SolidBrush(Enabled ? Hud.Panel : Hud.Off)) g.FillRectangle(bg, box);
        using (var pen = new Pen(edge)) g.DrawRectangle(pen, box);

        if (Checked)
        {
            var inner = Rectangle.Inflate(box, -3, -3);
            Color on = Enabled ? Hud.Cyan : Hud.TextOff;
            using (var b = new SolidBrush(on)) g.FillRectangle(b, inner);
            if (Enabled)
            {
                using var glow = new Pen(Color.FromArgb(80, Hud.Cyan), 3f);
                g.DrawRectangle(glow, Rectangle.Inflate(box, 1, 1));
            }
        }

        var textRect = new Rectangle(s + 7, 0, Width - s - 7, Height);
        TextRenderer.DrawText(g, Text, Font, textRect, Enabled ? (_hover ? Color.White : Hud.Text) : Hud.TextOff,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        var t = TextRenderer.MeasureText(Text, Font);
        return new Size(15 + 7 + t.Width + 2, Math.Max(20, t.Height + 2));
    }
}

/// <summary>
/// Tab control whose page frame is repainted dark: the system draws a light 3D border around
/// the page area that owner-drawn tabs cannot reach, so it is covered after every paint.
/// </summary>
internal class HudTabControl : TabControl
{
    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg != 0x000F || TabCount == 0) return;   // WM_PAINT
        using var g = Graphics.FromHwnd(Handle);
        var page = DisplayRectangle;
        var frame = Rectangle.Inflate(page, 4, 4);
        frame.Width -= 1; frame.Height -= 1;
        using (var bg = new Pen(Hud.Bg, 5f)) g.DrawRectangle(bg, Rectangle.Inflate(page, 2, 2));
        using (var edge = new Pen(Hud.Line)) g.DrawRectangle(edge, frame);
        Hud.Brackets(g, frame, Hud.CyanDim, 14);
    }
}

/// <summary>
/// Section panel: a darker plate with a thin edge, bright corner brackets and a title tag
/// "01 // CONNECT TO GAME" cut into the top edge. Titles of the form "1. Name" get the
/// number split out into the tag.
/// </summary>
internal class HudGroupBox : GroupBox
{
    public HudGroupBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Hud.Panel;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? Hud.Bg);
        g.SmoothingMode = SmoothingMode.None;

        string raw = Text.Replace("&&", "&");
        string num = "";
        string title = raw;
        int dot = raw.IndexOf(". ", StringComparison.Ordinal);
        if (dot > 0 && dot <= 2 && int.TryParse(raw[..dot], out int n)) { num = n.ToString("00"); title = raw[(dot + 2)..]; }
        title = title.ToUpperInvariant();

        using var tagFont = new Font(Hud.MonoFamily, 8.5f, FontStyle.Bold);
        var body = new Rectangle(0, 9, Width - 1, Height - 10);
        using (var b = new SolidBrush(BackColor)) g.FillRectangle(b, body);
        using (var pen = new Pen(Hud.Line)) g.DrawRectangle(pen, body);
        Hud.Brackets(g, body, Hud.Cyan, 10);

        // Title tag cut into the top edge.
        string label = num.Length > 0 ? $"{num} // {title}" : $"// {title}";
        var sz = TextRenderer.MeasureText(label, tagFont, Size.Empty, TextFormatFlags.NoPrefix);
        var tag = new Rectangle(14, 1, sz.Width + 14, 17);
        using (var tb = new SolidBrush(Hud.Bg)) g.FillRectangle(tb, tag);
        using (var tp = new Pen(Hud.CyanDim)) g.DrawRectangle(tp, tag);
        using (var bar = new SolidBrush(Hud.Cyan)) g.FillRectangle(bar, tag.Left, tag.Top, 3, tag.Height + 1);
        TextRenderer.DrawText(g, label, tagFont, new Rectangle(tag.Left + 6, tag.Top, tag.Width - 6, tag.Height),
            Hud.Cyan, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix);
    }
}
