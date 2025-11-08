// <copyright file="ImpellerParagraphStyle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System;
using System.Runtime.InteropServices;
using System.Text;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents a paragraph style that configures text appearance and layout properties.
/// </summary>
/// <remarks>
/// <para>
/// Paragraph styles are used with <see cref="ImpellerParagraphBuilder"/> to specify how text should be rendered.
/// Styles can be pushed onto a stack and applied to text runs, enabling rich text with multiple styles.
/// </para>
/// <para>
/// The style is mutable and can be configured using various setter methods before being pushed onto
/// a paragraph builder's style stack.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// using var style = ImpellerParagraphStyle.Create();
/// using var paint = new ImpellerPaint();
///
/// // Configure text appearance
/// paint.SetColor(Color.Black);
/// style.SetForeground(paint);
/// style.SetFontFamily("Arial");
/// style.SetFontSize(16);
/// style.SetFontWeight(FontWeight.Normal);
/// style.SetTextAlignment(TextAlignment.Left);
/// </code>
/// </example>
public sealed class ImpellerParagraphStyle : IDisposable
{
    private readonly ImpellerParagraphStyleHandle _handle;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerParagraphStyle"/> class with the specified handle.
    /// </summary>
    /// <param name="handle">The native paragraph style handle.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="handle"/> is null.</exception>
    private ImpellerParagraphStyle(ImpellerParagraphStyleHandle handle)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
    }

    /// <summary>
    /// Gets a value indicating whether the paragraph style handle is invalid.
    /// </summary>
    /// <value>
    /// <c>true</c> if the style is invalid (creation failed); otherwise, <c>false</c>.
    /// </value>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native paragraph style pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs.
    /// </para>
    /// </remarks>
    public IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Creates a new paragraph style with default values.
    /// </summary>
    /// <returns>
    /// A new <see cref="ImpellerParagraphStyle"/> instance. Check <see cref="IsInvalid"/> to determine
    /// if the style was created successfully.
    /// </returns>
    /// <example>
    /// <code>
    /// using var style = ImpellerParagraphStyle.Create();
    /// if (!style.IsInvalid)
    /// {
    ///     // Configure the style
    ///     style.SetFontSize(14);
    /// }
    /// </code>
    /// </example>
    public static ImpellerParagraphStyle Create()
    {
        unsafe
        {
            var handle = NativeMethods.ImpellerParagraphStyleNew();
            return new ImpellerParagraphStyle(new ImpellerParagraphStyleHandle((nint)handle));
        }
    }

    /// <summary>
    /// Sets the foreground paint for the text (text color and style).
    /// </summary>
    /// <param name="paint">The paint to use for rendering text.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="paint"/> is null.</exception>
    /// <exception cref="ObjectDisposedException">Thrown when the style has been disposed.</exception>
    /// <remarks>
    /// The foreground paint determines the color and style of the text characters.
    /// The paint object is not retained; its current configuration is copied.
    /// </remarks>
    public void SetForeground(ImpellerPaint paint)
    {
        if (paint == null)
        {
            throw new ArgumentNullException(nameof(paint));
        }

        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphStyle));
        }

        unsafe
        {
            NativeMethods.ImpellerParagraphStyleSetForeground(
                (ImpellerParagraphStyle_*)_handle.DangerousGetHandle(),
                (ImpellerPaint_*)paint.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Sets the background paint for the text (background highlight color).
    /// </summary>
    /// <param name="paint">The paint to use for rendering text background.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="paint"/> is null.</exception>
    /// <exception cref="ObjectDisposedException">Thrown when the style has been disposed.</exception>
    /// <remarks>
    /// The background paint draws a highlight behind the text.
    /// The paint object is not retained; its current configuration is copied.
    /// </remarks>
    public void SetBackground(ImpellerPaint paint)
    {
        if (paint == null)
        {
            throw new ArgumentNullException(nameof(paint));
        }

        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphStyle));
        }

        unsafe
        {
            NativeMethods.ImpellerParagraphStyleSetBackground(
                (ImpellerParagraphStyle_*)_handle.DangerousGetHandle(),
                (ImpellerPaint_*)paint.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Sets the font weight (thickness).
    /// </summary>
    /// <param name="weight">The font weight from Thin (100) to Black (900).</param>
    /// <exception cref="ObjectDisposedException">Thrown when the style has been disposed.</exception>
    /// <remarks>
    /// Common weights are Normal (400) and Bold (700).
    /// </remarks>
    public void SetFontWeight(FontWeight weight)
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphStyle));
        }

        unsafe
        {
            NativeMethods.ImpellerParagraphStyleSetFontWeight(
                (ImpellerParagraphStyle_*)_handle.DangerousGetHandle(),
                (uint)weight);
        }
    }

    /// <summary>
    /// Sets the font style (normal or italic).
    /// </summary>
    /// <param name="style">The font style.</param>
    /// <exception cref="ObjectDisposedException">Thrown when the style has been disposed.</exception>
    public void SetFontStyle(FontStyle style)
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphStyle));
        }

        unsafe
        {
            NativeMethods.ImpellerParagraphStyleSetFontStyle(
                (ImpellerParagraphStyle_*)_handle.DangerousGetHandle(),
                (uint)style);
        }
    }

    /// <summary>
    /// Sets the font family name.
    /// </summary>
    /// <param name="fontFamily">
    /// The font family name (e.g., "Arial", "Helvetica").
    /// Must match a font registered with <see cref="ImpellerTypographyContext.RegisterFont(byte[])"/>
    /// or a system font.
    /// </param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="fontFamily"/> is null.</exception>
    /// <exception cref="ObjectDisposedException">Thrown when the style has been disposed.</exception>
    public void SetFontFamily(string fontFamily)
    {
        if (fontFamily == null)
        {
            throw new ArgumentNullException(nameof(fontFamily));
        }

        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphStyle));
        }

        unsafe
        {
            var utf8Bytes = Encoding.UTF8.GetBytes(fontFamily + '\0');
            fixed (byte* ptr = utf8Bytes)
            {
                NativeMethods.ImpellerParagraphStyleSetFontFamily(
                    (ImpellerParagraphStyle_*)_handle.DangerousGetHandle(),
                    ptr);
            }
        }
    }

    /// <summary>
    /// Sets the font size in logical pixels.
    /// </summary>
    /// <param name="size">The font size in logical pixels.</param>
    /// <exception cref="ObjectDisposedException">Thrown when the style has been disposed.</exception>
    /// <remarks>
    /// Font size should be positive. Common sizes range from 8 to 72 points.
    /// </remarks>
    public void SetFontSize(float size)
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphStyle));
        }

        unsafe
        {
            NativeMethods.ImpellerParagraphStyleSetFontSize(
                (ImpellerParagraphStyle_*)_handle.DangerousGetHandle(),
                size);
        }
    }

    /// <summary>
    /// Sets the line height multiplier.
    /// </summary>
    /// <param name="height">The line height multiplier (1.0 = normal spacing).</param>
    /// <exception cref="ObjectDisposedException">Thrown when the style has been disposed.</exception>
    /// <remarks>
    /// Values greater than 1.0 increase line spacing, values less than 1.0 decrease it.
    /// Typical values range from 1.0 to 2.0.
    /// </remarks>
    public void SetHeight(float height)
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphStyle));
        }

        unsafe
        {
            NativeMethods.ImpellerParagraphStyleSetHeight(
                (ImpellerParagraphStyle_*)_handle.DangerousGetHandle(),
                height);
        }
    }

    /// <summary>
    /// Sets the text alignment.
    /// </summary>
    /// <param name="alignment">The horizontal text alignment.</param>
    /// <exception cref="ObjectDisposedException">Thrown when the style has been disposed.</exception>
    /// <remarks>
    /// Start and End alignments are direction-aware: Start=Left for LTR, Start=Right for RTL.
    /// </remarks>
    public void SetTextAlignment(TextAlignment alignment)
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphStyle));
        }

        unsafe
        {
            NativeMethods.ImpellerParagraphStyleSetTextAlignment(
                (ImpellerParagraphStyle_*)_handle.DangerousGetHandle(),
                (uint)alignment);
        }
    }

    /// <summary>
    /// Sets the text direction (left-to-right or right-to-left).
    /// </summary>
    /// <param name="direction">The text direction.</param>
    /// <exception cref="ObjectDisposedException">Thrown when the style has been disposed.</exception>
    public void SetTextDirection(TextDirection direction)
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphStyle));
        }

        unsafe
        {
            NativeMethods.ImpellerParagraphStyleSetTextDirection(
                (ImpellerParagraphStyle_*)_handle.DangerousGetHandle(),
                (uint)direction);
        }
    }

    /// <summary>
    /// Sets the text decoration (underline, overline, line-through).
    /// </summary>
    /// <param name="decoration">The text decoration configuration.</param>
    /// <exception cref="ObjectDisposedException">Thrown when the style has been disposed.</exception>
    /// <remarks>
    /// Multiple decoration types can be combined using the flags enum.
    /// </remarks>
    public void SetTextDecoration(TextDecoration decoration)
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphStyle));
        }

        unsafe
        {
            var nativeDecoration = new ImpellerTextDecoration
            {
                types = (int)decoration.Type,
                style = (uint)decoration.Style,
                color = new ImpellerColor
                {
                    red = decoration.Color.R,
                    green = decoration.Color.G,
                    blue = decoration.Color.B,
                    alpha = decoration.Color.A,
                    color_space = (uint)decoration.Color.ColorSpace,
                },
            };

            NativeMethods.ImpellerParagraphStyleSetTextDecoration(
                (ImpellerParagraphStyle_*)_handle.DangerousGetHandle(),
                &nativeDecoration);
        }
    }

    /// <summary>
    /// Sets the maximum number of lines for text.
    /// </summary>
    /// <param name="maxLines">The maximum number of lines (0 = unlimited).</param>
    /// <exception cref="ObjectDisposedException">Thrown when the style has been disposed.</exception>
    /// <remarks>
    /// When maxLines is exceeded and an ellipsis is set, the text will be truncated with the ellipsis.
    /// </remarks>
    public void SetMaxLines(uint maxLines)
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphStyle));
        }

        unsafe
        {
            NativeMethods.ImpellerParagraphStyleSetMaxLines(
                (ImpellerParagraphStyle_*)_handle.DangerousGetHandle(),
                maxLines);
        }
    }

    /// <summary>
    /// Sets the locale for text shaping and line breaking.
    /// </summary>
    /// <param name="locale">The locale string (e.g., "en-US", "ja-JP").</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="locale"/> is null.</exception>
    /// <exception cref="ObjectDisposedException">Thrown when the style has been disposed.</exception>
    public void SetLocale(string locale)
    {
        if (locale == null)
        {
            throw new ArgumentNullException(nameof(locale));
        }

        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphStyle));
        }

        unsafe
        {
            var utf8Bytes = Encoding.UTF8.GetBytes(locale + '\0');
            fixed (byte* ptr = utf8Bytes)
            {
                NativeMethods.ImpellerParagraphStyleSetLocale(
                    (ImpellerParagraphStyle_*)_handle.DangerousGetHandle(),
                    ptr);
            }
        }
    }

    /// <summary>
    /// Sets the ellipsis string used when text is truncated.
    /// </summary>
    /// <param name="ellipsis">The ellipsis string (e.g., "...", "…").</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="ellipsis"/> is null.</exception>
    /// <exception cref="ObjectDisposedException">Thrown when the style has been disposed.</exception>
    /// <remarks>
    /// The ellipsis is only used when maxLines is set and text exceeds that limit.
    /// </remarks>
    public void SetEllipsis(string ellipsis)
    {
        if (ellipsis == null)
        {
            throw new ArgumentNullException(nameof(ellipsis));
        }

        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraphStyle));
        }

        unsafe
        {
            var utf8Bytes = Encoding.UTF8.GetBytes(ellipsis + '\0');
            fixed (byte* ptr = utf8Bytes)
            {
                NativeMethods.ImpellerParagraphStyleSetEllipsis(
                    (ImpellerParagraphStyle_*)_handle.DangerousGetHandle(),
                    ptr);
            }
        }
    }

    /// <summary>
    /// Disposes the paragraph style and releases native resources.
    /// </summary>
    public void Dispose()
    {
        _handle.Dispose();
        GC.SuppressFinalize(this);
    }
}
