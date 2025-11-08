// <copyright file="ImpellerFragmentProgramHandle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using Microsoft.Win32.SafeHandles;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// SafeHandle wrapper for native Impeller fragment program pointers.
/// Manages the lifetime of ImpellerFragmentProgram_* handles with automatic finalization.
/// </summary>
internal sealed class ImpellerFragmentProgramHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerFragmentProgramHandle"/> class.
    /// </summary>
    public ImpellerFragmentProgramHandle()
        : base(ownsHandle: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerFragmentProgramHandle"/> class with the specified pointer.
    /// </summary>
    /// <param name="handle">The native fragment program pointer.</param>
    public ImpellerFragmentProgramHandle(nint handle)
        : base(ownsHandle: true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Releases the native Impeller fragment program handle.
    /// </summary>
    /// <returns>true if the handle was released successfully; otherwise, false.</returns>
    protected override bool ReleaseHandle()
    {
        if (handle != IntPtr.Zero)
        {
            unsafe
            {
                NativeMethods.ImpellerFragmentProgramRelease((ImpellerFragmentProgram_*)handle);
            }
        }

        return true;
    }
}
