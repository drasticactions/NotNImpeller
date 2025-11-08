// <copyright file="ImpellerImageFilter.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents an immutable image filter that applies post-processing effects to rasterized content.
/// </summary>
/// <remarks>
/// <para>
/// An <see cref="ImpellerImageFilter"/> applies visual effects to rendered content after rasterization.
/// Unlike color filters that transform individual pixels, image filters can sample neighboring pixels
/// to create effects like blur, dilation, and erosion.
/// </para>
/// <para>
/// Five types of image filters are supported:
/// <list type="bullet">
/// <item><description><strong>Blur:</strong> Gaussian blur with separate X and Y sigma values.</description></item>
/// <item><description><strong>Dilate:</strong> Morphological dilation to expand bright regions.</description></item>
/// <item><description><strong>Erode:</strong> Morphological erosion to shrink bright regions.</description></item>
/// <item><description><strong>Matrix:</strong> Geometric transformation using a 4×4 matrix with configurable sampling.</description></item>
/// <item><description><strong>Compose:</strong> Chain multiple filters where one filter's output feeds into another.</description></item>
/// </list>
/// </para>
/// <para>
/// Image filters are immutable once created and can be safely cached and reused across multiple
/// drawing operations. They implement <see cref="IDisposable"/> and should be disposed when no longer needed.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// // Create a blur filter
/// using var blur = ImpellerImageFilter.CreateBlur(5.0f);
///
/// // Create a dilate filter
/// using var dilate = ImpellerImageFilter.CreateDilate(3.0f);
///
/// // Compose filters (blur then dilate)
/// using var composed = ImpellerImageFilter.CreateCompose(dilate, blur);
///
/// // Apply to paint
/// using var paint = new ImpellerPaint();
/// paint.SetImageFilter(composed);
/// builder.DrawRect(new Rect(0, 0, 200, 100), paint);
/// </code>
/// </example>
public sealed class ImpellerImageFilter : IDisposable
{
    private readonly ImpellerImageFilterHandle _handle;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerImageFilter"/> class.
    /// </summary>
    /// <param name="handle">The native image filter handle.</param>
    internal ImpellerImageFilter(ImpellerImageFilterHandle handle)
    {
        _handle = handle;
    }

    /// <summary>
    /// Gets a value indicating whether the image filter handle is invalid.
    /// </summary>
    /// <remarks>
    /// An image filter is invalid if creation failed, typically due to insufficient memory
    /// or invalid parameters. Invalid image filters should not be used for rendering.
    /// </remarks>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native image filter pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs. Improper use can lead to memory corruption or crashes.
    /// </para>
    /// <para>
    /// The returned pointer is only valid while this <see cref="ImpellerImageFilter"/> instance is alive.
    /// Do not cache the pointer beyond the lifetime of the object.
    /// </para>
    /// </remarks>
    public IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Gets the internal handle for use by other Impeller components.
    /// </summary>
    internal ImpellerImageFilterHandle Handle => _handle;

    /// <summary>
    /// Creates an image filter that applies Gaussian blur uniformly in all directions.
    /// </summary>
    /// <param name="sigma">The blur radius (standard deviation). Must be non-negative.</param>
    /// <returns>A new <see cref="ImpellerImageFilter"/> instance.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="sigma"/> is negative.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the native filter creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Blur radius is approximately 3× the sigma value. For example, sigma=5.0 creates
    /// a blur radius of about 15 pixels.
    /// </para>
    /// <para>
    /// A sigma of 0.0 creates an identity filter (no blur).
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Soft blur
    /// var blur = ImpellerImageFilter.CreateBlur(3.0f);
    ///
    /// // Strong blur
    /// var strongBlur = ImpellerImageFilter.CreateBlur(10.0f);
    /// </code>
    /// </example>
    public static ImpellerImageFilter CreateBlur(float sigma)
    {
        return CreateBlur(sigma, sigma);
    }

