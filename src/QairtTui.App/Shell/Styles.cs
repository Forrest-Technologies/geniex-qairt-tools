namespace QairtTui.App.Shell;


/// <summary>
/// Semantic markup helpers so screens never hard-code colors. Everything visual routes through here,
/// which keeps the whole console coherent and tweakable from one place.
/// </summary>
public static class Styles
{
    #region Icons

    // All glyphs are drawn from the widely-supported Geometric Shapes / Block Elements / Dingbats
    // ranges so they never fall back to tofu in Cascadia and friends.
    public static class Ic
    {
        public const string Ok = "✓";
        public const string Warn = "▲";
        public const string Fail = "✗";
        public const string DotOn = "●";
        public const string DotOff = "○";
        public const string Up = "▲";
        public const string Down = "▼";
        public const string Star = "★";
        public const string Bar = "▍";
        public const string Chevron = "›";
        public const string Arrow = "▸";
        public const string Model = "◆";
        public const string Bundle = "▣";
        public const string Server = "◉";
        public const string Chip = "▚";
        public const string Bolt = "»";
        public const string Gear = "◈";
        public const string Search = "◎";
        public const string Chat = "▷";
        public const string Doc = "▤";
    }

    #endregion

    #region Text roles

    public static string Brand => $"[bold {Palette.BaseHex} on {Palette.MintHex}] GQT [/]";

    public static string Accent(string text) => $"[{Palette.MintHex}]{text}[/]";

    /// <summary>Neutral body text — soft lavender-white. Use for primary content so color stays meaningful.</summary>
    public static string Body(string text) => $"[{Palette.TextHex}]{text}[/]";

    public static string Title(string text) => $"[bold {Palette.VioletHex}]{text}[/]";

    public static string Heading(string text) => $"[bold {Palette.MintHex}]{text}[/]";

    public static string Key(string key) => $"[bold {Palette.SkyHex}]{key}[/]";

    public static string Muted(string text) => $"[{Palette.MutedHex}]{text}[/]";

    public static string Dim(string text) => $"[{Palette.SubtleHex}]{text}[/]";

    public static string Ok(string text) => $"[{Palette.GreenHex}]{text}[/]";

    public static string Warn(string text) => $"[{Palette.AmberHex}]{text}[/]";

    public static string Danger(string text) => $"[{Palette.RedHex}]{text}[/]";

    public static string Info(string text) => $"[{Palette.CyanHex}]{text}[/]";

    #endregion

    #region Badges

    /// <summary>A colored RAM-fit badge with a leading pressure glyph.</summary>
    public static string RamFit(RamFit fit)
    {
        var (hex, glyph) = fit.Verdict switch
        {
            RamFitVerdict.Fits => (Palette.GreenHex, Ic.DotOn),
            RamFitVerdict.Tight => (Palette.AmberHex, Ic.DotOn),
            RamFitVerdict.Evict => (Palette.OrangeHex, Ic.Up),
            RamFitVerdict.Disk => (Palette.RedHex, Ic.Up),
            _ => (Palette.SubtleHex, Ic.DotOff)
        };

        return $"[{hex}]{glyph} {fit.Badge}[/]";
    }

    /// <summary>Colors a readiness-tier label (best/legacy/gguf/none).</summary>
    public static string Tier(ReadinessTier tier, string text)
    {
        var hex = tier switch
        {
            ReadinessTier.BestNpu => Palette.GreenHex,
            ReadinessTier.NpuLegacy => Palette.AmberHex,
            ReadinessTier.GgufOnly => Palette.SkyHex,
            _ => Palette.SubtleHex
        };

        return $"[{hex}]{text}[/]";
    }

    /// <summary>The tier's leading diamond glyph, colored.</summary>
    public static string TierGlyph(ReadinessTier tier) =>
        tier == ReadinessTier.None ? Dim("·") : Tier(tier, Ic.Model);

    /// <summary>A CheckStatus dot for doctor rows etc.</summary>
    public static string StatusGlyph(bool ok, bool warn = false) =>
        ok ? Ok(Ic.Ok) : warn ? Warn(Ic.Warn) : Danger(Ic.Fail);

    #endregion

    #region Layout

    /// <summary>A key-hint bar: bright keys, muted labels, dim separators.</summary>
    public static string Hints(params (string Key, string Label)[] items) =>
        string.Join($" {Dim("·")} ", items.Select(i => $"{Key(i.Key)} {Muted(i.Label)}"));

    /// <summary>A full-width rule in the accent-dim tone.</summary>
    public static string Rule(int width) => $"[{Palette.OverlayHex}]{new string('─', Math.Max(1, width))}[/]";

    /// <summary>A section header: a mint bar + violet title.</summary>
    public static string Section(string text) => $"{Accent(Ic.Bar)} {Title(text)}";

    /// <summary>A friendly empty-state block.</summary>
    public static string Empty(string message, string hint) =>
        $"{Dim("  ")}\n{Muted(message)}\n\n{Dim(hint)}";

    #endregion
}
