// <copyright file="ImpellerPathBuilder.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using Impeller.Internal;

namespace Impeller;

/// <summary>
/// A builder for constructing vector paths with lines, curves, and shapes.
/// </summary>
/// <remarks>
/// <para>
/// An <see cref="ImpellerPathBuilder"/> allows you to construct complex vector paths
/// by adding line segments, B√©zier curves, and complete shapes. Once construction is
/// complete, call <see cref="CreatePath"/> to create an immutable <see cref="ImpellerPath"/>.
/// </para>
/// <para>
/// The builder can be reused after calling <see cref="CreatePath"/> to create additional paths.
/// </para>
/// <para>
/// Path commands are additive - each command extends the current path from the last point.
/// Use <see cref="MoveTo"/> to start a new sub-path without connecting to the previous point.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// // Create a triangle
/// using var builder = ImpellerPathBuilder.Create();
/// builder.MoveTo(new Point(100, 50));
/// builder.LineTo(new Point(150, 150));
/// builder.LineTo(new Point(50, 150));
/// builder.Close();
/// using var trianglePath = builder.CreatePath();
///
/// // Create a curved path
/// builder.MoveTo(new Point(0, 100));
/// builder.CubicCurveTo(
///     control1: new Point(50, 0),
///     control2: new Point(100, 200),
///     end: new Point(150, 100));
/// using var curvePath = builder.CreatePath();
/// </code>
/// </example>
public sealed class ImpellerPathBuilder : IDisposable
{
    private readonly ImpellerPathBuilderHandle _handle;

