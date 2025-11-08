namespace Impeller;

/// <summary>
/// Represents a 2D point with X and Y coordinates.
/// </summary>
public readonly struct Point
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Point"/> struct.
    /// </summary>
    /// <param name="x">The X coordinate.</param>
    /// <param name="y">The Y coordinate.</param>
    public Point(float x, float y)
    {
        this.X = x;
        this.Y = y;
    }

    /// <summary>
    /// Gets the X coordinate.
    /// </summary>
    public float X { get; init; }

    /// <summary>
    /// Gets the Y coordinate.
    /// </summary>
    public float Y { get; init; }
}
