// <copyright file="ImpellerTypographyContextHandle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller typography context pointers.
/// Manages the lifetime of ImpellerTypographyContext_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerTypographyContextHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerTypographyContextHandle"/> class.
    /// </summary>
    public ImpellerTypographyContextHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerTypographyContextHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native typography context pointer.</param>
    public ImpellerTypographyContextHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller typography context handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerTypographyContextRelease((ImpellerTypographyContext_*)handle);
            }
        }

        return true;
    }
}
