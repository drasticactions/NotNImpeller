// <copyright file="ImpellerLineMetricsHandle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller line metrics pointers.
/// Manages the lifetime of ImpellerLineMetrics_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerLineMetricsHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerLineMetricsHandle"/> class.
    /// </summary>
    public ImpellerLineMetricsHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerLineMetricsHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native line metrics pointer.</param>
    public ImpellerLineMetricsHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller line metrics handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerLineMetricsRelease((ImpellerLineMetrics_*)handle);
            }
        }

        return true;
    }
}
