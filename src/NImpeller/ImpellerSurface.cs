// <copyright file="ImpellerSurface.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents an Impeller rendering surface that can be used to display rendered content.
/// </summary>
/// <remarks>
/// <para>
/// An <see cref="ImpellerSurface"/> provides a managed wrapper around Impeller's native surface.
/// It supports multiple surface types depending on the rendering backend:
/// <list type="bullet">
/// <item><see cref="WrapFramebuffer"/> - for OpenGL ES framebuffer objects</item>
/// <item><see cref="WrapMetalDrawable"/> - for Metal drawables on Apple platforms</item>
/// </list>
/// </para>
/// <para>
/// The surface implements <see cref="IDisposable"/> and should be disposed when no longer needed,
/// typically using a <c>using</c> statement.
/// </para>
/// <para>
/// The surface maintains a reference to its <see cref="ImpellerContext"/> to prevent
/// premature disposal of the context while the surface is still in use.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// using var context = ImpellerContext.CreateOpenGLES(resolver);
/// using var surface = ImpellerSurface.WrapFramebuffer(
///     context, 0, PixelFormat.RGBA8888, new Size(800, 600));
/// if (!surface.IsInvalid)
/// {
///     // Use the surface for rendering
///     surface.Draw(displayList);
///     surface.Present();
/// }
/// </code>
/// </example>
public sealed class ImpellerSurface : IDisposable
{
    private readonly ImpellerSurfaceHandle _handle;
    private readonly ImpellerContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerSurface"/> class with the specified handle and context.
    /// </summary>
    /// <param name="handle">The native surface handle.</param>
    /// <param name="context">The rendering context that created this surface.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="handle"/> or <paramref name="context"/> is null.</exception>
    private ImpellerSurface(ImpellerSurfaceHandle handle, ImpellerContext context)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Gets a value indicating whether the surface handle is invalid.
    /// </summary>
    /// <value>
    /// <c>true</c> if the surface is invalid (e.g., creation failed or backend not available); otherwise, <c>false</c>.
    /// </value>
    /// <remarks>
    /// An invalid surface can occur when:
    /// <list type="bullet">
    /// <item>The rendering backend does not support the surface type</item>
    /// <item>Surface creation failed due to invalid parameters</item>
    /// <item>The framebuffer or drawable is invalid</item>
    /// </list>
    /// Always check this property after creating a surface before attempting to use it.
    /// </remarks>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native surface pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs. Improper use can lead to memory corruption or crashes.
    /// </para>
    /// <para>
    /// The returned pointer is only valid while this <see cref="ImpellerSurface"/> is alive and not disposed.
    /// Do not cache this pointer beyond the lifetime of the surface.
    /// </para>
    /// </remarks>
    public IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Creates a surface that wraps an OpenGL ES framebuffer object.
    /// </summary>
    /// <param name="context">The OpenGL ES rendering context.</param>
    /// <param name="fbo">The framebuffer object ID. Use 0 for the default framebuffer.</param>
    /// <param name="format">The pixel format of the framebuffer.</param>
    /// <param name="size">The size of the framebuffer in pixels.</param>
    /// <returns>
    /// A new <see cref="ImpellerSurface"/> instance. Check <see cref="IsInvalid"/> to determine
    /// if the surface was created successfully.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="context"/> is <c>null</c>.
    /// </exception>
    /// <remarks>
    /// <para>
    /// This method creates a surface that wraps an existing OpenGL ES framebuffer object.
    /// The framebuffer must be valid and properly configured before wrapping it.
    /// </para>
    /// <para>
    /// The default framebuffer (FBO 0) is commonly used when rendering directly to a window.
    /// Custom framebuffers can be used for off-screen rendering.
    /// </para>
    /// <para>
    /// The context must have been created with <see cref="ImpellerContext.CreateOpenGLES"/>.
    /// Using a different backend context will result in an invalid surface.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// using var context = ImpellerContext.CreateOpenGLES(resolver);
    /// using var surface = ImpellerSurface.WrapFramebuffer(
    ///     context,
    ///     fbo: 0,  // Default framebuffer
    ///     format: PixelFormat.RGBA8888,
    ///     size: new Size(1920, 1080));
    ///
    /// if (surface.IsInvalid)
    /// {
    ///     Console.WriteLine("Failed to create surface");
    ///     return;
    /// }
    /// </code>
    /// </example>
    public static ImpellerSurface WrapFramebuffer(
        ImpellerContext context,
        ulong fbo,
        PixelFormat format,
        Size size)
    {
        ArgumentNullException.ThrowIfNull(context);

        unsafe
        {
            ImpellerISize nativeSize = new() { width = size.Width, height = size.Height };
            ImpellerSurface_* nativeHandle = NativeMethods.ImpellerSurfaceCreateWrappedFBONew(
                (ImpellerContext_*)context.DangerousGetHandle(),
                fbo,
                (uint)format,
                &nativeSize);

            var handle = new ImpellerSurfaceHandle((nint)nativeHandle);
            return new ImpellerSurface(handle, context);
        }
    }

