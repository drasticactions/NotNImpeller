// <copyright file="ImpellerGlyphInfo.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System;
using System.Runtime.InteropServices;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents information about a glyph at a specific position in a paragraph.
/// </summary>
/// <remarks>
/// <para>
/// Glyph info provides details about a grapheme cluster (a user-perceived character),
/// including its bounding box, code unit range, and text direction.
/// </para>
/// <para>
/// Instances are obtained from <see cref="ImpellerParagraph.GetGlyphInfoAtCodeUnitIndex"/>
/// and should be disposed when no longer needed.
/// </para>
/// </remarks>
public sealed class ImpellerGlyphInfo : IDisposable
{
    private readonly ImpellerGlyphInfoHandle _handle;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerGlyphInfo"/> class with the specified handle.
    /// </summary>
    /// <param name="handle">The native glyph info handle.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="handle"/> is null.</exception>
    internal ImpellerGlyphInfo(ImpellerGlyphInfoHandle handle)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
    }

    /// <summary>
    /// Gets a value indicating whether the glyph info handle is invalid.
    /// </summary>
    /// <value>
    /// <c>true</c> if the glyph info is invalid; otherwise, <c>false</c>.
    /// </value>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the UTF-8 code unit range of the grapheme cluster.
    /// </summary>
    /// <value>A tuple containing the (start, end) code unit indices.</value>
    /// <remarks>
    /// Code unit indices are based on UTF-8 byte offsets, not C# UTF-16 char indices.
    /// </remarks>
    public (nuint Start, nuint End) GraphemeClusterRange
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerGlyphInfo));
            }

            unsafe
            {
                var start = NativeMethods.ImpellerGlyphInfoGetGraphemeClusterCodeUnitRangeBegin(
                    (ImpellerGlyphInfo_*)_handle.DangerousGetHandle());
                var end = NativeMethods.ImpellerGlyphInfoGetGraphemeClusterCodeUnitRangeEnd(
                    (ImpellerGlyphInfo_*)_handle.DangerousGetHandle());
                return (start, end);
            }
        }
    }

    /// <summary>
    /// Gets the bounding rectangle of the grapheme cluster.
    /// </summary>
    /// <value>The bounding rectangle in logical pixels.</value>
    public Rect Bounds
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerGlyphInfo));
            }

            unsafe
            {
                ImpellerRect nativeRect;
                NativeMethods.ImpellerGlyphInfoGetGraphemeClusterBounds(
                    (ImpellerGlyphInfo_*)_handle.DangerousGetHandle(),
                    &nativeRect);
                return new Rect(
                    nativeRect.x,
                    nativeRect.y,
                    nativeRect.width,
                    nativeRect.height);
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether this glyph is part of an ellipsis.
    /// </summary>
    /// <value>
    /// <c>true</c> if the glyph is part of an ellipsis (truncation indicator); otherwise, <c>false</c>.
    /// </value>
    public bool IsEllipsis
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerGlyphInfo));
            }

            unsafe
            {
                return NativeMethods.ImpellerGlyphInfoIsEllipsis(
                    (ImpellerGlyphInfo_*)_handle.DangerousGetHandle());
            }
        }
    }

    /// <summary>
    /// Gets the text direction at this glyph position.
    /// </summary>
    /// <value>The text direction (LTR or RTL).</value>
    public TextDirection TextDirection
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerGlyphInfo));
            }

            unsafe
            {
                var direction = NativeMethods.ImpellerGlyphInfoGetTextDirection(
                    (ImpellerGlyphInfo_*)_handle.DangerousGetHandle());
                return (TextDirection)direction;
            }
        }
    }

    /// <summary>
    /// Disposes the glyph info and releases native resources.
    /// </summary>
    public void Dispose()
    {
        _handle.Dispose();
        GC.SuppressFinalize(this);
    }
}
