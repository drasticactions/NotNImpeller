using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller display list builder pointers.
/// Manages the lifetime of ImpellerDisplayListBuilder_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerDisplayListBuilderHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerDisplayListBuilderHandle"/> class.
    /// </summary>
    public ImpellerDisplayListBuilderHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerDisplayListBuilderHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native display list builder pointer.</param>
    public ImpellerDisplayListBuilderHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller display list builder handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerDisplayListBuilderRelease((ImpellerDisplayListBuilder_*)handle);
            }
        }

        return true;
    }
}
