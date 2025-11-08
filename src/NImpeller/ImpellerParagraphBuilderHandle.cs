// <copyright file="ImpellerParagraphBuilderHandle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller paragraph builder pointers.
/// Manages the lifetime of ImpellerParagraphBuilder_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerParagraphBuilderHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerParagraphBuilderHandle"/> class.
    /// </summary>
    public ImpellerParagraphBuilderHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerParagraphBuilderHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native paragraph builder pointer.</param>
    public ImpellerParagraphBuilderHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller paragraph builder handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerParagraphBuilderRelease((ImpellerParagraphBuilder_*)handle);
            }
        }

        return true;
    }
}
