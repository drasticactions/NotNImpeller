// <copyright file="ImpellerTypographyContext.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System;
using System.Runtime.InteropServices;
using System.Text;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents an Impeller typography context for text layout and rendering.
/// </summary>
/// <remarks>
/// <para>
/// An <see cref="ImpellerTypographyContext"/> manages fonts and provides text layout capabilities.
/// Unlike graphics contexts, typography contexts are NOT thread-safe and must be used from a single thread.
/// </para>
/// <para>
/// Create a typography context using the <see cref="Create"/> factory method.
/// Fonts can be registered with the context using <see cref="RegisterFont(byte[])"/>.
/// </para>
/// <para>
/// The context implements <see cref="IDisposable"/> and should be disposed when no longer needed,
/// typically using a <c>using</c> statement.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// using var typographyContext = ImpellerTypographyContext.Create();
/// if (!typographyContext.IsInvalid)
/// {
///     // Register a custom font
///     byte[] fontData = File.ReadAllBytes("MyFont.ttf");
///     typographyContext.RegisterFont(fontData);
///
///     // Create paragraph builders and render text
/// }
/// </code>
/// </example>
public sealed class ImpellerTypographyContext : IDisposable
{
    private readonly ImpellerTypographyContextHandle _handle;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerTypographyContext"/> class with the specified handle.
    /// </summary>
    /// <param name="handle">The native typography context handle.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="handle"/> is null.</exception>
    private ImpellerTypographyContext(ImpellerTypographyContextHandle handle)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
    }

    /// <summary>
    /// Gets a value indicating whether the typography context handle is invalid.
    /// </summary>
    /// <value>
    /// <c>true</c> if the context is invalid (creation failed); otherwise, <c>false</c>.
    /// </value>
    /// <remarks>
    /// Always check this property after creating a context before attempting to use it.
    /// </remarks>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native typography context pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs. Improper use can lead to memory corruption or crashes.
    /// </para>
    /// <para>
    /// The returned pointer is only valid while this <see cref="ImpellerTypographyContext"/> is alive and not disposed.
    /// Do not cache this pointer beyond the lifetime of the context.
    /// </para>
    /// </remarks>
    public IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Creates a new typography context.
    /// </summary>
    /// <returns>
    /// A new <see cref="ImpellerTypographyContext"/> instance. Check <see cref="IsInvalid"/> to determine
    /// if the context was created successfully.
    /// </returns>
    /// <remarks>
    /// <para>
    /// Typography contexts are used to manage fonts and create paragraph builders for text layout.
    /// </para>
    /// <para>
    /// <strong>IMPORTANT THREADING RESTRICTION:</strong> Typography contexts are NOT thread-safe.
    /// All operations on a typography context must be performed from the same thread that created it.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// using var context = ImpellerTypographyContext.Create();
    /// if (!context.IsInvalid)
    /// {
    ///     // Use the context for text layout
    /// }
    /// </code>
    /// </example>
    public static ImpellerTypographyContext Create()
    {
        unsafe
        {
            var handle = NativeMethods.ImpellerTypographyContextNew();
            return new ImpellerTypographyContext(new ImpellerTypographyContextHandle((nint)handle));
        }
    }

    /// <summary>
    /// Registers a font with the typography context.
    /// </summary>
    /// <param name="fontData">
    /// The font file data in TrueType (.ttf) or OpenType (.otf) format.
    /// </param>
    /// <returns>
    /// <c>true</c> if the font was registered successfully; otherwise, <c>false</c>.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="fontData"/> is null.</exception>
    /// <exception cref="ObjectDisposedException">Thrown when the context has been disposed.</exception>
    /// <remarks>
    /// <para>
    /// Registered fonts can be used in paragraph styles by setting the font family name with
    /// <see cref="ImpellerParagraphStyle.SetFontFamily(string)"/>.
    /// </para>
    /// <para>
    /// The font data is copied during registration, so the input array can be reused or disposed
    /// after this method returns.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// byte[] fontData = File.ReadAllBytes("Roboto-Regular.ttf");
    /// bool success = context.RegisterFont(fontData);
    /// if (success)
    /// {
    ///     // Font is now available for use in paragraph styles
    ///     style.SetFontFamily("Roboto");
    /// }
    /// </code>
    /// </example>
    public bool RegisterFont(byte[] fontData)
    {
        if (fontData == null)
        {
            throw new ArgumentNullException(nameof(fontData));
        }

        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerTypographyContext));
        }

        unsafe
        {
            fixed (byte* dataPtr = fontData)
            {
                var mapping = new ImpellerMapping
                {
                    data = dataPtr,
                    length = (nuint)fontData.Length,
                    on_release = null,
                };

                return NativeMethods.ImpellerTypographyContextRegisterFont(
                    (ImpellerTypographyContext_*)_handle.DangerousGetHandle(),
                    &mapping,
                    null,
                    null);
            }
        }
    }

    /// <summary>
    /// Disposes the typography context and releases native resources.
    /// </summary>
    public void Dispose()
    {
        _handle.Dispose();
        GC.SuppressFinalize(this);
    }
}
