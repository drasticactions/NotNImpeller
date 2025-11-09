using System.Runtime.InteropServices;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents an immutable color source for fills and strokes, such as gradients.
/// </summary>
/// <remarks>
/// <para>
/// An <see cref="ImpellerColorSource"/> provides color information for rendering operations.
/// The primary use case is gradient fills, which allow smooth color transitions across shapes.
/// </para>
/// <para>
/// Color sources are immutable once created and can be safely cached and reused across multiple
/// drawing operations. They are thread-safe for use in rendering but should not be shared across
/// threads during disposal.
/// </para>
/// <para>
/// Four types of gradients are supported:
/// <list type="bullet">
/// <item><description><strong>Linear:</strong> Color transition along a line from start to end point.</description></item>
/// <item><description><strong>Radial:</strong> Color transition radiating outward from a center point to a radius.</description></item>
/// <item><description><strong>Conical:</strong> Color transition between two circles (start and end centers with radii).</description></item>
/// <item><description><strong>Sweep:</strong> Color transition rotating around a center point within an angular range.</description></item>
/// </list>
/// </para>
/// <para>
/// The color source implements <see cref="IDisposable"/> and should be disposed when no longer needed.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// // Create a linear gradient from red to blue
/// using var gradient = ImpellerColorSource.CreateLinearGradient(
///     startPoint: new Point(0, 0),
///     endPoint: new Point(200, 0),
///     colors: new[] { Color.Red, Color.Blue });
///
/// // Apply gradient to paint
/// using var paint = new ImpellerPaint();
/// paint.SetColorSource(gradient);
///
/// // Draw with gradient
/// builder.DrawRect(new Rect(0, 0, 200, 100), paint);
/// </code>
/// </example>
public sealed class ImpellerColorSource : IDisposable
{
    private readonly ImpellerColorSourceHandle _handle;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerColorSource"/> class.
    /// </summary>
    /// <param name="handle">The native color source handle.</param>
    internal ImpellerColorSource(ImpellerColorSourceHandle handle)
    {
        _handle = handle;
    }

    /// <summary>
    /// Gets a value indicating whether the color source handle is invalid.
    /// </summary>
    /// <remarks>
    /// A color source is invalid if creation failed, typically due to insufficient memory
    /// or invalid parameters. Invalid color sources should not be used for rendering.
    /// </remarks>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native color source pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs. Improper use can lead to memory corruption or crashes.
    /// The pointer is only valid while this <see cref="ImpellerColorSource"/> instance is alive.
    /// </para>
    /// </remarks>
    internal IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Creates a linear gradient that transitions colors along a straight line.
    /// </summary>
    /// <param name="startPoint">The starting point of the gradient.</param>
    /// <param name="endPoint">The ending point of the gradient.</param>
    /// <param name="colors">The colors to use in the gradient (minimum 2 required).</param>
    /// <param name="stops">Optional color stop positions in the range [0,1]. If null, colors are evenly distributed.</param>
    /// <param name="tileMode">How the gradient repeats beyond its bounds. Defaults to <see cref="TileMode.Clamp"/>.</param>
    /// <returns>A new <see cref="ImpellerColorSource"/> representing the linear gradient.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="colors"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown if colors has fewer than 2 elements, or stops is invalid.</exception>
    /// <exception cref="InvalidOperationException">Thrown if native gradient creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Linear gradients project colors along a line from the start point to the end point.
    /// The gradient direction is implicit in the vector from start to end.
    /// </para>
    /// <para>
    /// Color stops define where each color appears along the gradient. A stop of 0.0 means the start,
    /// 1.0 means the end. Stops must be in ascending order. If stops is null, colors are evenly distributed.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Horizontal gradient from red to blue
    /// using var gradient = ImpellerColorSource.CreateLinearGradient(
    ///     startPoint: new Point(0, 50),
    ///     endPoint: new Point(200, 50),
    ///     colors: new[] { Color.Red, Color.Blue });
    ///
    /// // Vertical gradient with three colors
    /// using var gradient2 = ImpellerColorSource.CreateLinearGradient(
    ///     startPoint: new Point(100, 0),
    ///     endPoint: new Point(100, 300),
    ///     colors: new[] { Color.White, Color.Gray, Color.Black },
    ///     stops: new[] { 0.0f, 0.3f, 1.0f });
    /// </code>
    /// </example>
    public static ImpellerColorSource CreateLinearGradient(
        Point startPoint,
        Point endPoint,
        Color[] colors,
        float[]? stops = null,
        TileMode tileMode = TileMode.Clamp)
    {
        stops = ValidateGradientParameters(colors, stops, nameof(colors), nameof(stops));

        unsafe
        {
            ImpellerPoint start = new() { x = startPoint.X, y = startPoint.Y };
            ImpellerPoint end = new() { x = endPoint.X, y = endPoint.Y };

            Span<ImpellerColor> nativeColors = stackalloc ImpellerColor[colors.Length];
            for (int i = 0; i < colors.Length; i++)
            {
                nativeColors[i] = new ImpellerColor
                {
                    red = colors[i].R,
                    green = colors[i].G,
                    blue = colors[i].B,
                    alpha = colors[i].A,
                    color_space = (uint)colors[i].ColorSpace,
                };
            }

            fixed (ImpellerColor* pColors = nativeColors)
            fixed (float* pStops = stops)
            {
                ImpellerColorSource_* handle = NativeMethods.ImpellerColorSourceCreateLinearGradientNew(
                    &start,
                    &end,
                    (uint)colors.Length,
                    pColors,
                    pStops,
                    (uint)tileMode,
                    null);

                if (handle == null)
                {
                    throw new InvalidOperationException("Failed to create linear gradient");
                }

                return new ImpellerColorSource(new ImpellerColorSourceHandle((nint)handle));
            }
        }
    }

