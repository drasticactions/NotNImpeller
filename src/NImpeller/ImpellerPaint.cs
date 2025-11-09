using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents a paint object that defines how shapes and paths are rendered.
/// </summary>
/// <remarks>
/// <para>
/// An <see cref="ImpellerPaint"/> object encapsulates style information such as color,
/// stroke width, draw style (fill or stroke), and blend mode.
/// </para>
/// <para>
/// Paint objects are mutable and can be reused across multiple drawing operations.
/// Modifying a paint object affects subsequent draw calls but does not affect
/// previously recorded commands in a display list.
/// </para>
/// <para>
/// The paint implements <see cref="IDisposable"/> and should be disposed when no longer needed.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// using var paint = new ImpellerPaint();
/// paint.SetColor(Color.Red);
/// paint.SetDrawStyle(DrawStyle.Fill);
///
/// builder.DrawRect(new Rect(0, 0, 100, 100), paint);
///
/// // Reuse paint with different color
/// paint.SetColor(Color.Blue);
/// builder.DrawRect(new Rect(150, 0, 100, 100), paint);
/// </code>
/// </example>
public sealed class ImpellerPaint : IDisposable
{
    private readonly ImpellerPaintHandle _handle;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerPaint"/> class.
    /// </summary>
    public ImpellerPaint()
    {
        unsafe
        {
            ImpellerPaint_* nativeHandle = NativeMethods.ImpellerPaintNew();
            _handle = new ImpellerPaintHandle((nint)nativeHandle);
        }
    }

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native paint pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs. Improper use can lead to memory corruption or crashes.
    /// </para>
    /// </remarks>
    internal IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Sets the color for this paint.
    /// </summary>
    /// <param name="color">The color to set.</param>
    /// <remarks>
    /// The color is used for fill or stroke operations depending on the draw style.
    /// </remarks>
    public void SetColor(Color color)
    {
        unsafe
        {
            ImpellerColor nativeColor = new()
            {
                red = color.R,
                green = color.G,
                blue = color.B,
                alpha = color.A,
                color_space = (uint)color.ColorSpace,
            };

            NativeMethods.ImpellerPaintSetColor(
                (ImpellerPaint_*)_handle.DangerousGetHandle(),
                &nativeColor);
        }
    }

    /// <summary>
    /// Sets the draw style (fill or stroke).
    /// </summary>
    /// <param name="style">The draw style.</param>
    /// <remarks>
    /// Fill style fills the interior of shapes, while stroke style draws only the outline.
    /// </remarks>
    public void SetDrawStyle(DrawStyle style)
    {
        unsafe
        {
            NativeMethods.ImpellerPaintSetDrawStyle(
                (ImpellerPaint_*)_handle.DangerousGetHandle(),
                (uint)style);
        }
    }

    /// <summary>
    /// Sets the stroke width for stroke operations.
    /// </summary>
    /// <param name="width">The stroke width in pixels.</param>
    /// <remarks>
    /// This property only affects drawing when the draw style is set to <see cref="DrawStyle.Stroke"/>.
    /// </remarks>
    public void SetStrokeWidth(float width)
    {
        unsafe
        {
            NativeMethods.ImpellerPaintSetStrokeWidth(
                (ImpellerPaint_*)_handle.DangerousGetHandle(),
                width);
        }
    }

    /// <summary>
    /// Sets the stroke cap style for line endpoints.
    /// </summary>
    /// <param name="cap">The stroke cap style.</param>
    /// <remarks>
    /// This property only affects drawing when the draw style is set to <see cref="DrawStyle.Stroke"/>.
    /// </remarks>
    public void SetStrokeCap(StrokeCap cap)
    {
        unsafe
        {
            NativeMethods.ImpellerPaintSetStrokeCap(
                (ImpellerPaint_*)_handle.DangerousGetHandle(),
                (uint)cap);
        }
    }