    /// <summary>
    /// Creates an image filter that applies Gaussian blur with separate X and Y sigma values.
    /// </summary>
    /// <param name="xSigma">The blur radius along the X axis. Must be non-negative.</param>
    /// <param name="ySigma">The blur radius along the Y axis. Must be non-negative.</param>
    /// <returns>A new <see cref="ImpellerImageFilter"/> instance.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="xSigma"/> or <paramref name="ySigma"/> is negative.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the native filter creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Directional blur is useful for creating motion blur effects.
    /// For example, high xSigma with low ySigma creates horizontal motion blur.
    /// </para>
    /// <para>
    /// Setting one sigma to 0.0 creates blur in only one direction.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Horizontal motion blur
    /// var horizontalBlur = ImpellerImageFilter.CreateBlur(xSigma: 10.0f, ySigma: 0.0f);
    ///
    /// // Vertical blur
    /// var verticalBlur = ImpellerImageFilter.CreateBlur(xSigma: 0.0f, ySigma: 8.0f);
    /// </code>
    /// </example>
    public static ImpellerImageFilter CreateBlur(float xSigma, float ySigma)
    {
        if (xSigma < 0)
        {
            throw new ArgumentException($"X sigma must be non-negative. Provided: {xSigma}", nameof(xSigma));
        }

        if (ySigma < 0)
        {
            throw new ArgumentException($"Y sigma must be non-negative. Provided: {ySigma}", nameof(ySigma));
        }

        unsafe
        {
            var handle = NativeMethods.ImpellerImageFilterCreateBlurNew(xSigma, ySigma, (uint)TileMode.Clamp);

            if (handle == null)
            {
                throw new InvalidOperationException("Failed to create blur image filter. The native API returned null.");
            }

            return new ImpellerImageFilter(new ImpellerImageFilterHandle((nint)handle));
        }
    }

    /// <summary>
    /// Creates an image filter that dilates (expands) bright regions uniformly in all directions.
    /// </summary>
    /// <param name="radius">The dilation radius in pixels. Must be non-negative.</param>
    /// <returns>A new <see cref="ImpellerImageFilter"/> instance.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="radius"/> is negative.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the native filter creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Morphological dilation expands bright areas by the specified radius.
    /// This is useful for thickening lines, filling gaps, or creating outlines.
    /// </para>
    /// <para>
    /// A radius of 0.0 creates an identity filter (no dilation).
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Expand bright areas by 3 pixels
    /// var dilate = ImpellerImageFilter.CreateDilate(3.0f);
    /// </code>
    /// </example>
    public static ImpellerImageFilter CreateDilate(float radius)
    {
        return CreateDilate(radius, radius);
    }

    /// <summary>
    /// Creates an image filter that dilates bright regions with separate X and Y radii.
    /// </summary>
    /// <param name="xRadius">The dilation radius along the X axis. Must be non-negative.</param>
    /// <param name="yRadius">The dilation radius along the Y axis. Must be non-negative.</param>
    /// <returns>A new <see cref="ImpellerImageFilter"/> instance.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="xRadius"/> or <paramref name="yRadius"/> is negative.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the native filter creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Directional dilation allows expanding bright regions more in one direction than another.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Expand horizontally only
    /// var horizontalDilate = ImpellerImageFilter.CreateDilate(xRadius: 5.0f, yRadius: 0.0f);
    /// </code>
    /// </example>
    public static ImpellerImageFilter CreateDilate(float xRadius, float yRadius)
    {
        if (xRadius < 0)
        {
            throw new ArgumentException($"X radius must be non-negative. Provided: {xRadius}", nameof(xRadius));
        }

        if (yRadius < 0)
        {
            throw new ArgumentException($"Y radius must be non-negative. Provided: {yRadius}", nameof(yRadius));
        }

        unsafe
        {
            var handle = NativeMethods.ImpellerImageFilterCreateDilateNew(xRadius, yRadius);

            if (handle == null)
            {
                throw new InvalidOperationException("Failed to create dilate image filter. The native API returned null.");
            }

            return new ImpellerImageFilter(new ImpellerImageFilterHandle((nint)handle));
        }
    }

    /// <summary>
    /// Creates an image filter that erodes (shrinks) bright regions uniformly in all directions.
    /// </summary>
    /// <param name="radius">The erosion radius in pixels. Must be non-negative.</param>
    /// <returns>A new <see cref="ImpellerImageFilter"/> instance.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="radius"/> is negative.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the native filter creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Morphological erosion shrinks bright areas by the specified radius.
    /// This is useful for removing noise, thinning lines, or separating connected objects.
    /// </para>
    /// <para>
    /// A radius of 0.0 creates an identity filter (no erosion).
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Shrink bright areas by 3 pixels
    /// var erode = ImpellerImageFilter.CreateErode(3.0f);
    /// </code>
    /// </example>
    public static ImpellerImageFilter CreateErode(float radius)
    {
        return CreateErode(radius, radius);
    }