    /// <summary>
    /// Creates a radial gradient that transitions colors radiating outward from a center point.
    /// </summary>
    /// <param name="center">The center point of the gradient.</param>
    /// <param name="radius">The radius of the gradient (must be positive).</param>
    /// <param name="colors">The colors to use in the gradient (minimum 2 required).</param>
    /// <param name="stops">Optional color stop positions in the range [0,1]. If null, colors are evenly distributed.</param>
    /// <param name="tileMode">How the gradient repeats beyond its bounds. Defaults to <see cref="TileMode.Clamp"/>.</param>
    /// <returns>A new <see cref="ImpellerColorSource"/> representing the radial gradient.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="colors"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown if colors has fewer than 2 elements, stops is invalid, or radius is non-positive.</exception>
    /// <exception cref="InvalidOperationException">Thrown if native gradient creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Radial gradients project colors radiating uniformly outward from a center point to a specified radius.
    /// Colors at the center appear at stop 0.0, colors at the radius appear at stop 1.0.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // White center fading to black
    /// using var gradient = ImpellerColorSource.CreateRadialGradient(
    ///     center: new Point(100, 100),
    ///     radius: 50,
    ///     colors: new[] { Color.White, Color.Black });
    /// </code>
    /// </example>
    public static ImpellerColorSource CreateRadialGradient(
        Point center,
        float radius,
        Color[] colors,
        float[]? stops = null,
        TileMode tileMode = TileMode.Clamp)
    {
        if (radius <= 0)
        {
            throw new ArgumentException("Radius must be positive", nameof(radius));
        }

        stops = ValidateGradientParameters(colors, stops, nameof(colors), nameof(stops));

        unsafe
        {
            ImpellerPoint centerPoint = new() { x = center.X, y = center.Y };

            Span<ImpellerColor> nativeColors = stackalloc ImpellerColor[colors.Length];
            for (int i = 0; i < colors.Length; i++)
            {
                nativeColors[i] = new ImpellerColor
                {
                    red = colors[i].R,
                    green = colors[i].G,
                    blue = colors[i].B,
                    alpha = colors[i].A,
                    color_space = (uint)colors[i].ColorSpace,
                };
            }

            fixed (ImpellerColor* pColors = nativeColors)
            fixed (float* pStops = stops)
            {
                ImpellerColorSource_* handle = NativeMethods.ImpellerColorSourceCreateRadialGradientNew(
                    &centerPoint,
                    radius,
                    (uint)colors.Length,
                    pColors,
                    pStops,
                    (uint)tileMode,
                    null);

                if (handle == null)
                {
                    throw new InvalidOperationException("Failed to create radial gradient");
                }

                return new ImpellerColorSource(new ImpellerColorSourceHandle((nint)handle));
            }
        }
    }

