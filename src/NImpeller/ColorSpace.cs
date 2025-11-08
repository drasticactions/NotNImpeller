namespace Impeller;

/// <summary>
/// Represents the color space for color interpretation.
/// </summary>
public enum ColorSpace : uint
{
    /// <summary>
    /// Standard RGB color space (most common).
    /// </summary>
    SRGB = 0,

    /// <summary>
    /// Display P3 color space (wider gamut, used on modern displays).
    /// </summary>
    DisplayP3 = 1,

    /// <summary>
    /// Extended sRGB color space (allows values outside [0, 1] range).
    /// </summary>
    ExtendedSRGB = 2,
}