    /// <summary>
    /// Creates an image filter that erodes bright regions with separate X and Y radii.
    /// </summary>
    /// <param name="xRadius">The erosion radius along the X axis. Must be non-negative.</param>
    /// <param name="yRadius">The erosion radius along the Y axis. Must be non-negative.</param>
    /// <returns>A new <see cref="ImpellerImageFilter"/> instance.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="xRadius"/> or <paramref name="yRadius"/> is negative.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the native filter creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Directional erosion allows shrinking bright regions more in one direction than another.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Shrink vertically only
    /// var verticalErode = ImpellerImageFilter.CreateErode(xRadius: 0.0f, yRadius: 5.0f);
    /// </code>
    /// </example>
    public static ImpellerImageFilter CreateErode(float xRadius, float yRadius)
    {
        if (xRadius < 0)
        {
            throw new ArgumentException($"X radius must be non-negative. Provided: {xRadius}", nameof(xRadius));
        }

        if (yRadius < 0)
        {
            throw new ArgumentException($"Y radius must be non-negative. Provided: {yRadius}", nameof(yRadius));
        }

        unsafe
        {
            var handle = NativeMethods.ImpellerImageFilterCreateErodeNew(xRadius, yRadius);

            if (handle == null)
            {
                throw new InvalidOperationException("Failed to create erode image filter. The native API returned null.");
            }

            return new ImpellerImageFilter(new ImpellerImageFilterHandle((nint)handle));
        }
    }

    /// <summary>
    /// Creates an image filter that applies a matrix transformation with the specified sampling mode.
    /// </summary>
    /// <param name="matrix">The 4×4 transformation matrix.</param>
    /// <param name="sampling">The texture sampling mode (NearestNeighbor or Linear).</param>
    /// <returns>A new <see cref="ImpellerImageFilter"/> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="matrix"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the native filter creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Matrix filters apply geometric transformations such as scale, rotation, translation, and skew.
    /// The sampling mode controls how pixels are interpolated when the transformation is applied.
    /// </para>
    /// <para>
    /// Use <see cref="TextureSampling.NearestNeighbor"/> for sharp pixel-perfect transforms (pixel art).
    /// Use <see cref="TextureSampling.Linear"/> for smooth transforms (photographs).
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Scale 2× with smooth filtering
    /// var scaleMatrix = Matrix.CreateScale(2.0f, 2.0f);
    /// var scaleFilter = ImpellerImageFilter.CreateMatrix(scaleMatrix, TextureSampling.Linear);
    ///
    /// // Rotate 45 degrees
    /// var rotateMatrix = Matrix.CreateRotation(MathF.PI / 4);
    /// var rotateFilter = ImpellerImageFilter.CreateMatrix(rotateMatrix, TextureSampling.Linear);
    /// </code>
    /// </example>
    public static ImpellerImageFilter CreateMatrix(Matrix matrix, TextureSampling sampling)
    {
        ArgumentNullException.ThrowIfNull(matrix.M);

        unsafe
        {
            var impellerMatrix = new ImpellerMatrix();
            for (int i = 0; i < 16; i++)
            {
                impellerMatrix.m[i] = matrix.M[i];
            }

            var handle = NativeMethods.ImpellerImageFilterCreateMatrixNew(&impellerMatrix, (uint)sampling);

            if (handle == null)
            {
                throw new InvalidOperationException("Failed to create matrix image filter. The native API returned null.");
            }

            return new ImpellerImageFilter(new ImpellerImageFilterHandle((nint)handle));
        }
    }