    /// <summary>
    /// Sets the stroke join style for connected line segments.
    /// </summary>
    /// <param name="join">The stroke join style.</param>
    /// <remarks>
    /// This property only affects drawing when the draw style is set to <see cref="DrawStyle.Stroke"/>.
    /// </remarks>
    public void SetStrokeJoin(StrokeJoin join)
    {
        unsafe
        {
            NativeMethods.ImpellerPaintSetStrokeJoin(
                (ImpellerPaint_*)_handle.DangerousGetHandle(),
                (uint)join);
        }
    }

    /// <summary>
    /// Sets the stroke miter limit.
    /// </summary>
    /// <param name="miter">The miter limit value.</param>
    /// <remarks>
    /// The miter limit controls when miter joins are converted to bevel joins.
    /// This property only affects drawing when the stroke join is set to <see cref="StrokeJoin.Miter"/>.
    /// </remarks>
    public void SetStrokeMiter(float miter)
    {
        unsafe
        {
            NativeMethods.ImpellerPaintSetStrokeMiter(
                (ImpellerPaint_*)_handle.DangerousGetHandle(),
                miter);
        }
    }

    /// <summary>
    /// Sets the blend mode for this paint.
    /// </summary>
    /// <param name="mode">The blend mode.</param>
    /// <remarks>
    /// The blend mode determines how the source color (from this paint) is combined
    /// with the destination color (already on the surface).
    /// </remarks>
    public void SetBlendMode(BlendMode mode)
    {
        unsafe
        {
            NativeMethods.ImpellerPaintSetBlendMode(
                (ImpellerPaint_*)_handle.DangerousGetHandle(),
                (uint)mode);
        }
    }

