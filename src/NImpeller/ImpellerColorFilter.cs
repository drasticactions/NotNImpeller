using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents an immutable color filter that transforms colors during rendering.
/// </summary>
/// <remarks>
/// <para>
/// An <see cref="ImpellerColorFilter"/> modifies the color of rendered content without changing
/// its geometry or shape. Color filters can be applied to paint objects to affect all drawing
/// operations including fills, strokes, and text.
/// </para>
/// <para>
/// Two types of color filters are supported:
/// <list type="bullet">
/// <item><description><strong>Blend Mode:</strong> Combines a fixed color with rendered content using Porter-Duff blend modes (tinting, overlays).</description></item>
/// <item><description><strong>Color Matrix:</strong> Applies a 5×4 matrix transformation to color channels (grayscale, sepia, color adjustments).</description></item>
/// </list>
/// </para>
/// <para>
/// Color filters are immutable once created and can be safely cached and reused across multiple
/// drawing operations. They implement <see cref="IDisposable"/> and should be disposed when no longer needed.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// // Create a red tint filter
/// using var tintFilter = ImpellerColorFilter.CreateBlend(Color.Red, BlendMode.SourceOver);
///
/// // Create a grayscale filter
/// float[] grayscaleMatrix = new float[20]
/// {
///     0.33f, 0.33f, 0.33f, 0, 0,
///     0.33f, 0.33f, 0.33f, 0, 0,
///     0.33f, 0.33f, 0.33f, 0, 0,
///     0,     0,     0,     1, 0
/// };
/// using var grayscaleFilter = ImpellerColorFilter.CreateColorMatrix(grayscaleMatrix);
///
/// // Apply filter to paint
/// using var paint = new ImpellerPaint();
/// paint.SetColorFilter(tintFilter);
///
/// // Draw with color filter
/// builder.DrawRect(new Rect(0, 0, 200, 100), paint);
/// </code>
/// </example>
public sealed class ImpellerColorFilter : IDisposable
{
    private readonly ImpellerColorFilterHandle _handle;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerColorFilter"/> class.
    /// </summary>
    /// <param name="handle">The native color filter handle.</param>
    internal ImpellerColorFilter(ImpellerColorFilterHandle handle)
    {
        _handle = handle;
    }

    /// <summary>
    /// Gets a value indicating whether the color filter handle is invalid.
    /// </summary>
    /// <remarks>
    /// A color filter is invalid if creation failed, typically due to insufficient memory
    /// or invalid parameters. Invalid color filters should not be used for rendering.
    /// </remarks>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native color filter pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs. Improper use can lead to memory corruption or crashes.
    /// </para>
    /// <para>
    /// The returned pointer is only valid while this <see cref="ImpellerColorFilter"/> instance is alive.
    /// Do not cache the pointer beyond the lifetime of the object.
    /// </para>
    /// </remarks>
    public IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Gets the internal handle for use by other Impeller components.
    /// </summary>
    internal ImpellerColorFilterHandle Handle => _handle;

    /// <summary>
    /// Creates a color filter that blends a fixed color with rendered content using a blend mode.
    /// </summary>
    /// <param name="color">The color to blend with rendered content.</param>
    /// <param name="blendMode">The Porter-Duff blend mode to use for combining colors.</param>
    /// <returns>A new <see cref="ImpellerColorFilter"/> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="color"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="blendMode"/> is not a valid enum value.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the native filter creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Blend mode color filters combine a constant color with the rendered content using Porter-Duff
    /// compositing operations. Common use cases include:
    /// <list type="bullet">
    /// <item><description><strong>Tinting:</strong> Use BlendMode.SourceOver with a semi-transparent color to tint content.</description></item>
    /// <item><description><strong>Color Replacement:</strong> Use BlendMode.Source to completely replace colors.</description></item>
    /// <item><description><strong>Darkening:</strong> Use BlendMode.Multiply to darken content.</description></item>
    /// <item><description><strong>Lightening:</strong> Use BlendMode.ColorDodge to lighten content.</description></item>
    /// </list>
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Create a semi-transparent red tint
    /// var tint = ImpellerColorFilter.CreateBlend(
    ///     Color.FromRGBA(1.0f, 0.0f, 0.0f, 0.5f),
    ///     BlendMode.SourceOver);
    ///
    /// // Create a darkening filter
    /// var darken = ImpellerColorFilter.CreateBlend(
    ///     Color.FromRGB(0.5f, 0.5f, 0.5f),
    ///     BlendMode.Multiply);
    /// </code>
    /// </example>
    public static ImpellerColorFilter CreateBlend(Color color, BlendMode blendMode)
    {
        ArgumentNullException.ThrowIfNull(color);

        if (!Enum.IsDefined(typeof(BlendMode), blendMode))
        {
            throw new ArgumentException($"Invalid blend mode: {blendMode}. Must be a valid BlendMode enum value.", nameof(blendMode));
        }

        unsafe
        {
            var nativeColor = new ImpellerColor
            {
                red = color.R,
                green = color.G,
                blue = color.B,
                alpha = color.A,
                color_space = (uint)color.ColorSpace,
            };

            var handle = NativeMethods.ImpellerColorFilterCreateBlendNew(&nativeColor, (uint)blendMode);

            if (handle == null)
            {
                throw new InvalidOperationException("Failed to create blend color filter. The native API returned null.");
            }

            return new ImpellerColorFilter(new ImpellerColorFilterHandle((nint)handle));
        }
    }

