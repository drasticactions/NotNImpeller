using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller context pointers.
/// Manages the lifetime of ImpellerContext_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerContextHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerContextHandle"/> class.
    /// </summary>
    public ImpellerContextHandle() : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerContextHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native context pointer.</param>
    public ImpellerContextHandle(nint handle) : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller context handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerContextRelease((ImpellerContext_*)handle);
            }
        }
        return true;
    }
}
