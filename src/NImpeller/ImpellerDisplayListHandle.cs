using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller display list pointers.
/// Manages the lifetime of ImpellerDisplayList_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerDisplayListHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerDisplayListHandle"/> class.
    /// </summary>
    public ImpellerDisplayListHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerDisplayListHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native display list pointer.</param>
    public ImpellerDisplayListHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller display list handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerDisplayListRelease((ImpellerDisplayList_*)handle);
            }
        }

        return true;
    }
}
