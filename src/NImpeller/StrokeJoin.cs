namespace Impeller;

/// <summary>
/// Specifies how stroked line segments join together.
/// </summary>
public enum StrokeJoin : uint
{
    /// <summary>
    /// Sharp corner with miter limit control (default).
    /// </summary>
    Miter = 0,

    /// <summary>
    /// Rounded corner.
    /// </summary>
    Round = 1,

    /// <summary>
    /// Flat beveled corner.
    /// </summary>
    Bevel = 2,
}