    /// <summary>
    /// Sets a color source (such as a gradient) for this paint.
    /// </summary>
    /// <param name="colorSource">The color source to use for rendering.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="colorSource"/> is null.</exception>
    /// <remarks>
    /// <para>
    /// When a color source is set, it replaces any solid color previously set with <see cref="SetColor"/>.
    /// Color sources and solid colors are mutually exclusive - only one can be active at a time.
    /// </para>
    /// <para>
    /// The color source can be used with both <see cref="DrawStyle.Fill"/> and <see cref="DrawStyle.Stroke"/>
    /// operations. For stroke operations, the gradient follows the stroke path.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// using var gradient = ImpellerColorSource.CreateLinearGradient(
    ///     startPoint: new Point(0, 0),
    ///     endPoint: new Point(200, 0),
    ///     colors: new[] { Color.Red, Color.Blue });
    ///
    /// using var paint = new ImpellerPaint();
    /// paint.SetColorSource(gradient);
    /// paint.SetDrawStyle(DrawStyle.Fill);
    ///
    /// // Draw rectangle filled with gradient
    /// builder.DrawRect(new Rect(0, 0, 200, 100), paint);
    ///
    /// // Reuse paint with stroke
    /// paint.SetDrawStyle(DrawStyle.Stroke);
    /// paint.SetStrokeWidth(5);
    /// builder.DrawOval(new Rect(250, 0, 200, 100), paint);
    /// </code>
    /// </example>
    public void SetColorSource(ImpellerColorSource colorSource)
    {
        if (colorSource == null)
        {
            throw new ArgumentNullException(nameof(colorSource));
        }

        unsafe
        {
            NativeMethods.ImpellerPaintSetColorSource(
                (ImpellerPaint_*)_handle.DangerousGetHandle(),
                (ImpellerColorSource_*)colorSource.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Releases all resources used by the <see cref="ImpellerPaint"/>.
    /// </summary>
    /// <remarks>
    /// This method is safe to call multiple times. After the first call, subsequent calls have no effect.
    /// The underlying native resources will be released via the SafeHandle finalizer if Dispose is not called.
    /// </remarks>
    /// <summary>
    /// Sets a color filter for this paint, transforming colors during rendering.
    /// </summary>
    /// <param name="filter">The color filter to apply, or null to clear the current filter.</param>
    /// <remarks>
    /// <para>
    /// Color filters transform the color of rendered content without changing geometry.
    /// When a color filter is set, it affects all drawing operations including fills, strokes, and text.
    /// </para>
    /// <para>
    /// If a color source (gradient) is also set, the color filter is applied to the gradient result.
    /// </para>
    /// <para>
    /// Pass null to remove the current color filter and return to normal color processing.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// using var paint = new ImpellerPaint();
    /// using var tintFilter = ImpellerColorFilter.CreateBlend(Color.Red, BlendMode.SourceOver);
    /// paint.SetColorFilter(tintFilter);
    /// builder.DrawRect(new Rect(0, 0, 200, 100), paint);
    /// </code>
    /// </example>
    public void SetColorFilter(ImpellerColorFilter? filter)
    {
        unsafe
        {
            var filterPtr = filter == null ? null : (ImpellerColorFilter_*)filter.DangerousGetHandle();
            NativeMethods.ImpellerPaintSetColorFilter((ImpellerPaint_*)_handle.DangerousGetHandle(), filterPtr);
        }
    }

    /// <summary>
    /// Sets an image filter for this paint, applying post-processing effects to rasterized content.
    /// </summary>
    /// <param name="filter">The image filter to apply, or null to clear the current filter.</param>
    /// <remarks>
    /// <para>
    /// Image filters apply effects to the final rasterized result after shapes are drawn.
    /// Common effects include blur, dilation, erosion, matrix transforms, and compositions.
    /// </para>
    /// <para>
    /// Image filters affect the entire rendered result, not individual primitives.
    /// </para>
    /// <para>
    /// Pass null to remove the current image filter and return to unfiltered rendering.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// using var paint = new ImpellerPaint();
    /// using var blurFilter = ImpellerImageFilter.CreateBlur(5.0f);
    /// paint.SetImageFilter(blurFilter);
    /// builder.DrawRect(new Rect(0, 0, 200, 100), paint);
    /// </code>
    /// </example>
    public void SetImageFilter(ImpellerImageFilter? filter)
    {
        unsafe
        {
            var filterPtr = filter == null ? null : (ImpellerImageFilter_*)filter.DangerousGetHandle();
            NativeMethods.ImpellerPaintSetImageFilter((ImpellerPaint_*)_handle.DangerousGetHandle(), filterPtr);
        }
    }

    /// <summary>
    /// Sets a mask filter for this paint, applying edge effects to shapes.
    /// </summary>
    /// <param name="filter">The mask filter to apply, or null to clear the current filter.</param>
    /// <remarks>
    /// <para>
    /// Mask filters apply effects to shape edges such as blur for soft shadows and glows.
    /// They affect the shape boundary and can create various edge effects based on the blur style.
    /// </para>
    /// <para>
    /// Mask filters work with both filled and stroked shapes, affecting the edges according to
    /// the configured blur style (Normal, Solid, Outer, or Inner).
    /// </para>
    /// <para>
    /// Pass null to remove the current mask filter and return to sharp edges.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// using var paint = new ImpellerPaint();
    /// using var shadowFilter = ImpellerMaskFilter.CreateBlur(BlurStyle.Solid, 5.0f);
    /// paint.SetMaskFilter(shadowFilter);
    /// builder.DrawRect(new Rect(50, 50, 200, 100), paint);
    /// </code>
    /// </example>
    public void SetMaskFilter(ImpellerMaskFilter? filter)
    {
        unsafe
        {
            var filterPtr = filter == null ? null : (ImpellerMaskFilter_*)filter.DangerousGetHandle();
            NativeMethods.ImpellerPaintSetMaskFilter((ImpellerPaint_*)_handle.DangerousGetHandle(), filterPtr);
        }
    }

    public void Dispose()
    {
        _handle.Dispose();
    }
}