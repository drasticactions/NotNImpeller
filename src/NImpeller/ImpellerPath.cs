// <copyright file="ImpellerPath.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Represents an immutable vector path that can be drawn or used for clipping.
/// </summary>
/// <remarks>
/// <para>
/// An <see cref="ImpellerPath"/> is created by <see cref="ImpellerPathBuilder"/> and contains
/// a frozen sequence of path commands (lines, curves, shapes). Paths are immutable once created
/// and can be efficiently drawn multiple times or used for clipping operations.
/// </para>
/// <para>
/// Paths can be drawn with fill or stroke styles using <see cref="ImpellerDisplayListBuilder.DrawPath"/>,
/// or used to restrict rendering regions with <see cref="ImpellerDisplayListBuilder.ClipPath"/>.
/// </para>
/// <para>
/// The path implements <see cref="IDisposable"/> and should be disposed when no longer needed.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// // Create a simple triangle path
/// using var builder = ImpellerPathBuilder.Create();
/// builder.MoveTo(new Point(100, 50));
/// builder.LineTo(new Point(150, 150));
/// builder.LineTo(new Point(50, 150));
/// builder.Close();
///
/// using var path = builder.CreatePath(FillType.NonZero);
///
/// // Draw the path
/// using var paint = new ImpellerPaint();
/// paint.SetColor(Color.Blue);
/// displayListBuilder.DrawPath(path, paint);
///
/// // Get path bounds
/// var bounds = path.GetBounds();
/// Console.WriteLine($"Path bounds: {bounds.Width}x{bounds.Height}");
/// </code>
/// </example>
public sealed class ImpellerPath : IDisposable
{
    private readonly ImpellerPathHandle _handle;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerPath"/> class.
    /// </summary>
    /// <param name="handle">The native path handle.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="handle"/> is null.</exception>
    internal ImpellerPath(ImpellerPathHandle handle)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
    }

    /// <summary>
    /// Gets a value indicating whether the path handle is invalid.
    /// </summary>
    /// <value>
    /// <c>true</c> if the path is invalid; otherwise, <c>false</c>.
    /// </value>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the bounding rectangle of this path.
    /// </summary>
    /// <returns>
    /// A <see cref="Rect"/> that represents the smallest axis-aligned rectangle
    /// that completely contains all points in the path.
    /// </returns>
    /// <remarks>
    /// The bounding box is calculated from all path segments, including control points
    /// for curves. For stroked paths, the bounds do not account for stroke width.
    /// </remarks>
    public Rect GetBounds()
    {
        unsafe
        {
            ImpellerRect nativeBounds;
            NativeMethods.ImpellerPathGetBounds(
                (ImpellerPath_*)_handle.DangerousGetHandle(),
                &nativeBounds);

            return new Rect(
                nativeBounds.x,
                nativeBounds.y,
                nativeBounds.width,
                nativeBounds.height);
        }
    }

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native path pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs. Improper use can lead to memory corruption or crashes.
    /// </para>
    /// <para>
    /// The returned pointer is only valid while this <see cref="ImpellerPath"/> is alive and not disposed.
    /// Do not cache this pointer beyond the lifetime of the path.
    /// </para>
    /// </remarks>
    internal IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Releases all resources used by the <see cref="ImpellerPath"/>.
    /// </summary>
    /// <remarks>
    /// This method is safe to call multiple times. After the first call, subsequent calls have no effect.
    /// The underlying native resources will be released via the SafeHandle finalizer if Dispose is not called.
    /// </remarks>
    public void Dispose()
    {
        _handle.Dispose();
    }
}
