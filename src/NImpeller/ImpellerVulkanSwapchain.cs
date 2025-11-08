using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents a Vulkan swapchain for managing presentation surfaces.
/// </summary>
/// <remarks>
/// <para>
/// A Vulkan swapchain manages a collection of presentable surfaces for rendering.
/// It is created from a Vulkan context and a platform-specific VkSurfaceKHR handle.
/// </para>
/// <para>
/// The swapchain acquires the next available surface for rendering via
/// <see cref="AcquireNextSurface"/>. After drawing to the surface, call
/// <see cref="ImpellerSurface.Present"/> to display the rendered content.
/// </para>
/// <para>
/// The swapchain implements <see cref="IDisposable"/> and should be disposed when no longer needed.
/// </para>
/// <para>
/// <strong>Platform Availability:</strong> Vulkan swapchains are only available on platforms
/// with Vulkan driver support (Linux, Windows, macOS via MoltenVK).
/// </para>
/// </remarks>
/// <example>
/// <code>
/// // Create Vulkan context
/// var settings = new ImpellerContextVulkanSettings { /* ... */ };
/// using var context = ImpellerContext.CreateVulkan(settings);
///
/// // Platform-specific: create VkSurfaceKHR (e.g., via SDL, GLFW, or native APIs)
/// IntPtr vulkanSurface = CreateVulkanSurface(); // Platform-specific implementation
///
/// // Create swapchain
/// using var swapchain = ImpellerVulkanSwapchain.Create(context, vulkanSurface);
/// if (swapchain.IsInvalid)
/// {
///     Console.WriteLine("Failed to create Vulkan swapchain");
///     return;
/// }
///
/// // Rendering loop
/// while (running)
/// {
///     using var surface = swapchain.AcquireNextSurface();
///     if (!surface.IsInvalid)
///     {
///         surface.Draw(displayList);
///         surface.Present();
///     }
/// }
/// </code>
/// </example>
public sealed class ImpellerVulkanSwapchain : IDisposable
{
    private readonly ImpellerVulkanSwapchainHandle _handle;
    private readonly ImpellerContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerVulkanSwapchain"/> class.
    /// </summary>
    /// <param name="handle">The native swapchain handle.</param>
    /// <param name="context">The Vulkan context that created this swapchain.</param>
    private ImpellerVulkanSwapchain(ImpellerVulkanSwapchainHandle handle, ImpellerContext context)
    {
        _handle = handle;
        _context = context;
    }

    /// <summary>
    /// Gets a value indicating whether the swapchain handle is invalid.
    /// </summary>
    /// <value>
    /// <c>true</c> if the handle is invalid (null or creation failed); otherwise, <c>false</c>.
    /// </value>
    /// <remarks>
    /// Always check this property after creating a swapchain. An invalid handle indicates
    /// that Vulkan is not available on the platform or the surface is incompatible.
    /// </remarks>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native Vulkan swapchain pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs. Improper use can lead to memory corruption or crashes.
    /// </para>
    /// </remarks>
    internal IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Creates a Vulkan swapchain from a rendering context and Vulkan surface.
    /// </summary>
    /// <param name="context">The Vulkan rendering context.</param>
    /// <param name="vulkanSurfaceKHR">The platform-specific VkSurfaceKHR handle.</param>
    /// <returns>A new <see cref="ImpellerVulkanSwapchain"/> instance.</returns>
    /// <remarks>
    /// <para>
    /// The <paramref name="context"/> must be a Vulkan context created via
    /// <see cref="ImpellerContext.CreateVulkan"/>.
    /// </para>
    /// <para>
    /// The <paramref name="vulkanSurfaceKHR"/> is a platform-specific Vulkan surface handle
    /// obtained through windowing system integration (e.g., SDL_Vulkan_CreateSurface,
    /// glfwCreateWindowSurface, or native Vulkan surface creation APIs).
    /// </para>
    /// <para>
    /// If the swapchain cannot be created (e.g., incompatible surface or no Vulkan support),
    /// the returned instance will have <see cref="IsInvalid"/> set to <c>true</c>.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Example with SDL
    /// var sdl = Sdl.GetApi();
    /// var window = sdl.CreateWindow("Vulkan Window", ...);
    ///
    /// IntPtr vulkanSurface;
    /// sdl.VulkanCreateSurface(window, vkInstance, &vulkanSurface);
    ///
    /// using var swapchain = ImpellerVulkanSwapchain.Create(context, vulkanSurface);
    /// </code>
    /// </example>
    public static ImpellerVulkanSwapchain Create(ImpellerContext context, IntPtr vulkanSurfaceKHR)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.IsInvalid)
            throw new ArgumentException("Context is invalid", nameof(context));

        if (vulkanSurfaceKHR == IntPtr.Zero)
            throw new ArgumentException("Vulkan surface handle is null", nameof(vulkanSurfaceKHR));

        unsafe
        {
            ImpellerVulkanSwapchain_* swapchainPtr = NativeMethods.ImpellerVulkanSwapchainCreateNew(
                (ImpellerContext_*)context.DangerousGetHandle(),
                (void*)vulkanSurfaceKHR);

            return new ImpellerVulkanSwapchain(new ImpellerVulkanSwapchainHandle((nint)swapchainPtr), context);
        }
    }

    /// <summary>
    /// Acquires the next available surface from the swapchain for rendering.
    /// </summary>
    /// <returns>
    /// An <see cref="ImpellerSurface"/> ready for rendering, or an invalid surface if none is available.
    /// </returns>
    /// <remarks>
    /// <para>
    /// This method obtains the next presentable surface from the swapchain. After acquiring a surface,
    /// draw to it using <see cref="ImpellerSurface.Draw"/> and then present it with
    /// <see cref="ImpellerSurface.Present"/>.
    /// </para>
    /// <para>
    /// If no surface is currently available (e.g., swapchain is out of sync), the returned
    /// surface will have <see cref="ImpellerSurface.IsInvalid"/> set to <c>true</c>.
    /// In this case, the caller should skip rendering for this frame and try again.
    /// </para>
    /// <para>
    /// The surface is managed by the swapchain and will be returned to the swapchain pool
    /// when presented or disposed.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// while (running)
    /// {
    ///     using var surface = swapchain.AcquireNextSurface();
    ///
    ///     if (surface.IsInvalid)
    ///     {
    ///         // No surface available, skip this frame
    ///         continue;
    ///     }
    ///
    ///     // Draw to the surface
    ///     surface.Draw(displayList);
    ///
    ///     // Present the rendered content
    ///     surface.Present();
    /// }
    /// </code>
    /// </example>
    public ImpellerSurface AcquireNextSurface()
    {
        if (_handle.IsInvalid)
            throw new ObjectDisposedException(nameof(ImpellerVulkanSwapchain));

        unsafe
        {
            ImpellerSurface_* surfacePtr = NativeMethods.ImpellerVulkanSwapchainAcquireNextSurfaceNew(
                (ImpellerVulkanSwapchain_*)_handle.DangerousGetHandle());

            var surfaceHandle = new ImpellerSurfaceHandle((nint)surfacePtr);
            return ImpellerSurface.FromHandleAndContext(surfaceHandle, _context);
        }
    }

    /// <summary>
    /// Releases all resources used by the <see cref="ImpellerVulkanSwapchain"/>.
    /// </summary>
    public void Dispose()
    {
        _handle.Dispose();
    }
}