    /// <summary>
    /// Creates a color filter that applies a 5×4 matrix transformation to color channels.
    /// </summary>
    /// <param name="matrix">A 20-element array representing the 5×4 color matrix in row-major order.</param>
    /// <returns>A new <see cref="ImpellerColorFilter"/> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="matrix"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="matrix"/> length is not exactly 20.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the native filter creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Color matrix filters transform RGBA colors using a 5×4 matrix. The matrix is applied as:
    /// <code>
    /// R' = R*m[0] + G*m[1] + B*m[2] + A*m[3] + m[4]
    /// G' = R*m[5] + G*m[6] + B*m[7] + A*m[8] + m[9]
    /// B' = R*m[10] + G*m[11] + B*m[12] + A*m[13] + m[14]
    /// A' = R*m[15] + G*m[16] + B*m[17] + A*m[18] + m[19]
    /// </code>
    /// </para>
    /// <para>
    /// The matrix array contains 20 elements in row-major order:
    /// <code>
    /// [ m[0]  m[1]  m[2]  m[3]  m[4]  ]  // Red channel transform
    /// [ m[5]  m[6]  m[7]  m[8]  m[9]  ]  // Green channel transform
    /// [ m[10] m[11] m[12] m[13] m[14] ]  // Blue channel transform
    /// [ m[15] m[16] m[17] m[18] m[19] ]  // Alpha channel transform
    /// </code>
    /// </para>
    /// <para>
    /// Common matrix transformations include:
    /// <list type="bullet">
    /// <item><description><strong>Grayscale:</strong> Set R/G/B rows to (0.33, 0.33, 0.33, 0, 0)</description></item>
    /// <item><description><strong>Sepia:</strong> Use appropriate coefficients for warm brown tones</description></item>
    /// <item><description><strong>Invert:</strong> Use (-1, 0, 0, 0, 1) pattern for each RGB channel</description></item>
    /// <item><description><strong>Brightness:</strong> Adjust translation values (m[4], m[9], m[14])</description></item>
    /// <item><description><strong>Contrast:</strong> Scale diagonal values and adjust translation</description></item>
    /// </list>
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Grayscale filter
    /// float[] grayscale = new float[20]
    /// {
    ///     0.33f, 0.33f, 0.33f, 0, 0,
    ///     0.33f, 0.33f, 0.33f, 0, 0,
    ///     0.33f, 0.33f, 0.33f, 0, 0,
    ///     0,     0,     0,     1, 0
    /// };
    /// var grayscaleFilter = ImpellerColorFilter.CreateColorMatrix(grayscale);
    ///
    /// // Sepia filter
    /// float[] sepia = new float[20]
    /// {
    ///     0.393f, 0.769f, 0.189f, 0, 0,
    ///     0.349f, 0.686f, 0.168f, 0, 0,
    ///     0.272f, 0.534f, 0.131f, 0, 0,
    ///     0,      0,      0,      1, 0
    /// };
    /// var sepiaFilter = ImpellerColorFilter.CreateColorMatrix(sepia);
    ///
    /// // Invert colors
    /// float[] invert = new float[20]
    /// {
    ///     -1, 0,  0,  0, 1,
    ///     0,  -1, 0,  0, 1,
    ///     0,  0,  -1, 0, 1,
    ///     0,  0,  0,  1, 0
    /// };
    /// var invertFilter = ImpellerColorFilter.CreateColorMatrix(invert);
    /// </code>
    /// </example>
    public static ImpellerColorFilter CreateColorMatrix(float[] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        if (matrix.Length != 20)
        {
            throw new ArgumentException($"Color matrix must contain exactly 20 elements (5×4 matrix in row-major order). Provided: {matrix.Length} elements.", nameof(matrix));
        }

        unsafe
        {
            var colorMatrix = new ImpellerColorMatrix();
            for (int i = 0; i < 20; i++)
            {
                colorMatrix.m[i] = matrix[i];
            }

            var handle = NativeMethods.ImpellerColorFilterCreateColorMatrixNew(&colorMatrix);

            if (handle == null)
            {
                throw new InvalidOperationException("Failed to create color matrix filter. The native API returned null.");
            }

            return new ImpellerColorFilter(new ImpellerColorFilterHandle((nint)handle));
        }
    }

    /// <summary>
    /// Releases the native resources associated with this color filter.
    /// </summary>
    public void Dispose()
    {
        _handle.Dispose();
        GC.SuppressFinalize(this);
    }
}
