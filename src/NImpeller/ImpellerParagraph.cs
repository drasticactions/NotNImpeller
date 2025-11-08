// <copyright file="ImpellerParagraph.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System;
using System.Runtime.InteropServices;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents an immutable, fully laid-out paragraph ready for rendering.
/// </summary>
/// <remarks>
/// <para>
/// Paragraphs are created by <see cref="ImpellerParagraphBuilder.Build"/> and contain
/// text that has been shaped, laid out, and is ready to be drawn.
/// </para>
/// <para>
/// Paragraphs are immutable and can be safely drawn multiple times. They provide
/// comprehensive measurement information including dimensions, baselines, line metrics,
/// and glyph information.
/// </para>
/// <para>
/// The paragraph holds a reference to the typography context that created it,
/// preventing premature disposal of context resources.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// using var paragraph = builder.Build(maxWidth: 400);
///
/// // Query dimensions
/// Console.WriteLine($"Height: {paragraph.Height}");
/// Console.WriteLine($"Lines: {paragraph.LineCount}");
///
/// // Draw to display list
/// displayListBuilder.DrawParagraph(paragraph, new Point(10, 10));
/// </code>
/// </example>
public sealed class ImpellerParagraph : IDisposable
{
    private readonly ImpellerParagraphHandle _handle;
    private readonly ImpellerTypographyContext _typographyContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerParagraph"/> class with the specified handle.
    /// </summary>
    /// <param name="handle">The native paragraph handle.</param>
    /// <param name="typographyContext">The typography context that created this paragraph.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="handle"/> or <paramref name="typographyContext"/> is null.</exception>
    internal ImpellerParagraph(ImpellerParagraphHandle handle, ImpellerTypographyContext typographyContext)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
        _typographyContext = typographyContext ?? throw new ArgumentNullException(nameof(typographyContext));
    }

    /// <summary>
    /// Gets a value indicating whether the paragraph handle is invalid.
    /// </summary>
    /// <value>
    /// <c>true</c> if the paragraph is invalid (creation failed); otherwise, <c>false</c>.
    /// </value>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the maximum width constraint used when laying out this paragraph.
    /// </summary>
    /// <value>The maximum width in logical pixels.</value>
    public float MaxWidth
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerParagraph));
            }

            unsafe
            {
                return NativeMethods.ImpellerParagraphGetMaxWidth(
                    (ImpellerParagraph_*)_handle.DangerousGetHandle());
            }
        }
    }

    /// <summary>
    /// Gets the total height of all lines in the paragraph.
    /// </summary>
    /// <value>The height in logical pixels.</value>
    public float Height
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerParagraph));
            }

            unsafe
            {
                return NativeMethods.ImpellerParagraphGetHeight(
                    (ImpellerParagraph_*)_handle.DangerousGetHandle());
            }
        }
    }

    /// <summary>
    /// Gets the width of the longest line in the paragraph.
    /// </summary>
    /// <value>The longest line width in logical pixels.</value>
    public float LongestLineWidth
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerParagraph));
            }

            unsafe
            {
                return NativeMethods.ImpellerParagraphGetLongestLineWidth(
                    (ImpellerParagraph_*)_handle.DangerousGetHandle());
            }
        }
    }

    /// <summary>
    /// Gets the minimum intrinsic width needed to lay out the paragraph.
    /// </summary>
    /// <value>The minimum width in logical pixels (width of the longest unbreakable word).</value>
    /// <remarks>
    /// This is the width required if the paragraph were laid out at its narrowest possible width,
    /// typically determined by the longest unbreakable word.
    /// </remarks>
    public float MinIntrinsicWidth
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerParagraph));
            }

            unsafe
            {
                return NativeMethods.ImpellerParagraphGetMinIntrinsicWidth(
                    (ImpellerParagraph_*)_handle.DangerousGetHandle());
            }
        }
    }

    /// <summary>
    /// Gets the maximum intrinsic width of the paragraph.
    /// </summary>
    /// <value>The maximum width in logical pixels (width if laid out as a single line).</value>
    /// <remarks>
    /// This is the width the paragraph would occupy if it were laid out as a single line
    /// without any wrapping.
    /// </remarks>
    public float MaxIntrinsicWidth
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerParagraph));
            }

            unsafe
            {
                return NativeMethods.ImpellerParagraphGetMaxIntrinsicWidth(
                    (ImpellerParagraph_*)_handle.DangerousGetHandle());
            }
        }
    }

    /// <summary>
    /// Gets the ideographic baseline position.
    /// </summary>
    /// <value>The ideographic baseline offset in logical pixels from the top.</value>
    /// <remarks>
    /// The ideographic baseline is used for CJK (Chinese, Japanese, Korean) characters.
    /// It typically aligns with the bottom of ideographic glyphs.
    /// </remarks>
    public float IdeographicBaseline
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerParagraph));
            }

            unsafe
            {
                return NativeMethods.ImpellerParagraphGetIdeographicBaseline(
                    (ImpellerParagraph_*)_handle.DangerousGetHandle());
            }
        }
    }

    /// <summary>
    /// Gets the alphabetic baseline position.
    /// </summary>
    /// <value>The alphabetic baseline offset in logical pixels from the top.</value>
    /// <remarks>
    /// The alphabetic baseline is used for Latin and similar scripts.
    /// It typically aligns with the bottom of most lowercase letters (excluding descenders).
    /// </remarks>
    public float AlphabeticBaseline
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerParagraph));
            }

            unsafe
            {
                return NativeMethods.ImpellerParagraphGetAlphabeticBaseline(
                    (ImpellerParagraph_*)_handle.DangerousGetHandle());
            }
        }
    }

    /// <summary>
    /// Gets the number of lines in the paragraph.
    /// </summary>
    /// <value>The line count.</value>
    public uint LineCount
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerParagraph));
            }

            unsafe
            {
                return NativeMethods.ImpellerParagraphGetLineCount(
                    (ImpellerParagraph_*)_handle.DangerousGetHandle());
            }
        }
    }

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native paragraph pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs.
    /// </para>
    /// </remarks>
    public IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Gets the word boundary at the specified UTF-8 code unit offset.
    /// </summary>
    /// <param name="offset">The UTF-8 code unit offset within the text.</param>
    /// <returns>
    /// A tuple containing the (start, end) UTF-8 code unit indices of the word at the offset.
    /// </returns>
    /// <exception cref="ObjectDisposedException">Thrown when the paragraph has been disposed.</exception>
    /// <remarks>
    /// Code unit indices are based on UTF-8 byte offsets, not C# UTF-16 char indices.
    /// </remarks>
    public (uint Start, uint End) GetWordBoundary(uint offset)
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraph));
        }

        unsafe
        {
            ImpellerRange range;
            NativeMethods.ImpellerParagraphGetWordBoundary(
                (ImpellerParagraph_*)_handle.DangerousGetHandle(),
                offset,
                &range);
            return ((uint)range.start, (uint)range.end);
        }
    }

    /// <summary>
    /// Gets detailed metrics for all lines in the paragraph.
    /// </summary>
    /// <returns>
    /// An array of <see cref="ImpellerLineMetrics"/> objects, one for each line.
    /// Each object must be disposed when no longer needed.
    /// </returns>
    /// <exception cref="ObjectDisposedException">Thrown when the paragraph has been disposed.</exception>
    /// <remarks>
    /// <para>
    /// Line metrics provide detailed information about each line including dimensions,
    /// baselines, and code unit ranges.
    /// </para>
    /// <para>
    /// The returned line metrics objects should be disposed to free native resources.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var lineMetrics = paragraph.GetLineMetrics();
    /// foreach (var line in lineMetrics)
    /// {
    ///     Console.WriteLine($"Line: {line.Width}x{line.Height}");
    ///     line.Dispose();
    /// }
    /// </code>
    /// </example>
    public ImpellerLineMetrics[] GetLineMetrics()
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraph));
        }

        unsafe
        {
            var metricsHandle = NativeMethods.ImpellerParagraphGetLineMetrics(
                (ImpellerParagraph_*)_handle.DangerousGetHandle());

            if (metricsHandle == null)
            {
                return Array.Empty<ImpellerLineMetrics>();
            }

            var count = LineCount;
            var result = new ImpellerLineMetrics[count];

            for (uint i = 0; i < count; i++)
            {
                // The native API returns a handle that needs to be retained
                NativeMethods.ImpellerLineMetricsRetain(metricsHandle);
                result[i] = new ImpellerLineMetrics(
                    new ImpellerLineMetricsHandle((nint)metricsHandle),
                    i);
            }

            // Release the initial handle
            NativeMethods.ImpellerLineMetricsRelease(metricsHandle);

            return result;
        }
    }

    /// <summary>
    /// Gets glyph information at the specified UTF-8 code unit index.
    /// </summary>
    /// <param name="index">The UTF-8 code unit index within the text.</param>
    /// <returns>
    /// An <see cref="ImpellerGlyphInfo"/> object for the grapheme cluster at the index,
    /// or <c>null</c> if the index is invalid. The object must be disposed when no longer needed.
    /// </returns>
    /// <exception cref="ObjectDisposedException">Thrown when the paragraph has been disposed.</exception>
    /// <remarks>
    /// Code unit indices are based on UTF-8 byte offsets, not C# UTF-16 char indices.
    /// </remarks>
    public ImpellerGlyphInfo? GetGlyphInfoAtCodeUnitIndex(uint index)
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraph));
        }

        unsafe
        {
            var glyphHandle = NativeMethods.ImpellerParagraphCreateGlyphInfoAtCodeUnitIndexNew(
                (ImpellerParagraph_*)_handle.DangerousGetHandle(),
                index);

            if (glyphHandle == null)
            {
                return null;
            }

            return new ImpellerGlyphInfo(new ImpellerGlyphInfoHandle((nint)glyphHandle));
        }
    }

    /// <summary>
    /// Gets glyph information at the specified paragraph-relative coordinates.
    /// </summary>
    /// <param name="x">The x-coordinate in paragraph-relative logical pixels.</param>
    /// <param name="y">The y-coordinate in paragraph-relative logical pixels.</param>
    /// <returns>
    /// An <see cref="ImpellerGlyphInfo"/> object for the grapheme cluster at the coordinates,
    /// or <c>null</c> if no glyph exists at that position. The object must be disposed when no longer needed.
    /// </returns>
    /// <exception cref="ObjectDisposedException">Thrown when the paragraph has been disposed.</exception>
    /// <remarks>
    /// <para>
    /// Coordinates are relative to the paragraph's origin, not screen coordinates.
    /// When drawing a paragraph with <c>DrawParagraph(paragraph, new Point(offsetX, offsetY))</c>,
    /// convert screen/mouse coordinates to paragraph-relative coordinates:
    /// </para>
    /// <code>
    /// double paragraphX = screenX - offsetX;
    /// double paragraphY = screenY - offsetY;
    /// var glyphInfo = paragraph.GetGlyphInfoAtCoordinates(paragraphX, paragraphY);
    /// if (glyphInfo != null)
    /// {
    ///     // Position cursor at glyph's left edge
    ///     var cursorX = glyphInfo.Bounds.X + offsetX;
    ///     var cursorY = glyphInfo.Bounds.Y + offsetY;
    /// }
    /// </code>
    /// <para>
    /// This method is useful for implementing cursor positioning, text selection, and hit testing
    /// in interactive text applications.
    /// </para>
    /// </remarks>
    public ImpellerGlyphInfo? GetGlyphInfoAtCoordinates(double x, double y)
    {
        if (_handle.IsClosed)
        {
            throw new ObjectDisposedException(nameof(ImpellerParagraph));
        }

        unsafe
        {
            var glyphHandle = NativeMethods.ImpellerParagraphCreateGlyphInfoAtParagraphCoordinatesNew(
                (ImpellerParagraph_*)_handle.DangerousGetHandle(),
                x,
                y);

            if (glyphHandle == null)
            {
                return null;
            }

            return new ImpellerGlyphInfo(new ImpellerGlyphInfoHandle((nint)glyphHandle));
        }
    }

    /// <summary>
    /// Disposes the paragraph and releases native resources.
    /// </summary>
    public void Dispose()
    {
        _handle.Dispose();
        GC.SuppressFinalize(this);
    }
}