    private ImpellerPathBuilder(ImpellerPathBuilderHandle handle)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
    }

    /// <summary>
    /// Creates a new path builder.
    /// </summary>
    /// <returns>A new <see cref="ImpellerPathBuilder"/> instance.</returns>
    public static ImpellerPathBuilder Create()
    {
        unsafe
        {
            ImpellerPathBuilder_* nativeHandle = NativeMethods.ImpellerPathBuilderNew();
            var handle = new ImpellerPathBuilderHandle((nint)nativeHandle);
            return new ImpellerPathBuilder(handle);
        }
    }

    /// <summary>
    /// Creates an immutable path from the current path commands.
    /// </summary>
    /// <param name="fillType">
    /// The fill rule to use when filling the path. Defaults to <see cref="FillType.NonZero"/>.
    /// </param>
    /// <returns>A new <see cref="ImpellerPath"/> containing the recorded path commands.</returns>
    /// <remarks>
    /// The builder remains valid after this call and can continue recording commands
    /// for additional paths. The path is taken from the builder (not copied), so the
    /// builder starts with an empty path after this call.
    /// </remarks>
    public ImpellerPath CreatePath(FillType fillType = FillType.NonZero)
    {
        unsafe
        {
            ImpellerPath_* nativeHandle = NativeMethods.ImpellerPathBuilderTakePathNew(
                (ImpellerPathBuilder_*)_handle.DangerousGetHandle(),
                (uint)fillType);

            var handle = new ImpellerPathHandle((nint)nativeHandle);
            return new ImpellerPath(handle);
        }
    }

    /// <summary>
    /// Moves the current point to the specified location without drawing a line.
    /// </summary>
    /// <param name="location">The point to move to.</param>
    /// <remarks>
    /// This starts a new sub-path. Subsequent drawing commands will begin from this point.
    /// </remarks>
    public void MoveTo(Point location)
    {
        unsafe
        {
            ImpellerPoint nativePoint = new ImpellerPoint
            {
                x = location.X,
                y = location.Y,
            };

            NativeMethods.ImpellerPathBuilderMoveTo(
                (ImpellerPathBuilder_*)_handle.DangerousGetHandle(),
                &nativePoint);
        }
    }

    /// <summary>
    /// Adds a straight line from the current point to the specified location.
    /// </summary>
    /// <param name="location">The end point of the line.</param>
    /// <remarks>
    /// If there is no current point (no prior MoveTo or drawing command), this method
    /// implicitly starts at the origin (0, 0).
    /// </remarks>
    public void LineTo(Point location)
    {
        unsafe
        {
            ImpellerPoint nativePoint = new ImpellerPoint
            {
                x = location.X,
                y = location.Y,
            };

            NativeMethods.ImpellerPathBuilderLineTo(
                (ImpellerPathBuilder_*)_handle.DangerousGetHandle(),
                &nativePoint);
        }
    }

    /// <summary>
    /// Adds a quadratic B√©zier curve from the current point to the end point.
    /// </summary>
    /// <param name="controlPoint">The control point that shapes the curve.</param>
    /// <param name="endPoint">The end point of the curve.</param>
    /// <remarks>
    /// A quadratic curve has one control point. The curve starts at the current point,
    /// is pulled toward the control point, and ends at the end point. The curve does not
    /// pass through the control point.
    /// </remarks>
    public void QuadraticCurveTo(Point controlPoint, Point endPoint)
    {
        unsafe
        {
            ImpellerPoint nativeControl = new ImpellerPoint
            {
                x = controlPoint.X,
                y = controlPoint.Y,
            };

            ImpellerPoint nativeEnd = new ImpellerPoint
            {
                x = endPoint.X,
                y = endPoint.Y,
            };

            NativeMethods.ImpellerPathBuilderQuadraticCurveTo(
                (ImpellerPathBuilder_*)_handle.DangerousGetHandle(),
                &nativeControl,
                &nativeEnd);
        }
    }

    /// <summary>
    /// Adds a cubic B√©zier curve from the current point to the end point.
    /// </summary>
    /// <param name="control1">The first control point.</param>
    /// <param name="control2">The second control point.</param>
    /// <param name="end">The end point of the curve.</param>
    /// <remarks>
    /// <para>
    /// A cubic curve has two control points. The curve starts at the current point,
    /// is shaped by both control points, and ends at the end point. The curve does not
    /// pass through the control points.
    /// </para>
    /// <para>
    /// Cubic curves provide more control than quadratic curves and are commonly used
    /// for smooth, complex shapes.
    /// </para>
    /// </remarks>
    public void CubicCurveTo(Point control1, Point control2, Point end)
    {
        unsafe
        {
            ImpellerPoint nativeControl1 = new ImpellerPoint
            {
                x = control1.X,
                y = control1.Y,
            };

            ImpellerPoint nativeControl2 = new ImpellerPoint
            {
                x = control2.X,
                y = control2.Y,
            };

            ImpellerPoint nativeEnd = new ImpellerPoint
            {
                x = end.X,
                y = end.Y,
            };

            NativeMethods.ImpellerPathBuilderCubicCurveTo(
                (ImpellerPathBuilder_*)_handle.DangerousGetHandle(),
                &nativeControl1,
                &nativeControl2,
                &nativeEnd);
        }
    }

    /// <summary>
    /// Adds a rectangle to the path.
    /// </summary>
    /// <param name="rect">The rectangle to add.</param>
    /// <remarks>
    /// The rectangle is added as a closed sub-path (clockwise winding).
    /// </remarks>
    public void AddRect(Rect rect)
    {
        unsafe
        {
            ImpellerRect nativeRect = new ImpellerRect
            {
                x = rect.X,
                y = rect.Y,
                width = rect.Width,
                height = rect.Height,
            };

            NativeMethods.ImpellerPathBuilderAddRect(
                (ImpellerPathBuilder_*)_handle.DangerousGetHandle(),
                &nativeRect);
        }
    }

    /// <summary>
    /// Adds an oval (ellipse) inscribed in the specified bounding rectangle.
    /// </summary>
    /// <param name="bounds">The bounding rectangle for the oval.</param>
    /// <remarks>
    /// The oval is added as a closed sub-path. If the bounds form a square,
    /// this creates a circle.
    /// </remarks>
    public void AddOval(Rect bounds)
    {
        unsafe
        {
            ImpellerRect nativeRect = new ImpellerRect
            {
                x = bounds.X,
                y = bounds.Y,
                width = bounds.Width,
                height = bounds.Height,
            };

            NativeMethods.ImpellerPathBuilderAddOval(
                (ImpellerPathBuilder_*)_handle.DangerousGetHandle(),
                &nativeRect);
        }
    }

    /// <summary>
    /// Adds an arc (partial oval) to the path.
    /// </summary>
    /// <param name="ovalBounds">The bounding rectangle of the oval to arc.</param>
    /// <param name="startDegrees">The starting angle in degrees, measured clockwise from the right (3 o'clock position).</param>
    /// <param name="endDegrees">The ending angle in degrees, measured clockwise from the right (3 o'clock position).</param>
    /// <remarks>
    /// <para>
    /// The arc follows the oval's perimeter from the start angle to the end angle in a clockwise direction.
    /// Angles are in degrees: 0¬∞ is right (east), 90¬∞ is down (south), 180¬∞ is left (west), 270¬∞ is up (north).
    /// </para>
    /// <para>
    /// Example: To create a pac-man shape facing right, use startDegrees = 30 and endDegrees = 330.
    /// </para>
    /// </remarks>
    public void AddArc(Rect ovalBounds, float startDegrees, float endDegrees)
    {
        unsafe
        {
            ImpellerRect nativeRect = new ImpellerRect
            {
                x = ovalBounds.X,
                y = ovalBounds.Y,
                width = ovalBounds.Width,
                height = ovalBounds.Height,
            };

            NativeMethods.ImpellerPathBuilderAddArc(
                (ImpellerPathBuilder_*)_handle.DangerousGetHandle(),
                &nativeRect,
                startDegrees,
                endDegrees);
        }
    }

    /// <summary>
    /// Adds a rectangle with rounded corners to the path.
    /// </summary>
    /// <param name="rect">The rectangle bounds.</param>
    /// <param name="radii">The corner radii specification.</param>
    /// <remarks>
    /// Each corner can have different horizontal and vertical radii, allowing for
    /// elliptical corners. Use <see cref="RoundingRadii.Uniform"/> for circular corners.
    /// </remarks>
    public void AddRoundedRect(Rect rect, RoundingRadii radii)
    {
        unsafe
        {
            ImpellerRect nativeRect = new ImpellerRect
            {
                x = rect.X,
                y = rect.Y,
                width = rect.Width,
                height = rect.Height,
            };

            ImpellerRoundingRadii nativeRadii = new ImpellerRoundingRadii
            {
                top_left = new ImpellerPoint { x = radii.TopLeft.X, y = radii.TopLeft.Y },
                bottom_left = new ImpellerPoint { x = radii.BottomLeft.X, y = radii.BottomLeft.Y },
                top_right = new ImpellerPoint { x = radii.TopRight.X, y = radii.TopRight.Y },
                bottom_right = new ImpellerPoint { x = radii.BottomRight.X, y = radii.BottomRight.Y },
            };

            NativeMethods.ImpellerPathBuilderAddRoundedRect(
                (ImpellerPathBuilder_*)_handle.DangerousGetHandle(),
                &nativeRect,
                &nativeRadii);
        }
    }

    /// <summary>
    /// Closes the current sub-path by adding a straight line back to the starting point.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Closing a path is important for filled shapes to ensure proper rendering,
    /// especially with stroke joins at the connection point.
    /// </para>
    /// <para>
    /// After closing, subsequent drawing commands start a new sub-path from the closing point.
    /// </para>
    /// </remarks>
    public void Close()
    {
        unsafe
        {
            NativeMethods.ImpellerPathBuilderClose(
                (ImpellerPathBuilder_*)_handle.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Releases all resources used by the <see cref="ImpellerPathBuilder"/>.
    /// </summary>
    /// <remarks>
    /// This method is safe to call multiple times. After the first call, subsequent calls have no effect.
    /// The underlying native resources will be released via the SafeHandle finalizer if Dispose is not called.
    /// </remarks>
    public void Dispose()
    {
        _handle.Dispose();
    }
}
