using System.Runtime.InteropServices;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle for managing the lifetime of native Impeller texture pointers.
/// </summary>
internal sealed class ImpellerTextureHandle : SafeHandle
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerTextureHandle"/> class.
    /// </summary>
    public ImpellerTextureHandle() : base(IntPtr.Zero, true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerTextureHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native texture pointer.</param>
    public ImpellerTextureHandle(nint handle) : base(IntPtr.Zero, true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Gets a value indicating whether the handle is invalid.
    /// </summary>
    public override bool IsInvalid => handle == IntPtr.Zero;

    /// <summary>
    /// Releases the native texture handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerTextureRelease((ImpellerTexture_*)handle);
            }
        }
        return true;
    }
}
