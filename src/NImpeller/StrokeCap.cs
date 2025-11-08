namespace Impeller;

/// <summary>
/// Specifies the shape of stroke endpoints.
/// </summary>
public enum StrokeCap : uint
{
    /// <summary>
    /// Flat edge perpendicular to the stroke direction (default).
    /// </summary>
    Butt = 0,

    /// <summary>
    /// Rounded edge extending half the stroke width beyond the endpoint.
    /// </summary>
    Round = 1,

    /// <summary>
    /// Square edge extending half the stroke width beyond the endpoint.
    /// </summary>
    Square = 2,
}
