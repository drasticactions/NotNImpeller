// <copyright file="ImpellerPathHandle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller path pointers.
/// Manages the lifetime of ImpellerPath_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerPathHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerPathHandle"/> class.
    /// </summary>
    public ImpellerPathHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerPathHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native path pointer.</param>
    public ImpellerPathHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller path handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerPathRelease((ImpellerPath_*)handle);
            }
        }

        return true;
    }
}