    /// <summary>
    /// Creates a surface that wraps a Metal drawable.
    /// </summary>
    /// <param name="context">The Metal rendering context.</param>
    /// <param name="drawable">The native Metal drawable pointer (CAMetalDrawable).</param>
    /// <returns>
    /// A new <see cref="ImpellerSurface"/> instance. Check <see cref="IsInvalid"/> to determine
    /// if the surface was created successfully.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="context"/> is <c>null</c>.
    /// </exception>
    /// <remarks>
    /// <para>
    /// This method creates a surface that wraps a Metal drawable, typically obtained from a CAMetalLayer.
    /// Metal surfaces are only available on Apple platforms (macOS, iOS, tvOS, Mac Catalyst).
    /// </para>
    /// <para>
    /// On non-Metal platforms, this method will return a surface with <see cref="IsInvalid"/> set to <c>true</c>.
    /// </para>
    /// <para>
    /// The context must have been created with <see cref="ImpellerContext.CreateMetal"/>.
    /// Using a different backend context will result in an invalid surface.
    /// </para>
    /// <para>
    /// The drawable pointer must remain valid for the lifetime of the surface.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// using var context = ImpellerContext.CreateMetal();
    /// IntPtr drawablePtr = GetMetalDrawable(); // Platform-specific
    ///
    /// using var surface = ImpellerSurface.WrapMetalDrawable(context, drawablePtr);
    /// if (surface.IsInvalid)
    /// {
    ///     Console.WriteLine("Metal is not available or drawable is invalid");
    ///     return;
    /// }
    /// </code>
    /// </example>
    public static ImpellerSurface WrapMetalDrawable(
        ImpellerContext context,
        IntPtr drawable)
    {
        ArgumentNullException.ThrowIfNull(context);

        unsafe
        {
            ImpellerSurface_* nativeHandle = NativeMethods.ImpellerSurfaceCreateWrappedMetalDrawableNew(
                (ImpellerContext_*)context.DangerousGetHandle(),
                (void*)drawable);

            var handle = new ImpellerSurfaceHandle((nint)nativeHandle);
            return new ImpellerSurface(handle, context);
        }
    }

    /// <summary>
    /// Creates a surface from a native handle and context.
    /// </summary>
    /// <param name="handle">The native surface handle.</param>
    /// <param name="context">The rendering context.</param>
    /// <returns>A new surface instance.</returns>
    /// <remarks>
    /// This is an internal factory method for use by swapchain implementations.
    /// </remarks>
    internal static ImpellerSurface FromHandleAndContext(ImpellerSurfaceHandle handle, ImpellerContext context)
    {
        return new ImpellerSurface(handle, context);
    }

    /// <summary>
    /// Draws a display list to this surface.
    /// </summary>
    /// <param name="displayList">The display list to draw.</param>
    /// <returns>
    /// <c>true</c> if the draw operation succeeded; otherwise, <c>false</c>.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="displayList"/> is null.</exception>
    /// <remarks>
    /// <para>
    /// This method renders the contents of a display list to the surface.
    /// The display list contains recorded drawing commands that will be executed.
    /// </para>
    /// <para>
    /// This method can fail if:
    /// <list type="bullet">
    /// <item>The surface is invalid</item>
    /// <item>The display list is invalid</item>
    /// <item>The rendering backend encounters an error</item>
    /// </list>
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// using var builder = ImpellerDisplayListBuilder.Create();
    /// using var paint = new ImpellerPaint();
    /// paint.SetColor(Color.Red);
    /// builder.DrawRect(new Rect(0, 0, 100, 100), paint);
    ///
    /// using var displayList = builder.CreateDisplayList();
    /// surface.Draw(displayList);
    /// surface.Present();
    /// </code>
    /// </example>
    public bool Draw(ImpellerDisplayList displayList)
    {
        ArgumentNullException.ThrowIfNull(displayList);

        unsafe
        {
            return NativeMethods.ImpellerSurfaceDrawDisplayList(
                (ImpellerSurface_*)_handle.DangerousGetHandle(),
                (ImpellerDisplayList_*)displayList.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Presents the rendered content to the screen.
    /// </summary>
    /// <returns>
    /// <c>true</c> if the present operation succeeded; otherwise, <c>false</c>.
    /// </returns>
    /// <remarks>
    /// <para>
    /// This method presents the rendered content from the surface to the display.
    /// It should be called after drawing operations are complete.
    /// </para>
    /// <para>
    /// For some windowing systems (e.g., SDL with OpenGL ES), you may need to use
    /// the window system's swap buffer function instead of or in addition to this method.
    /// </para>
    /// <para>
    /// This method can fail if:
    /// <list type="bullet">
    /// <item>The surface is invalid</item>
    /// <item>The rendering backend encounters an error</item>
    /// <item>The display connection is lost</item>
    /// </list>
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Render loop
    /// while (!quit)
    /// {
    ///     // Handle events
    ///     surface.Draw(displayList);
    ///     if (!surface.Present())
    ///     {
    ///         Console.WriteLine("Present failed");
    ///         break;
    ///     }
    /// }
    /// </code>
    /// </example>
    public bool Present()
    {
        unsafe
        {
            return NativeMethods.ImpellerSurfacePresent(
                (ImpellerSurface_*)_handle.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Releases all resources used by the <see cref="ImpellerSurface"/>.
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
