// <copyright file="ImpellerFragmentProgram.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents a compiled fragment shader program for custom rendering effects.
/// </summary>
/// <remarks>
/// <para>
/// Fragment programs enable custom GLSL shader effects in Impeller. The shader must be
/// pre-compiled using the `impellerc` shader compiler - Impeller does not support
/// runtime shader compilation.
/// </para>
/// <para>
/// Fragment programs can be used with:
/// <list type="bullet">
/// <item><see cref="ImpellerColorSource.CreateFragmentProgram"/> for custom color shading</item>
/// <item><see cref="ImpellerImageFilter.CreateFragmentProgram"/> for custom image effects</item>
/// </list>
/// </para>
/// <para>
/// The fragment program implements <see cref="IDisposable"/> and should be disposed when no longer needed.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// // Load compiled shader data (from embedded resource or file)
/// byte[] shaderData = File.ReadAllBytes("shader.frag.iplr");
///
/// using var fragmentProgram = ImpellerFragmentProgram.CreateFromCompiledShader(shaderData);
/// if (fragmentProgram.IsInvalid)
/// {
///     Console.WriteLine("Failed to create fragment program");
///     return;
/// }
///
/// // Use with color source
/// using var colorSource = ImpellerColorSource.CreateFragmentProgram(
///     context, fragmentProgram, null, 0, null, 0);
/// </code>
/// </example>
public sealed class ImpellerFragmentProgram : IDisposable
{
    private readonly ImpellerFragmentProgramHandle _handle;
    private GCHandle _dataHandle;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerFragmentProgram"/> class.
    /// </summary>
    /// <param name="handle">The native fragment program handle.</param>
    /// <param name="dataHandle">The GC handle for pinned shader data.</param>
    private ImpellerFragmentProgram(ImpellerFragmentProgramHandle handle, GCHandle dataHandle)
    {
        _handle = handle;
        _dataHandle = dataHandle;
        _disposed = false;
    }

    /// <summary>
    /// Gets a value indicating whether the fragment program handle is invalid.
    /// </summary>
    /// <value>
    /// <c>true</c> if the handle is invalid (null or creation failed); otherwise, <c>false</c>.
    /// </value>
    /// <remarks>
    /// Always check this property after creating a fragment program. An invalid handle indicates
    /// that the shader data was incompatible or corrupted.
    /// </remarks>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native fragment program pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs. Improper use can lead to memory corruption or crashes.
    /// </para>
    /// </remarks>
    internal IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Creates a fragment program from pre-compiled shader data.
    /// </summary>
    /// <param name="shaderData">The compiled shader bytecode from `impellerc`.</param>
    /// <returns>A new <see cref="ImpellerFragmentProgram"/> instance.</returns>
    /// <remarks>
    /// <para>
    /// The shader data must be compiled using the `impellerc` tool from the Impeller SDK.
    /// Raw GLSL source code will not work - it must be pre-compiled.
    /// </para>
    /// <para>
    /// The shader data is pinned in memory for the lifetime of the fragment program.
    /// </para>
    /// <para>
    /// If the shader data is invalid or incompatible, the returned instance will have
    /// <see cref="IsInvalid"/> set to <c>true</c>.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// byte[] shaderData = File.ReadAllBytes("my_shader.frag.iplr");
    /// using var program = ImpellerFragmentProgram.CreateFromCompiledShader(shaderData);
    ///
    /// if (program.IsInvalid)
    /// {
    ///     Console.WriteLine("Failed to load fragment program");
    ///     return;
    /// }
    ///
    /// // Use program with color sources or image filters
    /// </code>
    /// </example>
    public static ImpellerFragmentProgram CreateFromCompiledShader(byte[] shaderData)
    {
        if (shaderData == null || shaderData.Length == 0)
        {
            return new ImpellerFragmentProgram(new ImpellerFragmentProgramHandle(IntPtr.Zero), default);
        }

        // Pin the shader data so it doesn't get moved by GC
        GCHandle dataHandle = GCHandle.Alloc(shaderData, GCHandleType.Pinned);

        unsafe
        {
            ImpellerMapping mapping = new()
            {
                data = (byte*)dataHandle.AddrOfPinnedObject(),
                length = (ulong)shaderData.Length,
                on_release = null, // We'll manage lifetime via GCHandle
            };

            ImpellerFragmentProgram_* nativeHandle = NativeMethods.ImpellerFragmentProgramNew(
                &mapping,
                null); // No user data needed

            return new ImpellerFragmentProgram(
                new ImpellerFragmentProgramHandle((nint)nativeHandle),
                dataHandle);
        }
    }

    /// <summary>
    /// Releases all resources used by the <see cref="ImpellerFragmentProgram"/>.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _handle.Dispose();

        if (_dataHandle.IsAllocated)
        {
            _dataHandle.Free();
        }

        _disposed = true;
    }
}