    /// <summary>
    /// Creates a conical gradient that transitions colors between two circles.
    /// </summary>
    /// <param name="startCenter">The center point of the start circle.</param>
    /// <param name="startRadius">The radius of the start circle (must be non-negative).</param>
    /// <param name="endCenter">The center point of the end circle.</param>
    /// <param name="endRadius">The radius of the end circle (must be non-negative).</param>
    /// <param name="colors">The colors to use in the gradient (minimum 2 required).</param>
    /// <param name="stops">Optional color stop positions in the range [0,1]. If null, colors are evenly distributed.</param>
    /// <param name="tileMode">How the gradient repeats beyond its bounds. Defaults to <see cref="TileMode.Clamp"/>.</param>
    /// <returns>A new <see cref="ImpellerColorSource"/> representing the conical gradient.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="colors"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown if colors has fewer than 2 elements, stops is invalid, or radii are negative.</exception>
    /// <exception cref="InvalidOperationException">Thrown if native gradient creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Conical gradients (also called two-point gradients) interpolate colors between two circles.
    /// This creates cone-like shading effects useful for lighting and depth perception.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Cone from small yellow circle to large red circle
    /// using var gradient = ImpellerColorSource.CreateConicalGradient(
    ///     startCenter: new Point(50, 100),
    ///     startRadius: 10,
    ///     endCenter: new Point(150, 100),
    ///     endRadius: 50,
    ///     colors: new[] { Color.Yellow, Color.Red });
    /// </code>
    /// </example>
    public static ImpellerColorSource CreateConicalGradient(
        Point startCenter,
        float startRadius,
        Point endCenter,
        float endRadius,
        Color[] colors,
        float[]? stops = null,
        TileMode tileMode = TileMode.Clamp)
    {
        if (startRadius < 0)
        {
            throw new ArgumentException("Start radius must be non-negative", nameof(startRadius));
        }

        if (endRadius < 0)
        {
            throw new ArgumentException("End radius must be non-negative", nameof(endRadius));
        }

        stops = ValidateGradientParameters(colors, stops, nameof(colors), nameof(stops));

        unsafe
        {
            ImpellerPoint start = new() { x = startCenter.X, y = startCenter.Y };
            ImpellerPoint end = new() { x = endCenter.X, y = endCenter.Y };

            Span<ImpellerColor> nativeColors = stackalloc ImpellerColor[colors.Length];
            for (int i = 0; i < colors.Length; i++)
            {
                nativeColors[i] = new ImpellerColor
                {
                    red = colors[i].R,
                    green = colors[i].G,
                    blue = colors[i].B,
                    alpha = colors[i].A,
                    color_space = (uint)colors[i].ColorSpace,
                };
            }

            fixed (ImpellerColor* pColors = nativeColors)
            fixed (float* pStops = stops)
            {
                ImpellerColorSource_* handle = NativeMethods.ImpellerColorSourceCreateConicalGradientNew(
                    &start,
                    startRadius,
                    &end,
                    endRadius,
                    (uint)colors.Length,
                    pColors,
                    pStops,
                    (uint)tileMode,
                    null);

                if (handle == null)
                {
                    throw new InvalidOperationException("Failed to create conical gradient");
                }

                return new ImpellerColorSource(new ImpellerColorSourceHandle((nint)handle));
            }
        }
    }

