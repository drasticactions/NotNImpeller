// <copyright file="ImpellerParagraphBuilder.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System;
using System.Runtime.InteropServices;
using System.Text;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents a builder for creating paragraphs with styled text.
/// </summary>
/// <remarks>
/// <para>
/// Paragraph builders use a style stack to construct paragraphs with rich text.
/// Use <see cref="PushStyle"/> to push a style onto the stack, <see cref="AddText"/> to add text
/// with the current style, and <see cref="PopStyle"/> to pop styles off the stack.
/// </para>
/// <para>
/// Once all text is added, call <see cref="Build"/> to create an immutable <see cref="ImpellerParagraph"/>
/// that can be drawn to a display list.
/// </para>
/// <para>
/// The builder can be reused after calling <see cref="Build"/> to create multiple paragraphs.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// using var builder = ImpellerParagraphBuilder.Create(typographyContext);
/// using var style1 = ImpellerParagraphStyle.Create();
/// using var style2 = ImpellerParagraphStyle.Create();
/// using var paint = new ImpellerPaint();
///
/// // Setup first style (regular)
/// paint.SetColor(Color.Black);
/// style1.SetForeground(paint);
/// style1.SetFontSize(16);
///
/// // Setup second style (bold)
/// style2.SetForeground(paint);
/// style2.SetFontSize(16);
/// style2.SetFontWeight(FontWeight.Bold);
///
/// // Build paragraph with mixed styles
/// builder.PushStyle(style1);
/// builder.AddText("Regular text ");
/// builder.PushStyle(style2);
/// builder.AddText("bold text");
/// builder.PopStyle();
/// builder.AddText(" back to regular.");
///
/// using var paragraph = builder.Build(maxWidth: 400);
/// </code>
/// </example>
public sealed class ImpellerParagraphBuilder : IDisposable
{
    private readonly ImpellerParagraphBuilderHandle _handle;
    private readonly ImpellerTypographyContext _typographyContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerParagraphBuilder"/> class with the specified handle.
    /// </summary>
    /// <param name="handle">The native paragraph builder handle.</param>
    /// <param name="typographyContext">The typography context that created this builder.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="handle"/> or <paramref name="typographyContext"/> is null.</exception>
    private ImpellerParagraphBuilder(ImpellerParagraphBuilderHandle handle, ImpellerTypographyContext typographyContext)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
        _typographyContext = typographyContext ?? throw new ArgumentNullException(nameof(typographyContext));
    }

    /// <summary>
    /// Gets a value indicating whether the paragraph builder handle is invalid.
    /// </summary>
    /// <value>
    /// <c>true</c> if the builder is invalid (creation failed); otherwise, <c>false</c>.
    /// </value>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native paragraph builder pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs.
    /// </para>
    /// </remarks>
    public IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Creates a new paragraph builder using the specified typography context.
    /// </summary>
    /// <param name="typographyContext">
    /// The typography context to use for text layout.
    /// The context will be kept alive for the lifetime of the builder and any paragraphs built from it.
    /// </param>
    /// <returns>
    /// A new <see cref="ImpellerParagraphBuilder"/> instance. Check <see cref="IsInvalid"/> to determine
    /// if the builder was created successfully.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="typographyContext"/> is null.</exception>
    /// <example>
    /// <code>
    /// using var typographyContext = ImpellerTypographyContext.Create();
    /// using var builder = ImpellerParagraphBuilder.Create(typographyContext);
    /// if (!builder.IsInvalid)
    /// {
    ///     // Use the builder to create paragraphs
    /// }
    /// </code>
    /// </example>
    public static ImpellerParagraphBuilder Create(ImpellerTypographyContext typographyContext)
    {
        if (typographyContext == null)
        {
            throw new ArgumentNullException(nameof(typographyContext));
        }

        unsafe
        {
            var handle = NativeMethods.ImpellerParagraphBuilderNew(
                (ImpellerTypographyContext_*)typographyContext.DangerousGetHandle());
            return new ImpellerParagraphBuilder(
                new ImpellerParagraphBuilderHandle((nint)handle),
                typographyContext);
        }
    }

    /// <summary>
    /// Pushes a paragraph style onto the style stack.
    /// </summary>
    /// <param name="style">The style to push onto the stack.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="style"/> is null.</exception>
    /// <exception cref="ObjectDisposedException">Thrown when the builder has been disposed.</exception>
    /// <remarks>
    /// <para>
    /// Text added with <see cref="AddText"/> after this call will use this style.
    /// Multiple styles can be pushed to create nested style contexts.
    /// </para>
    /// <para>
    /// Each <see cref="PushStyle"/> must be balanced with a <see cref="PopStyle"/> call,
    /// or the style will remain on the stack for all subsequent text.
    /// </para>
    /// </remarks>
    public void PushStyle(ImpellerParagraphStyle style)
    {
        if (style == null)
        {
            throw new ArgumentNullException(nameof(style));
        }

        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphBuilder));
        }

        unsafe
        {
            NativeMethods.ImpellerParagraphBuilderPushStyle(
                (ImpellerParagraphBuilder_*)_handle.DangerousGetHandle(),
                (ImpellerParagraphStyle_*)style.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Pops the most recently pushed style from the style stack.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown when the builder has been disposed.</exception>
    /// <remarks>
    /// After popping, text will be styled with the next style on the stack.
    /// If the stack becomes empty, subsequent text may use default styling.
    /// </remarks>
    public void PopStyle()
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphBuilder));
        }

        unsafe
        {
            NativeMethods.ImpellerParagraphBuilderPopStyle(
                (ImpellerParagraphBuilder_*)_handle.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Adds UTF-8 text to the paragraph with the current style.
    /// </summary>
    /// <param name="text">The text to add. Can contain Unicode characters, emoji, etc.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> is null.</exception>
    /// <exception cref="ObjectDisposedException">Thrown when the builder has been disposed.</exception>
    /// <remarks>
    /// <para>
    /// The text is automatically encoded as UTF-8 before being passed to the native API.
    /// All Unicode characters including emoji and complex scripts are supported.
    /// </para>
    /// <para>
    /// The text is styled with the current top style on the style stack.
    /// Push styles with <see cref="PushStyle"/> before adding text to apply styling.
    /// </para>
    /// </remarks>
    public void AddText(string text)
    {
        if (text == null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphBuilder));
        }

        unsafe
        {
            var utf8Bytes = Encoding.UTF8.GetBytes(text);
            fixed (byte* ptr = utf8Bytes)
            {
                NativeMethods.ImpellerParagraphBuilderAddText(
                    (ImpellerParagraphBuilder_*)_handle.DangerousGetHandle(),
                    ptr,
                    (uint)utf8Bytes.Length);
            }
        }
    }

    /// <summary>
    /// Builds an immutable paragraph from the current builder state.
    /// </summary>
    /// <param name="maxWidth">
    /// The maximum width constraint for text layout in logical pixels.
    /// Text will wrap to fit within this width.
    /// </param>
    /// <returns>
    /// A new <see cref="ImpellerParagraph"/> instance. Check <see cref="ImpellerParagraph.IsInvalid"/>
    /// to determine if the paragraph was created successfully.
    /// </returns>
    /// <exception cref="ObjectDisposedException">Thrown when the builder has been disposed.</exception>
    /// <remarks>
    /// <para>
    /// The builder can be reused after calling this method to create additional paragraphs.
    /// The typography context will be kept alive for the lifetime of the returned paragraph.
    /// </para>
    /// <para>
    /// The returned paragraph is immutable and thread-safe (for reading). It contains the fully
    /// laid-out text ready for rendering.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// builder.PushStyle(style);
    /// builder.AddText("Hello, World!");
    /// using var paragraph = builder.Build(maxWidth: 300);
    ///
    /// // Builder can be reused
    /// builder.AddText("More text");
    /// using var paragraph2 = builder.Build(maxWidth: 300);
    /// </code>
    /// </example>
    public ImpellerParagraph Build(float maxWidth)
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphBuilder));
        }

        unsafe
        {
            var handle = NativeMethods.ImpellerParagraphBuilderBuildParagraphNew(
                (ImpellerParagraphBuilder_*)_handle.DangerousGetHandle(),
                maxWidth);
            return new ImpellerParagraph(
                new ImpellerParagraphHandle((nint)handle),
                _typographyContext);
        }
    }

    /// <summary>
    /// Disposes the paragraph builder and releases native resources.
    /// </summary>
    public void Dispose()
    {
        _handle.Dispose();
        GC.SuppressFinalize(this);
    }
}
