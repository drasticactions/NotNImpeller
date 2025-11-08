// <copyright file="ImpellerLineMetrics.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using System;
using System.Runtime.InteropServices;
using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents detailed metrics for a single line in a paragraph.
/// </summary>
/// <remarks>
/// <para>
/// Line metrics provide information about line dimensions, baselines, and the range of
/// text (in UTF-8 code units) that the line contains.
/// </para>
/// <para>
/// Instances are obtained from <see cref="ImpellerParagraph.GetLineMetrics"/> and should
/// be disposed when no longer needed.
/// </para>
/// </remarks>
public sealed class ImpellerLineMetrics : IDisposable
{
    private readonly ImpellerLineMetricsHandle _handle;
    private readonly uint _lineIndex;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerLineMetrics"/> class with the specified handle.
    /// </summary>
    /// <param name="handle">The native line metrics handle.</param>
    /// <param name="lineIndex">The zero-based index of this line in the paragraph.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="handle"/> is null.</exception>
    internal ImpellerLineMetrics(ImpellerLineMetricsHandle handle, uint lineIndex)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
        _lineIndex = lineIndex;
    }

    /// <summary>
    /// Gets a value indicating whether the line metrics handle is invalid.
    /// </summary>
    /// <value>
    /// <c>true</c> if the metrics are invalid; otherwise, <c>false</c>.
    /// </value>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the unscaled ascent of the line.
    /// </summary>
    /// <value>The unscaled ascent in logical pixels.</value>
    public double UnscaledAscent
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerLineMetrics));
            }

            unsafe
            {
                return NativeMethods.ImpellerLineMetricsGetUnscaledAscent(
                    (ImpellerLineMetrics_*)_handle.DangerousGetHandle(),
                    _lineIndex);
            }
        }
    }

    /// <summary>
    /// Gets the ascent of the line (distance from baseline to top).
    /// </summary>
    /// <value>The ascent in logical pixels.</value>
    public double Ascent
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerLineMetrics));
            }

            unsafe
            {
                return NativeMethods.ImpellerLineMetricsGetAscent(
                    (ImpellerLineMetrics_*)_handle.DangerousGetHandle(),
                    _lineIndex);
            }
        }
    }

    /// <summary>
    /// Gets the descent of the line (distance from baseline to bottom).
    /// </summary>
    /// <value>The descent in logical pixels.</value>
    public double Descent
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerLineMetrics));
            }

            unsafe
            {
                return NativeMethods.ImpellerLineMetricsGetDescent(
                    (ImpellerLineMetrics_*)_handle.DangerousGetHandle(),
                    _lineIndex);
            }
        }
    }

    /// <summary>
    /// Gets the baseline offset of the line.
    /// </summary>
    /// <value>The baseline offset in logical pixels from the top of the paragraph.</value>
    public double Baseline
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerLineMetrics));
            }

            unsafe
            {
                return NativeMethods.ImpellerLineMetricsGetBaseline(
                    (ImpellerLineMetrics_*)_handle.DangerousGetHandle(),
                    _lineIndex);
            }
        }
    }

    /// <summary>
    /// Gets the width of the line.
    /// </summary>
    /// <value>The width in logical pixels.</value>
    public double Width
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerLineMetrics));
            }

            unsafe
            {
                return NativeMethods.ImpellerLineMetricsGetWidth(
                    (ImpellerLineMetrics_*)_handle.DangerousGetHandle(),
                    _lineIndex);
            }
        }
    }

    /// <summary>
    /// Gets the height of the line.
    /// </summary>
    /// <value>The height in logical pixels.</value>
    public double Height
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerLineMetrics));
            }

            unsafe
            {
                return NativeMethods.ImpellerLineMetricsGetHeight(
                    (ImpellerLineMetrics_*)_handle.DangerousGetHandle(),
                    _lineIndex);
            }
        }
    }

    /// <summary>
    /// Gets the horizontal offset of the line.
    /// </summary>
    /// <value>The left offset in logical pixels.</value>
    public double Left
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerLineMetrics));
            }

            unsafe
            {
                return NativeMethods.ImpellerLineMetricsGetLeft(
                    (ImpellerLineMetrics_*)_handle.DangerousGetHandle(),
                    _lineIndex);
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether the line ends with a hard line break.
    /// </summary>
    /// <value>
    /// <c>true</c> if the line ends with a hard break (newline character); otherwise, <c>false</c>.
    /// </value>
    public bool IsHardbreak
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerLineMetrics));
            }

            unsafe
            {
                return NativeMethods.ImpellerLineMetricsIsHardbreak(
                    (ImpellerLineMetrics_*)_handle.DangerousGetHandle(),
                    _lineIndex);
            }
        }
    }

    /// <summary>
    /// Gets the starting UTF-8 code unit index of the line.
    /// </summary>
    /// <value>The start index.</value>
    public nuint StartIndex
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerLineMetrics));
            }

            unsafe
            {
                return NativeMethods.ImpellerLineMetricsGetCodeUnitStartIndex(
                    (ImpellerLineMetrics_*)_handle.DangerousGetHandle(),
                    _lineIndex);
            }
        }
    }

    /// <summary>
    /// Gets the ending UTF-8 code unit index of the line.
    /// </summary>
    /// <value>The end index.</value>
    public nuint EndIndex
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerLineMetrics));
            }

            unsafe
            {
                return NativeMethods.ImpellerLineMetricsGetCodeUnitEndIndex(
                    (ImpellerLineMetrics_*)_handle.DangerousGetHandle(),
                    _lineIndex);
            }
        }
    }

    /// <summary>
    /// Gets the ending UTF-8 code unit index excluding trailing whitespace.
    /// </summary>
    /// <value>The end index excluding whitespace.</value>
    public nuint EndIndexExcludingWhitespace
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerLineMetrics));
            }

            unsafe
            {
                return NativeMethods.ImpellerLineMetricsGetCodeUnitEndIndexExcludingWhitespace(
                    (ImpellerLineMetrics_*)_handle.DangerousGetHandle(),
                    _lineIndex);
            }
        }
    }

    /// <summary>
    /// Gets the ending UTF-8 code unit index including the newline character if present.
    /// </summary>
    /// <value>The end index including newline.</value>
    public nuint EndIndexIncludingNewline
    {
        get
        {
            if (_handle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(ImpellerLineMetrics));
            }

            unsafe
            {
                return NativeMethods.ImpellerLineMetricsGetCodeUnitEndIndexIncludingNewline(
                    (ImpellerLineMetrics_*)_handle.DangerousGetHandle(),
                    _lineIndex);
            }
        }
    }

    /// <summary>
    /// Disposes the line metrics and releases native resources.
    /// </summary>
    public void Dispose()
    {
        _handle.Dispose();
        GC.SuppressFinalize(this);
    }
}
