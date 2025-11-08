// <copyright file="ImpellerSurfaceHandle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller surface pointers.
/// Manages the lifetime of ImpellerSurface_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerSurfaceHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerSurfaceHandle"/> class.
    /// </summary>
    public ImpellerSurfaceHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerSurfaceHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native surface pointer.</param>
    public ImpellerSurfaceHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller surface handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerSurfaceRelease((ImpellerSurface_*)handle);
            }
        }

        return true;
    }
}
