namespace QairtTui.App.Shell;


/// <summary>
/// The console theme — a crafted dark palette with a mint accent, teal selection, violet modals,
/// and coherent scrollbar/border/button colors. Built from ModernGray so anything left unset keeps
/// a sane default.
/// </summary>
public static class GqtTheme
{
    #region Public Methods

    public static ITheme Create() =>
        Theme.From(new ModernGrayTheme())
            .WithName("gqt")
            .WithDescription("gqt console — mint on charcoal")
            .With(theme =>
            {
                theme.WindowBackgroundColor = Palette.Base;
                theme.WindowForegroundColor = Palette.Text;

                theme.ActiveBorderForegroundColor = Palette.Mint;
                theme.InactiveBorderForegroundColor = Palette.Subtle;
                theme.ActiveTitleForegroundColor = Palette.Mint;
                theme.InactiveTitleForegroundColor = Palette.Muted;
                theme.SeparatorForegroundColor = Palette.Subtle;

                theme.PrimaryColor = Palette.Mint;
                theme.SecondaryColor = Palette.Sky;
                theme.TertiaryColor = Palette.Violet;
                theme.SuccessColor = Palette.Green;
                theme.WarningColor = Palette.Amber;
                theme.DangerColor = Palette.Red;
                theme.InfoColor = Palette.Cyan;

                theme.ListBackgroundColor = Palette.Base;
                theme.ListForegroundColor = Palette.Text;
                theme.ListSelectedBackgroundColor = Palette.Selection;
                theme.ListSelectedForegroundColor = Palette.SelectionText;
                theme.ListUnfocusedHighlightBackgroundColor = Palette.Overlay;
                theme.ListUnfocusedHighlightForegroundColor = Palette.Text;
                theme.ListHoverBackgroundColor = Palette.Overlay;
                theme.ListHoverForegroundColor = Palette.Text;

                theme.ScrollbarThumbColor = Palette.Mint;
                theme.ScrollbarThumbUnfocusedColor = Palette.Subtle;
                theme.ScrollbarTrackColor = Palette.Overlay;
                theme.ScrollbarTrackUnfocusedColor = Palette.Overlay;

                theme.ModalBackgroundColor = Palette.Surface;
                theme.ModalBorderForegroundColor = Palette.Violet;
                theme.ModalTitleForegroundColor = Palette.Violet;
                theme.ShowModalShadow = true;

                theme.ButtonBackgroundColor = Palette.Overlay;
                theme.ButtonForegroundColor = Palette.Mint;
                theme.ButtonFocusedBackgroundColor = Palette.Mint;
                theme.ButtonFocusedForegroundColor = Palette.Base;
                theme.ButtonSelectedBackgroundColor = Palette.Selection;
                theme.ButtonSelectedForegroundColor = Palette.SelectionText;

                theme.PromptInputBackgroundColor = Palette.Overlay;
                theme.PromptInputForegroundColor = Palette.Text;
                theme.PromptInputFocusedBackgroundColor = Palette.Overlay;
                theme.PromptInputFocusedForegroundColor = Palette.Text;

                theme.TableBackgroundColor = Palette.Base;
                theme.TableForegroundColor = Palette.Text;
                theme.TableHeaderForegroundColor = Palette.Mint;
                theme.TableSelectionBackgroundColor = Palette.Selection;
                theme.TableSelectionForegroundColor = Palette.SelectionText;

                theme.TopBarBackgroundColor = Palette.Surface;
                theme.TopBarForegroundColor = Palette.Muted;
                theme.BottomBarBackgroundColor = Palette.Surface;
                theme.BottomBarForegroundColor = Palette.Muted;
            })
            .Build();

    #endregion
}
