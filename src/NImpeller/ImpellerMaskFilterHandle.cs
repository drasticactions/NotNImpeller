using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller mask filter pointers.
/// Manages the lifetime of ImpellerMaskFilter_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerMaskFilterHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerMaskFilterHandle"/> class.
    /// </summary>
    public ImpellerMaskFilterHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerMaskFilterHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native mask filter pointer.</param>
    public ImpellerMaskFilterHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller mask filter handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerMaskFilterRelease((ImpellerMaskFilter_*)handle);
            }
        }

        return true;
    }
}
