// <copyright file="ImpellerGlyphInfoHandle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller glyph info pointers.
/// Manages the lifetime of ImpellerGlyphInfo_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerGlyphInfoHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerGlyphInfoHandle"/> class.
    /// </summary>
    public ImpellerGlyphInfoHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerGlyphInfoHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native glyph info pointer.</param>
    public ImpellerGlyphInfoHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller glyph info handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerGlyphInfoRelease((ImpellerGlyphInfo_*)handle);
            }
        }

        return true;
    }
}
