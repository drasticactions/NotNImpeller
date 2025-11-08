// <copyright file="ImpellerParagraphHandle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller paragraph pointers.
/// Manages the lifetime of ImpellerParagraph_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerParagraphHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerParagraphHandle"/> class.
    /// </summary>
    public ImpellerParagraphHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerParagraphHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native paragraph pointer.</param>
    public ImpellerParagraphHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller paragraph handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerParagraphRelease((ImpellerParagraph_*)handle);
            }
        }

        return true;
    }
}
