namespace Impeller;

/// <summary>
/// Specifies corner radii for rounded rectangles.
/// </summary>
/// <remarks>
/// <para>
/// Each corner can have different horizontal and vertical radii, allowing for elliptical corners.
/// The <see cref="Point"/> type is used for each corner, where X represents the horizontal radius
/// and Y represents the vertical radius.
/// </para>
/// <para>
/// Use factory methods for common cases:
/// <code>
/// // All corners with same circular radius
/// var radii = RoundingRadii.Uniform(10f);
///
/// // All corners with same elliptical radius
/// var radii = RoundingRadii.Uniform(10f, 5f);
///
/// // Top and bottom corners with different radii
/// var radii = RoundingRadii.Symmetric(new Point(10, 10), new Point(20, 20));
/// </code>
/// </para>
/// </remarks>
public readonly struct RoundingRadii
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RoundingRadii"/> struct.
    /// </summary>
    /// <param name="topLeft">The top-left corner radius.</param>
    /// <param name="topRight">The top-right corner radius.</param>
    /// <param name="bottomRight">The bottom-right corner radius.</param>
    /// <param name="bottomLeft">The bottom-left corner radius.</param>
    public RoundingRadii(Point topLeft, Point topRight, Point bottomRight, Point bottomLeft)
    {
        this.TopLeft = topLeft;
        this.TopRight = topRight;
        this.BottomRight = bottomRight;
        this.BottomLeft = bottomLeft;
    }

    /// <summary>
    /// Gets the top-left corner radius.
    /// </summary>
    public Point TopLeft { get; init; }

    /// <summary>
    /// Gets the top-right corner radius.
    /// </summary>
    public Point TopRight { get; init; }

    /// <summary>
    /// Gets the bottom-right corner radius.
    /// </summary>
    public Point BottomRight { get; init; }

    /// <summary>
    /// Gets the bottom-left corner radius.
    /// </summary>
    public Point BottomLeft { get; init; }

    /// <summary>
    /// Creates a <see cref="RoundingRadii"/> with the same circular radius for all corners.
    /// </summary>
    /// <param name="radius">The radius to use for all corners (both horizontal and vertical).</param>
    /// <returns>A <see cref="RoundingRadii"/> with uniform circular corners.</returns>
    public static RoundingRadii Uniform(float radius)
    {
        var point = new Point(radius, radius);
        return new RoundingRadii(point, point, point, point);
    }

    /// <summary>
    /// Creates a <see cref="RoundingRadii"/> with the same elliptical radius for all corners.
    /// </summary>
    /// <param name="radiusX">The horizontal radius to use for all corners.</param>
    /// <param name="radiusY">The vertical radius to use for all corners.</param>
    /// <returns>A <see cref="RoundingRadii"/> with uniform elliptical corners.</returns>
    public static RoundingRadii Uniform(float radiusX, float radiusY)
    {
        var point = new Point(radiusX, radiusY);
        return new RoundingRadii(point, point, point, point);
    }

    /// <summary>
    /// Creates a <see cref="RoundingRadii"/> with symmetric radii for top and bottom corners.
    /// </summary>
    /// <param name="topRadius">The radius to use for both top corners.</param>
    /// <param name="bottomRadius">The radius to use for both bottom corners.</param>
    /// <returns>A <see cref="RoundingRadii"/> with symmetric top/bottom corners.</returns>
    public static RoundingRadii Symmetric(Point topRadius, Point bottomRadius)
    {
        return new RoundingRadii(topRadius, topRadius, bottomRadius, bottomRadius);
    }
}
