using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller color filter pointers.
/// Manages the lifetime of ImpellerColorFilter_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerColorFilterHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerColorFilterHandle"/> class.
    /// </summary>
    public ImpellerColorFilterHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerColorFilterHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native color filter pointer.</param>
    public ImpellerColorFilterHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller color filter handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerColorFilterRelease((ImpellerColorFilter_*)handle);
            }
        }

        return true;
    }
}