    /// <summary>
    /// Creates a sweep gradient that transitions colors rotating around a center point.
    /// </summary>
    /// <param name="center">The center point of rotation.</param>
    /// <param name="startAngle">The starting angle in degrees (0° = right/east, clockwise rotation).</param>
    /// <param name="endAngle">The ending angle in degrees.</param>
    /// <param name="colors">The colors to use in the gradient (minimum 2 required).</param>
    /// <param name="stops">Optional color stop positions in the range [0,1]. If null, colors are evenly distributed.</param>
    /// <param name="tileMode">How the gradient repeats beyond its bounds. Defaults to <see cref="TileMode.Clamp"/>.</param>
    /// <returns>A new <see cref="ImpellerColorSource"/> representing the sweep gradient.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="colors"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown if colors has fewer than 2 elements or stops is invalid.</exception>
    /// <exception cref="InvalidOperationException">Thrown if native gradient creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Sweep gradients (also called angular or conic gradients) rotate colors around a center point
    /// within an angular range. Angles are measured in degrees clockwise from the right (3 o'clock position).
    /// </para>
    /// <para>
    /// Angle conventions:
    /// <list type="bullet">
    /// <item><description>0° = right (east)</description></item>
    /// <item><description>90° = down (south)</description></item>
    /// <item><description>180° = left (west)</description></item>
    /// <item><description>270° = up (north)</description></item>
    /// </list>
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Full rainbow wheel
    /// using var gradient = ImpellerColorSource.CreateSweepGradient(
    ///     center: new Point(100, 100),
    ///     startAngle: 0,
    ///     endAngle: 360,
    ///     colors: new[] { Color.Red, Color.Yellow, Color.Green,
    ///                     Color.Cyan, Color.Blue, Color.Magenta, Color.Red });
    /// </code>
    /// </example>
    public static ImpellerColorSource CreateSweepGradient(
        Point center,
        float startAngle,
        float endAngle,
        Color[] colors,
        float[]? stops = null,
        TileMode tileMode = TileMode.Clamp)
    {
        stops = ValidateGradientParameters(colors, stops, nameof(colors), nameof(stops));

        unsafe
        {
            ImpellerPoint centerPoint = new() { x = center.X, y = center.Y };

            Span<ImpellerColor> nativeColors = stackalloc ImpellerColor[colors.Length];
            for (int i = 0; i < colors.Length; i++)
            {
                nativeColors[i] = new ImpellerColor
                {
                    red = colors[i].R,
                    green = colors[i].G,
                    blue = colors[i].B,
                    alpha = colors[i].A,
                    color_space = (uint)colors[i].ColorSpace,
                };
            }

            fixed (ImpellerColor* pColors = nativeColors)
            fixed (float* pStops = stops)
            {
                ImpellerColorSource_* handle = NativeMethods.ImpellerColorSourceCreateSweepGradientNew(
                    &centerPoint,
                    startAngle,
                    endAngle,
                    (uint)colors.Length,
                    pColors,
                    pStops,
                    (uint)tileMode,
                    null);

                if (handle == null)
                {
                    throw new InvalidOperationException("Failed to create sweep gradient");
                }

                return new ImpellerColorSource(new ImpellerColorSourceHandle((nint)handle));
            }
        }
    }

    /// <summary>
    /// Validates gradient parameters and generates evenly distributed stops if needed.
    /// </summary>
    /// <param name="colors">The color array to validate.</param>
    /// <param name="stops">The stops array to validate (can be null).</param>
    /// <param name="paramNameColors">Parameter name for colors (for error messages).</param>
    /// <param name="paramNameStops">Parameter name for stops (for error messages).</param>
    /// <returns>The validated or auto-generated stops array.</returns>
    /// <exception cref="ArgumentNullException">Thrown if colors is null.</exception>
    /// <exception cref="ArgumentException">Thrown if validation fails.</exception>
    private static float[] ValidateGradientParameters(
        Color[] colors,
        float[]? stops,
        string paramNameColors,
        string paramNameStops)
    {
        if (colors == null)
        {
            throw new ArgumentNullException(paramNameColors);
        }

        if (colors.Length < 2)
        {
            throw new ArgumentException("At least 2 colors are required", paramNameColors);
        }

        if (stops == null)
        {
            // Auto-generate evenly distributed stops
            stops = new float[colors.Length];
            for (int i = 0; i < colors.Length; i++)
            {
                stops[i] = i / (float)(colors.Length - 1);
            }

            return stops;
        }

        if (stops.Length != colors.Length)
        {
            throw new ArgumentException(
                $"Stops array length ({stops.Length}) must match colors array length ({colors.Length})",
                paramNameStops);
        }

        for (int i = 0; i < stops.Length; i++)
        {
            if (stops[i] < 0.0f || stops[i] > 1.0f)
            {
                throw new ArgumentException(
                    $"Stop at index {i} is out of range [0,1]: {stops[i]}",
                    paramNameStops);
            }

            if (i > 0 && stops[i] < stops[i - 1])
            {
                throw new ArgumentException(
                    $"Stops must be monotonically increasing. Stop at index {i} ({stops[i]}) is less than previous stop ({stops[i - 1]})",
                    paramNameStops);
            }
        }

        return stops;
    }

