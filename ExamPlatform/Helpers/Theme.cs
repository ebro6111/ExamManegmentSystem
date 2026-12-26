namespace ExamPlatform.Helpers;

/// <summary>
/// Colours used by code that has to draw or recolour controls at run time.
/// The Designer files use the same values as literals, so Designer and run time stay consistent.
/// </summary>
public static class Theme
{
    public static readonly Color Navy = Color.FromArgb(30, 41, 59);
    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color Background = Color.FromArgb(243, 244, 246);
    public static readonly Color Surface = Color.White;
    public static readonly Color Border = Color.FromArgb(209, 213, 219);
    public static readonly Color Text = Color.FromArgb(31, 41, 55);
    public static readonly Color Muted = Color.FromArgb(107, 114, 128);
    public static readonly Color Success = Color.FromArgb(22, 163, 74);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color Answered = Color.FromArgb(187, 247, 208);
}
