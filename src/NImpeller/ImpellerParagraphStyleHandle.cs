// <copyright file="ImpellerParagraphStyleHandle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller paragraph style pointers.
/// Manages the lifetime of ImpellerParagraphStyle_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerParagraphStyleHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerParagraphStyleHandle"/> class.
    /// </summary>
    public ImpellerParagraphStyleHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerParagraphStyleHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native paragraph style pointer.</param>
    public ImpellerParagraphStyleHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller paragraph style handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerParagraphStyleRelease((ImpellerParagraphStyle_*)handle);
            }
        }

        return true;
    }
}