    /// <summary>
    /// Creates a color source from a texture that can be tiled and transformed.
    /// </summary>
    /// <param name="texture">The texture to use as an image source. Must not be null or invalid.</param>
    /// <param name="tileModeX">The tiling mode for the horizontal direction.</param>
    /// <param name="tileModeY">The tiling mode for the vertical direction.</param>
    /// <param name="sampling">The sampling mode for texture filtering.</param>
    /// <returns>A new <see cref="ImpellerColorSource"/> that uses the texture as a fill pattern. Check <see cref="IsInvalid"/> to verify creation succeeded.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="texture"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="texture"/> is invalid.</exception>
    /// <remarks>
    /// <para>
    /// Image-based color sources allow textures to be used as fills and strokes on shapes.
    /// The texture can be tiled using different <see cref="TileMode"/> settings for horizontal
    /// and vertical directions.
    /// </para>
    /// <para>
    /// <b>Tile Modes:</b>
    /// </para>
    /// <list type="bullet">
    /// <item><see cref="TileMode.Clamp"/> - Extend edge pixels infinitely</item>
    /// <item><see cref="TileMode.Repeat"/> - Tile the texture continuously</item>
    /// <item><see cref="TileMode.Mirror"/> - Tile with alternating mirror reflections</item>
    /// <item><see cref="TileMode.Decal"/> - Transparent outside texture bounds</item>
    /// </list>
    /// <para>
    /// The texture is transformed using an identity matrix (no transformation). For advanced
    /// transformation scenarios, future versions may add matrix parameter support.
    /// </para>
    /// </remarks>
    /// <example>
    /// Use a texture as a repeated pattern fill:
    /// <code>
    /// // Create a small checkerboard texture
    /// var descriptor = new TextureDescriptor
    /// {
    ///     PixelFormat = PixelFormat.RGBA8888,
    ///     Size = new Size(32, 32),
    ///     MipCount = 1
    /// };
    /// using var texture = ImpellerTexture.CreateWithContents(
    ///     context, descriptor, pixels);
    ///
    /// // Create a repeating pattern color source
    /// using var colorSource = ImpellerColorSource.CreateImage(
    ///     texture,
    ///     TileMode.Repeat,
    ///     TileMode.Repeat,
    ///     TextureSampling.NearestNeighbor);
    ///
    /// // Fill a large rectangle with the tiled pattern
    /// using var paint = new ImpellerPaint();
    /// paint.SetColorSource(colorSource);
    /// builder.DrawRect(new Rect(0, 0, 800, 600), paint);
    /// </code>
    /// </example>
    public static ImpellerColorSource CreateImage(
        ImpellerTexture texture,
        TileMode tileModeX,
        TileMode tileModeY,
        TextureSampling sampling)
    {
        ArgumentNullException.ThrowIfNull(texture);

        if (texture.IsInvalid)
            throw new ArgumentException("Texture is invalid", nameof(texture));

        unsafe
        {
            // Create identity matrix (4x4 with 1s on diagonal)
            var identityMatrix = new ImpellerMatrix();
            identityMatrix.m[0] = 1.0f;  // [0,0]
            identityMatrix.m[5] = 1.0f;  // [1,1]
            identityMatrix.m[10] = 1.0f; // [2,2]
            identityMatrix.m[15] = 1.0f; // [3,3]

            var colorSourcePtr = NativeMethods.ImpellerColorSourceCreateImageNew(
                (ImpellerTexture_*)texture.DangerousGetHandle(),
                (uint)tileModeX,
                (uint)tileModeY,
                (uint)sampling,
                &identityMatrix);

            var handle = new ImpellerColorSourceHandle((nint)colorSourcePtr);
            return new ImpellerColorSource(handle);
        }
    }

