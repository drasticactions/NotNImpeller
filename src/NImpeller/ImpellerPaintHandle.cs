using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller paint pointers.
/// Manages the lifetime of ImpellerPaint_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerPaintHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerPaintHandle"/> class.
    /// </summary>
    public ImpellerPaintHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerPaintHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native paint pointer.</param>
    public ImpellerPaintHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller paint handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerPaintRelease((ImpellerPaint_*)handle);
            }
        }

        return true;
    }
}
