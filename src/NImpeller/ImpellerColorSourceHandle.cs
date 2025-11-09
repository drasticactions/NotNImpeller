using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller color source pointers.
/// Manages the lifetime of ImpellerColorSource_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerColorSourceHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerColorSourceHandle"/> class.
    /// </summary>
    public ImpellerColorSourceHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerColorSourceHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native color source pointer.</param>
    public ImpellerColorSourceHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller color source handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerColorSourceRelease((ImpellerColorSource_*)handle);
            }
        }

        return true;
    }
}
