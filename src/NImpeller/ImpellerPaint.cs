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

    public void Dispose()
    {
        _handle.Dispose();
    }
}
