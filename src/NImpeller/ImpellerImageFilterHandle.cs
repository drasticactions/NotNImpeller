// <copyright file="ImpellerImageFilterHandle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller image filter pointers.
/// Manages the lifetime of ImpellerImageFilter_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerImageFilterHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerImageFilterHandle"/> class.
    /// </summary>
    public ImpellerImageFilterHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerImageFilterHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native image filter pointer.</param>
    public ImpellerImageFilterHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller image filter handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerImageFilterRelease((ImpellerImageFilter_*)handle);
            }
        }

        return true;
    }
}