    /// <summary>
    /// Creates a color source whose pixels are shaded by a custom fragment program.
    /// </summary>
    /// <param name="context">The rendering context.</param>
    /// <param name="fragmentProgram">The compiled fragment shader program.</param>
    /// <param name="samplers">Optional array of texture samplers for the shader. Can be null.</param>
    /// <param name="uniformData">Optional uniform data buffer for shader parameters. Can be null.</param>
    /// <returns>A new color source using the fragment program, or an invalid instance if creation fails.</returns>
    /// <remarks>
    /// <para>
    /// Fragment programs enable custom GLSL shader effects for color generation.
    /// The shader must be pre-compiled using the `impellerc` shader compiler.
    /// </para>
    /// <para>
    /// Texture samplers are made available to the shader in order (sampler 0, 1, 2, etc.).
    /// Uniform data is passed to the shader as a packed byte array and must match the shader's
    /// uniform layout.
    /// </para>
    /// <para>
    /// The uniform data buffer is copied by Impeller, so the caller can dispose it after this call.
    /// Texture samplers must remain valid for the lifetime of the returned color source.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// byte[] shaderData = File.ReadAllBytes("my_shader.frag.iplr");
    /// using var program = ImpellerFragmentProgram.CreateFromCompiledShader(shaderData);
    ///
    /// // Optional: create texture samplers
    /// using var texture = ImpellerTexture.CreateWithContents(context, descriptor, pixels);
    /// var samplers = new[] { texture };
    ///
    /// // Optional: pack uniform data
    /// byte[] uniforms = new byte[16];
    /// BitConverter.GetBytes(1.0f).CopyTo(uniforms, 0);
    ///
    /// using var colorSource = ImpellerColorSource.CreateFragmentProgram(
    ///     context, program, samplers, uniforms);
    ///
    /// paint.SetColorSource(colorSource);
    /// </code>
    /// </example>
    public static ImpellerColorSource CreateFragmentProgram(
        ImpellerContext context,
        ImpellerFragmentProgram fragmentProgram,
        ImpellerTexture[]? samplers = null,
        byte[]? uniformData = null)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(fragmentProgram);

        if (context.IsInvalid)
            throw new ArgumentException("Context is invalid", nameof(context));

        if (fragmentProgram.IsInvalid)
            throw new ArgumentException("Fragment program is invalid", nameof(fragmentProgram));

        unsafe
        {
            ImpellerTexture_** samplersPtr = null;
            nuint samplersCount = 0;

            // Pin sampler array if provided
            GCHandle samplersHandle = default;
            if (samplers != null && samplers.Length > 0)
            {
                IntPtr[] samplerPtrs = new IntPtr[samplers.Length];
                for (int i = 0; i < samplers.Length; i++)
                {
                    if (samplers[i] == null || samplers[i].IsInvalid)
                        throw new ArgumentException($"Sampler at index {i} is null or invalid", nameof(samplers));

                    samplerPtrs[i] = samplers[i].DangerousGetHandle();
                }

                samplersHandle = GCHandle.Alloc(samplerPtrs, GCHandleType.Pinned);
                samplersPtr = (ImpellerTexture_**)samplersHandle.AddrOfPinnedObject();
                samplersCount = (nuint)samplers.Length;
            }

            try
            {
                byte* uniformDataPtr = null;
                nuint uniformDataLength = 0;

                // Pin uniform data if provided
                GCHandle uniformDataHandle = default;
                if (uniformData != null && uniformData.Length > 0)
                {
                    uniformDataHandle = GCHandle.Alloc(uniformData, GCHandleType.Pinned);
                    uniformDataPtr = (byte*)uniformDataHandle.AddrOfPinnedObject();
                    uniformDataLength = (nuint)uniformData.Length;
                }

                try
                {
                    var colorSourcePtr = NativeMethods.ImpellerColorSourceCreateFragmentProgramNew(
                        (ImpellerContext_*)context.DangerousGetHandle(),
                        (ImpellerFragmentProgram_*)fragmentProgram.DangerousGetHandle(),
                        samplersPtr,
                        samplersCount,
                        uniformDataPtr,
                        uniformDataLength);

                    var handle = new ImpellerColorSourceHandle((nint)colorSourcePtr);
                    return new ImpellerColorSource(handle);
                }
                finally
                {
                    if (uniformDataHandle.IsAllocated)
                        uniformDataHandle.Free();
                }
            }
            finally
            {
                if (samplersHandle.IsAllocated)
                    samplersHandle.Free();
            }
        }
    }

    /// <summary>
    /// Releases all resources used by the <see cref="ImpellerColorSource"/>.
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
