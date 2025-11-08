using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents an immutable mask filter that applies edge effects to shapes.
/// </summary>
/// <remarks>
/// <para>
/// An <see cref="ImpellerMaskFilter"/> applies visual effects to the edges of rendered shapes.
/// The primary use case is blur effects for creating soft shadows, glows, and other edge treatments.
/// </para>
/// <para>
/// Mask filters work with both filled and stroked shapes, affecting the shape boundary according to
/// the configured blur style:
/// <list type="bullet">
/// <item><description><strong>Normal:</strong> Blur both inside and outside the shape edges (soft all around).</description></item>
/// <item><description><strong>Solid:</strong> Solid interior with blur outside (drop shadow effect).</description></item>
/// <item><description><strong>Outer:</strong> Transparent interior with blur outside (glow effect).</description></item>
/// <item><description><strong>Inner:</strong> Blur inside with sharp exterior (vignette effect).</description></item>
/// </list>
/// </para>
/// <para>
/// Mask filters are immutable once created and can be safely cached and reused across multiple
/// drawing operations. They implement <see cref="IDisposable"/> and should be disposed when no longer needed.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// // Create a soft shadow effect
/// using var shadowFilter = ImpellerMaskFilter.CreateBlur(BlurStyle.Solid, 5.0f);
///
/// // Create a glow effect
/// using var glowFilter = ImpellerMaskFilter.CreateBlur(BlurStyle.Outer, 8.0f);
///
/// // Apply to paint
/// using var paint = new ImpellerPaint();
/// paint.SetColor(Color.Red);
/// paint.SetMaskFilter(shadowFilter);
/// builder.DrawRect(new Rect(50, 50, 200, 100), paint);
/// </code>
/// </example>
public sealed class ImpellerMaskFilter : IDisposable
{
    private readonly ImpellerMaskFilterHandle _handle;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerMaskFilter"/> class.
    /// </summary>
    /// <param name="handle">The native mask filter handle.</param>
    internal ImpellerMaskFilter(ImpellerMaskFilterHandle handle)
    {
        _handle = handle;
    }

    /// <summary>
    /// Gets a value indicating whether the mask filter handle is invalid.
    /// </summary>
    /// <remarks>
    /// A mask filter is invalid if creation failed, typically due to insufficient memory
    /// or invalid parameters. Invalid mask filters should not be used for rendering.
    /// </remarks>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native mask filter pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs. Improper use can lead to memory corruption or crashes.
    /// </para>
    /// <para>
    /// The returned pointer is only valid while this <see cref="ImpellerMaskFilter"/> instance is alive.
    /// Do not cache the pointer beyond the lifetime of the object.
    /// </para>
    /// </remarks>
    public IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Gets the internal handle for use by other Impeller components.
    /// </summary>
    internal ImpellerMaskFilterHandle Handle => _handle;

    /// <summary>
    /// Creates a mask filter that applies blur to shape edges with the specified style and sigma.
    /// </summary>
    /// <param name="style">The blur style controlling how blur is applied to edges.</param>
    /// <param name="sigma">The blur radius (standard deviation). Must be non-negative.</param>
    /// <returns>A new <see cref="ImpellerMaskFilter"/> instance.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="sigma"/> is negative or <paramref name="style"/> is invalid.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the native filter creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Blur radius is approximately 3× the sigma value. For example, sigma=5.0 creates
    /// a blur radius of about 15 pixels.
    /// </para>
    /// <para>
    /// A sigma of 0.0 creates an identity filter (no blur effect).
    /// </para>
    /// <para>
    /// The blur style determines where the blur is applied:
    /// <list type="bullet">
    /// <item><description><strong>Normal:</strong> Blurs both inward and outward from edges, creating soft edges all around.</description></item>
    /// <item><description><strong>Solid:</strong> Keeps the interior solid while blurring outward. Perfect for drop shadows.</description></item>
    /// <item><description><strong>Outer:</strong> Makes the interior transparent while blurring outward. Creates glow effects.</description></item>
    /// <item><description><strong>Inner:</strong> Blurs inward from edges while keeping the outer boundary sharp. Useful for vignettes.</description></item>
    /// </list>
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Soft shadow (drop shadow effect)
    /// var shadow = ImpellerMaskFilter.CreateBlur(BlurStyle.Solid, 5.0f);
    ///
    /// // Glow effect
    /// var glow = ImpellerMaskFilter.CreateBlur(BlurStyle.Outer, 8.0f);
    ///
    /// // Soft edges (normal blur)
    /// var soft = ImpellerMaskFilter.CreateBlur(BlurStyle.Normal, 3.0f);
    ///
    /// // Vignette effect
    /// var vignette = ImpellerMaskFilter.CreateBlur(BlurStyle.Inner, 6.0f);
    /// </code>
    /// </example>
    public static ImpellerMaskFilter CreateBlur(BlurStyle style, float sigma)
    {
        if (!Enum.IsDefined(typeof(BlurStyle), style))
        {
            throw new ArgumentException($"Invalid blur style: {style}. Must be one of: Normal, Solid, Outer, Inner.", nameof(style));
        }

        if (sigma < 0)
        {
            throw new ArgumentException($"Sigma must be non-negative. Provided: {sigma}", nameof(sigma));
        }

        unsafe
        {
            var handle = NativeMethods.ImpellerMaskFilterCreateBlurNew((uint)style, sigma);

            if (handle == null)
            {
                throw new InvalidOperationException("Failed to create blur mask filter. The native API returned null.");
            }

            return new ImpellerMaskFilter(new ImpellerMaskFilterHandle((nint)handle));
        }
    }

    /// <summary>
    /// Releases the native resources associated with this mask filter.
    /// </summary>
    public void Dispose()
    {
        _handle.Dispose();
        GC.SuppressFinalize(this);
    }
}
