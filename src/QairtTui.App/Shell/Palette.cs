namespace QairtTui.App.Shell;


/// <summary>
/// The console's color system — a dark, high-contrast palette (Tokyo-Night / Catppuccin lineage)
/// with a mint signature accent and clear semantic colors. Hex strings are for markup; the Color
/// values are for the theme.
/// </summary>
public static class Palette
{
    #region Hex (for markup tags)

    public const string BaseHex = "#12131d";
    public const string SurfaceHex = "#1a1b28";
    public const string OverlayHex = "#252739";
    public const string SelectionHex = "#2c3f5e";

    public const string TextHex = "#c8d1f0";
    public const string MutedHex = "#8b93c2";
    public const string SubtleHex = "#575d82";

    public const string MintHex = "#7ee7c4";   // brand / primary
    public const string SkyHex = "#82aaff";    // keys / links
    public const string VioletHex = "#c4a7f9"; // headings / modals
    public const string CyanHex = "#7fdcfb";

    public const string GreenHex = "#a6e46b";  // success / RAM OK
    public const string AmberHex = "#e6c07a";  // warning / tight
    public const string OrangeHex = "#ff9e64"; // swappy
    public const string RedHex = "#f7768e";    // danger / on-disk
    public const string PinkHex = "#fca7ea";

    #endregion

    #region Color (for the theme)

    public static readonly Color Base = Color.FromHex(BaseHex);
    public static readonly Color Surface = Color.FromHex(SurfaceHex);
    public static readonly Color Overlay = Color.FromHex(OverlayHex);
    public static readonly Color Selection = Color.FromHex(SelectionHex);

    public static readonly Color Text = Color.FromHex(TextHex);
    public static readonly Color Muted = Color.FromHex(MutedHex);
    public static readonly Color Subtle = Color.FromHex(SubtleHex);

    public static readonly Color Mint = Color.FromHex(MintHex);
    public static readonly Color Sky = Color.FromHex(SkyHex);
    public static readonly Color Violet = Color.FromHex(VioletHex);
    public static readonly Color Cyan = Color.FromHex(CyanHex);

    public static readonly Color Green = Color.FromHex(GreenHex);
    public static readonly Color Amber = Color.FromHex(AmberHex);
    public static readonly Color Orange = Color.FromHex(OrangeHex);
    public static readonly Color Red = Color.FromHex(RedHex);

    public static readonly Color SelectionText = Color.FromHex("#eafff8");

    #endregion
}
