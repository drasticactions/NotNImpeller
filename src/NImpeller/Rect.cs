namespace Impeller;

/// <summary>
/// Represents a rectangle with position (X, Y) and dimensions (Width, Height).
/// </summary>
public readonly struct Rect
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Rect"/> struct.
    /// </summary>
    /// <param name="x">The X coordinate of the top-left corner.</param>
    /// <param name="y">The Y coordinate of the top-left corner.</param>
    /// <param name="width">The width of the rectangle.</param>
    /// <param name="height">The height of the rectangle.</param>
    public Rect(float x, float y, float width, float height)
    {
        this.X = x;
        this.Y = y;
        this.Width = width;
        this.Height = height;
    }

    /// <summary>
    /// Gets the X coordinate of the top-left corner.
    /// </summary>
    public float X { get; init; }

    /// <summary>
    /// Gets the Y coordinate of the top-left corner.
    /// </summary>
    public float Y { get; init; }

    /// <summary>
    /// Gets the width of the rectangle.
    /// </summary>
    public float Width { get; init; }

    /// <summary>
    /// Gets the height of the rectangle.
    /// </summary>
    public float Height { get; init; }
}
