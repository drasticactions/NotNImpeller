using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller Vulkan swapchain pointers.
/// Manages the lifetime of ImpellerVulkanSwapchain_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerVulkanSwapchainHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerVulkanSwapchainHandle"/> class.
    /// </summary>
    public ImpellerVulkanSwapchainHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerVulkanSwapchainHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native Vulkan swapchain pointer.</param>
    public ImpellerVulkanSwapchainHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller Vulkan swapchain handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerVulkanSwapchainRelease((ImpellerVulkanSwapchain_*)handle);
            }
        }

        return true;
    }
}
