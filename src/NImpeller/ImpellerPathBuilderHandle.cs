// <copyright file="ImpellerPathBuilderHandle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller path builder pointers.
/// Manages the lifetime of ImpellerPathBuilder_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerPathBuilderHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerPathBuilderHandle"/> class.
    /// </summary>
    public ImpellerPathBuilderHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerPathBuilderHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native path builder pointer.</param>
    public ImpellerPathBuilderHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller path builder handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerPathBuilderRelease((ImpellerPathBuilder_*)handle);
            }
        }

        return true;
    }
}
