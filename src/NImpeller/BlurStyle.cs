namespace Impeller;

/// <summary>
/// Specifies how blur mask filters are applied to shape edges.
/// </summary>
/// <remarks>
/// <para>
/// BlurStyle determines the visual appearance of blur effects when applied to mask filters.
/// Different styles control whether the blur extends inward, outward, or both from shape edges.
/// </para>
/// </remarks>
public enum BlurStyle
{
    /// <summary>
    /// Blur both inside and outside the shape edges (default).
    /// Creates soft edges on all sides of the shape.
    /// </summary>
    Normal = 0,

    /// <summary>
    /// Solid inside, blur outside.
    /// Keeps the shape interior solid while blurring outward from the edges.
    /// Useful for creating drop shadow effects.
    /// </summary>
    Solid = 1,

    /// <summary>
    /// Transparent inside, blur outside.
    /// Creates a glow effect with transparent interior and blurred edges extending outward.
    /// </summary>
    Outer = 2,

    /// <summary>
    /// Blur inside, sharp outside.
    /// Blurs inward from the edges while keeping the outer boundary sharp.
    /// Useful for vignette effects.
    /// </summary>
    Inner = 3,
}
