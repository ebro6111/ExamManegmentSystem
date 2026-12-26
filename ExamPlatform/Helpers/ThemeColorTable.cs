namespace ExamPlatform.Helpers;

/// <summary>Colours for the About menu (MenuStrip) so it matches the rest of the application.</summary>
public sealed class ThemeColorTable : ProfessionalColorTable
{
    private static readonly Color Hover = Color.FromArgb(219, 234, 254);
    private static readonly Color HoverBorder = Color.FromArgb(147, 197, 253);

    public ThemeColorTable()
    {
        UseSystemColors = false;
    }

    public override Color MenuStripGradientBegin => Theme.Surface;
    public override Color MenuStripGradientEnd => Theme.Surface;
    public override Color ToolStripDropDownBackground => Theme.Surface;
    public override Color ImageMarginGradientBegin => Theme.Surface;
    public override Color ImageMarginGradientMiddle => Theme.Surface;
    public override Color ImageMarginGradientEnd => Theme.Surface;
    public override Color MenuBorder => Theme.Border;
    public override Color MenuItemBorder => HoverBorder;
    public override Color MenuItemSelected => Hover;
    public override Color MenuItemSelectedGradientBegin => Hover;
    public override Color MenuItemSelectedGradientEnd => Hover;
    public override Color MenuItemPressedGradientBegin => Hover;
    public override Color MenuItemPressedGradientMiddle => Hover;
    public override Color MenuItemPressedGradientEnd => Hover;
    public override Color SeparatorDark => Theme.Border;
    public override Color SeparatorLight => Theme.Surface;
}