    /// <summary>
    /// Creates an image filter that composes two filters where the output of the inner filter
    /// feeds into the input of the outer filter.
    /// </summary>
    /// <param name="outer">The filter to apply second (receives the inner filter's output).</param>
    /// <param name="inner">The filter to apply first (processes the original content).</param>
    /// <returns>A new <see cref="ImpellerImageFilter"/> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="outer"/> or <paramref name="inner"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the native filter creation fails.</exception>
    /// <remarks>
    /// <para>
    /// Filter composition allows creating complex effects by chaining multiple filters.
    /// The order matters: inner → outer. For example, blur then dilate is different from dilate then blur.
    /// </para>
    /// <para>
    /// Composed filters can be further composed to create multi-stage effects.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Blur then dilate
    /// using var blur = ImpellerImageFilter.CreateBlur(5.0f);
    /// using var dilate = ImpellerImageFilter.CreateDilate(3.0f);
    /// using var blurThenDilate = ImpellerImageFilter.CreateCompose(dilate, blur);
    ///
    /// // Multi-stage: blur → erode → dilate
    /// using var erode = ImpellerImageFilter.CreateErode(2.0f);
    /// using var stage1 = ImpellerImageFilter.CreateCompose(erode, blur);
    /// using var stage2 = ImpellerImageFilter.CreateCompose(dilate, stage1);
    /// </code>
    /// </example>
    public static ImpellerImageFilter CreateCompose(ImpellerImageFilter outer, ImpellerImageFilter inner)
    {
        ArgumentNullException.ThrowIfNull(outer);
        ArgumentNullException.ThrowIfNull(inner);

        unsafe
        {
            var handle = NativeMethods.ImpellerImageFilterCreateComposeNew(
                (ImpellerImageFilter_*)outer.DangerousGetHandle(),
                (ImpellerImageFilter_*)inner.DangerousGetHandle());

            if (handle == null)
            {
                throw new InvalidOperationException("Failed to create compose image filter. The native API returned null.");
            }

            return new ImpellerImageFilter(new ImpellerImageFilterHandle((nint)handle));
        }
    }

    /// <summary>
    /// Creates an image filter where each pixel is shaded by a custom fragment program.
    /// </summary>
    /// <param name="context">The rendering context.</param>
    /// <param name="fragmentProgram">The compiled fragment shader program.</param>
    /// <param name="samplers">Optional array of texture samplers for the shader. Can be null.</param>
    /// <param name="uniformData">Optional uniform data buffer for shader parameters. Can be null.</param>
    /// <returns>A new image filter using the fragment program, or an invalid instance if creation fails.</returns>
    /// <remarks>
    /// <para>
    /// Fragment programs enable custom GLSL shader effects for image filtering.
    /// The shader must be pre-compiled using the `impellerc` shader compiler.
    /// </para>
    /// <para>
    /// Texture samplers are made available to the shader in order (sampler 0, 1, 2, etc.).
    /// Uniform data is passed to the shader as a packed byte array and must match the shader's
    /// uniform layout.
    /// </para>
    /// <para>
    /// The uniform data buffer is copied by Impeller, so the caller can dispose it after this call.
    /// Texture samplers must remain valid for the lifetime of the returned image filter.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// byte[] shaderData = File.ReadAllBytes("filter.frag.iplr");
    /// using var program = ImpellerFragmentProgram.CreateFromCompiledShader(shaderData);
    ///
    /// // Optional: create texture samplers
    /// using var texture = ImpellerTexture.CreateWithContents(context, descriptor, pixels);
    /// var samplers = new[] { texture };
    ///
    /// // Optional: pack uniform data
    /// byte[] uniforms = new byte[16];
    /// BitConverter.GetBytes(2.0f).CopyTo(uniforms, 0);
    ///
    /// using var imageFilter = ImpellerImageFilter.CreateFragmentProgram(
    ///     context, program, samplers, uniforms);
    ///
    /// paint.SetImageFilter(imageFilter);
    /// </code>
    /// </example>
    public static ImpellerImageFilter CreateFragmentProgram(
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
                    var imageFilterPtr = NativeMethods.ImpellerImageFilterCreateFragmentProgramNew(
                        (ImpellerContext_*)context.DangerousGetHandle(),
                        (ImpellerFragmentProgram_*)fragmentProgram.DangerousGetHandle(),
                        samplersPtr,
                        samplersCount,
                        uniformDataPtr,
                        uniformDataLength);

                    var handle = new ImpellerImageFilterHandle((nint)imageFilterPtr);
                    return new ImpellerImageFilter(handle);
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
    /// Releases the native resources associated with this image filter.
    /// </summary>
    public void Dispose()
    {
        _handle.Dispose();
        GC.SuppressFinalize(this);
    }
}
