using System;
using System.Runtime.InteropServices;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents an Impeller rendering context that manages the lifecycle of native rendering resources.
/// </summary>
/// <remarks>
/// <para>
/// An <see cref="ImpellerContext"/> provides a managed wrapper around Impeller's native rendering context.
/// It supports multiple rendering backends: OpenGL ES, Metal, and Vulkan.
/// </para>
/// <para>
/// Create contexts using the static factory methods:
/// <list type="bullet">
/// <item><see cref="CreateMetal"/> - for macOS/iOS using Metal</item>
/// <item><see cref="CreateOpenGLES"/> - for cross-platform OpenGL ES</item>
/// <item><see cref="CreateVulkan"/> - for cross-platform Vulkan</item>
/// </list>
/// </para>
/// <para>
/// The context implements <see cref="IDisposable"/> and should be disposed when no longer needed,
/// typically using a <c>using</c> statement.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// using var context = ImpellerContext.CreateMetal();
/// if (!context.IsInvalid)
/// {
///     // Use the context for rendering
/// }
/// </code>
/// </example>
public sealed class ImpellerContext : IDisposable
{
    private readonly ImpellerContextHandle _handle;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerContext"/> class with the specified handle.
    /// </summary>
    /// <param name="handle">The native context handle.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="handle"/> is null.</exception>
    private ImpellerContext(ImpellerContextHandle handle)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
    }

    /// <summary>
    /// Gets a value indicating whether the context handle is invalid.
    /// </summary>
    /// <value>
    /// <c>true</c> if the context is invalid (e.g., backend not available or creation failed); otherwise, <c>false</c>.
    /// </value>
    /// <remarks>
    /// An invalid context can occur when:
    /// <list type="bullet">
    /// <item>The requested rendering backend is not available on the current platform</item>
    /// <item>Context creation failed due to insufficient resources</item>
    /// <item>The version check failed</item>
    /// </list>
    /// Always check this property after creating a context before attempting to use it.
    /// </remarks>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native context pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs. Improper use can lead to memory corruption or crashes.
    /// </para>
    /// <para>
    /// The returned pointer is only valid while this <see cref="ImpellerContext"/> is alive and not disposed.
    /// Do not cache this pointer beyond the lifetime of the context.
    /// </para>
    /// </remarks>
    public IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Creates an OpenGL ES rendering context with the specified GL proc address resolver.
    /// </summary>
    /// <param name="procAddressResolver">
    /// A function that resolves OpenGL ES procedure addresses. Takes a procedure name
    /// (e.g., "glGetString") and returns the function pointer, or <see cref="IntPtr.Zero"/> if not found.
    /// </param>
    /// <returns>
    /// A new <see cref="ImpellerContext"/> instance. Check <see cref="IsInvalid"/> to determine
    /// if the context was created successfully.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="procAddressResolver"/> is <c>null</c>.
    /// </exception>
    /// <remarks>
    /// <para>
    /// <strong>IMPORTANT THREADING RESTRICTION:</strong> OpenGL ES contexts must be created, used,
    /// and disposed on the same thread. This restriction does not apply to Metal or Vulkan contexts.
    /// Using the context on a different thread will cause OpenGL operations to stall.
    /// </para>
    /// <para>
    /// The <paramref name="procAddressResolver"/> is typically provided by the OpenGL ES
    /// implementation (e.g., <c>eglGetProcAddress</c> on EGL-based systems, or
    /// <c>glfwGetProcAddress</c> when using GLFW).
    /// </para>
    /// <para>
    /// The created context automatically uses the correct Impeller API version and does not require
    /// manual version management.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Using GLFW
    /// Func&lt;string, IntPtr&gt; resolver = procName =&gt;
    /// {
    ///     return glfwGetProcAddress(procName);
    /// };
    /// using var context = ImpellerContext.CreateOpenGLES(resolver);
    /// if (context.IsInvalid)
    /// {
    ///     Console.WriteLine("Failed to create OpenGL ES context");
    ///     return;
    /// }
    /// // Use the context for rendering (on the same thread)
    /// </code>
    /// </example>
    public static ImpellerContext CreateOpenGLES(Func<string, IntPtr> procAddressResolver)
    {
        if (procAddressResolver == null)
        {
            throw new ArgumentNullException(nameof(procAddressResolver));
        }

        uint version = NativeMethods.ImpellerGetVersion();

        // Pin the resolver delegate during the native call
        GCHandle gcHandle = GCHandle.Alloc(procAddressResolver);
        try
        {
            unsafe
            {
                // Create a function pointer to our callback
                delegate* unmanaged[Cdecl]<byte*, void*, void*> callback = &GLProcAddressCallback;
                void* userData = (void*)GCHandle.ToIntPtr(gcHandle);

                ImpellerContext_* nativeHandle = NativeMethods.ImpellerContextCreateOpenGLESNew(
                    version,
                    callback,
                    userData);

                var handle = new ImpellerContextHandle((nint)nativeHandle);
                return new ImpellerContext(handle);
            }
        }
        finally
        {
            gcHandle.Free();
        }
    }

    /// <summary>
    /// Unmanaged callback for OpenGL ES proc address resolution.
    /// </summary>
    [UnmanagedCallersOnly(CallConvs = new[] { typeof(System.Runtime.CompilerServices.CallConvCdecl) })]
    private static unsafe void* GLProcAddressCallback(byte* procName, void* userData)
    {
        try
        {
            // Reconstruct the GCHandle and get the managed delegate
            GCHandle handle = GCHandle.FromIntPtr((IntPtr)userData);
            var resolver = (Func<string, IntPtr>)handle.Target!;

            // Convert the C string to a managed string
            string? name = Marshal.PtrToStringUTF8((IntPtr)procName);
            if (name == null)
            {
                return null;
            }

            // Call the managed resolver and return the result
            IntPtr result = resolver(name);
            return (void*)result;
        }
        catch
        {
            // If anything goes wrong, return null to indicate failure
            return null;
        }
    }

    /// <summary>
    /// Creates a Vulkan rendering context with the specified settings.
    /// </summary>
    /// <param name="settings">The Vulkan-specific configuration settings.</param>
    /// <returns>
    /// A new <see cref="ImpellerContext"/> instance. Check <see cref="IsInvalid"/> to determine
    /// if the context was created successfully.
    /// </returns>
    /// <remarks>
    /// <para>
    /// Vulkan contexts require proper Vulkan drivers to be installed on the system.
    /// If Vulkan is not available, this method will return a context with <see cref="IsInvalid"/> set to <c>true</c>.
    /// </para>
    /// <para>
    /// The created context automatically uses the correct Impeller API version and does not require
    /// manual version management.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var settings = new ImpellerContextVulkanSettings
    /// {
    ///     // Configure Vulkan settings
    /// };
    /// using var context = ImpellerContext.CreateVulkan(settings);
    /// if (context.IsInvalid)
    /// {
    ///     Console.WriteLine("Vulkan is not available on this system");
    ///     return;
    /// }
    /// // Use the context for rendering
    /// </code>
    /// </example>
    public static ImpellerContext CreateVulkan(ImpellerContextVulkanSettings settings)
    {
        uint version = NativeMethods.ImpellerGetVersion();
        unsafe
        {
            ImpellerContext_* nativeHandle = NativeMethods.ImpellerContextCreateVulkanNew(version, &settings);
            var handle = new ImpellerContextHandle((nint)nativeHandle);
            return new ImpellerContext(handle);
        }
    }

    /// <summary>
    /// Creates a Metal rendering context using the system default Metal device.
    /// </summary>
    /// <returns>
    /// A new <see cref="ImpellerContext"/> instance. Check <see cref="IsInvalid"/> to determine
    /// if the context was created successfully.
    /// </returns>
    /// <remarks>
    /// <para>
    /// Metal contexts are only available on macOS, iOS, tvOS, and Mac Catalyst platforms.
    /// On other platforms, this method will return a context with <see cref="IsInvalid"/> set to <c>true</c>.
    /// </para>
    /// <para>
    /// The created context automatically uses the correct Impeller API version and does not require
    /// manual version management.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// using var context = ImpellerContext.CreateMetal();
    /// if (context.IsInvalid)
    /// {
    ///     Console.WriteLine("Metal is not available on this platform");
    ///     return;
    /// }
    /// // Use the context for rendering
    /// </code>
    /// </example>
    public static ImpellerContext CreateMetal()
    {
        uint version = NativeMethods.ImpellerGetVersion();
        unsafe
        {
            ImpellerContext_* nativeHandle = NativeMethods.ImpellerContextCreateMetalNew(version);
            var handle = new ImpellerContextHandle((nint)nativeHandle);
            return new ImpellerContext(handle);
        }
    }

    /// <summary>
    /// Releases all resources used by the <see cref="ImpellerContext"/>.
    /// </summary>
    /// <remarks>
    /// This method is safe to call multiple times. After the first call, subsequent calls have no effect.
    /// The underlying native resources will be released via the SafeHandle finalizer if Dispose is not called.
    /// </remarks>

    /// <summary>
    /// Retrieves Vulkan-specific information from a Vulkan rendering context.
    /// </summary>
    /// <returns>
    /// An <see cref="ImpellerContextVulkanInfo"/> structure containing Vulkan handles and details.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when called on a non-Vulkan context (Metal or OpenGL ES).
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// Thrown when called on a disposed context.
    /// </exception>
    /// <remarks>
    /// <para>
    /// This method can only be called on contexts created via <see cref="CreateVulkan"/>.
    /// Calling it on Metal or OpenGL ES contexts will result in an exception.
    /// </para>
    /// <para>
    /// The returned structure contains native Vulkan handles such as VkInstance,
    /// VkPhysicalDevice, VkDevice, and VkQueue. These handles can be used for advanced
    /// Vulkan interop scenarios but should be used with caution.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var settings = new ImpellerContextVulkanSettings { /* ... */ };
    /// using var context = ImpellerContext.CreateVulkan(settings);
    ///
    /// if (!context.IsInvalid)
    /// {
    ///     var vulkanInfo = context.GetVulkanInfo();
    ///     Console.WriteLine($"Vulkan Instance: 0x{vulkanInfo.Instance:X}");
    ///     Console.WriteLine($"Vulkan Device: 0x{vulkanInfo.Device:X}");
    /// }
    /// </code>
    /// </example>
    public ImpellerContextVulkanInfo GetVulkanInfo()
    {
        if (_handle.IsInvalid)
            throw new ObjectDisposedException(nameof(ImpellerContext));

        unsafe
        {
            ImpellerContextVulkanInfo info = new();
            NativeMethods.ImpellerContextGetVulkanInfo(
                (ImpellerContext_*)_handle.DangerousGetHandle(),
                &info);
            return info;
        }
    }

    public void Dispose()
    {
        _handle.Dispose();
    }
}
