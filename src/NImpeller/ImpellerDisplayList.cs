namespace Impeller;

/// <summary>
/// Represents an immutable recorded list of drawing commands.
/// </summary>
/// <remarks>
/// <para>
/// An <see cref="ImpellerDisplayList"/> contains recorded drawing commands that can be
/// replayed multiple times. Display lists are created by <see cref="ImpellerDisplayListBuilder"/>.
/// </para>
/// <para>
/// Display lists are immutable once created and can be efficiently drawn to surfaces.
/// </para>
/// <para>
/// The display list implements <see cref="IDisposable"/> and should be disposed when no longer needed.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// using var builder = ImpellerDisplayListBuilder.Create();
/// using var paint = new ImpellerPaint();
/// paint.SetColor(Color.Red);
/// builder.DrawRect(new Rect(0, 0, 100, 100), paint);
///
/// using var displayList = builder.CreateDisplayList();
/// surface.Draw(displayList);
/// </code>
/// </example>
public sealed class ImpellerDisplayList : IDisposable
{
    private readonly ImpellerDisplayListHandle _handle;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImpellerDisplayList"/> class.
    /// </summary>
    /// <param name="handle">The native display list handle.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="handle"/> is null.</exception>
    internal ImpellerDisplayList(ImpellerDisplayListHandle handle)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
    }

    /// <summary>
    /// Gets a value indicating whether the display list handle is invalid.
    /// </summary>
    /// <value>
    /// <c>true</c> if the display list is invalid; otherwise, <c>false</c>.
    /// </value>
    public bool IsInvalid => _handle.IsInvalid;

    /// <summary>
    /// Gets the native handle pointer for advanced interop scenarios.
    /// </summary>
    /// <returns>The native display list pointer as an <see cref="IntPtr"/>.</returns>
    /// <remarks>
    /// <para>
    /// <strong>WARNING:</strong> This method exposes the raw native pointer and should only be used
    /// when interfacing with other native APIs. Improper use can lead to memory corruption or crashes.
    /// </para>
    /// <para>
    /// The returned pointer is only valid while this <see cref="ImpellerDisplayList"/> is alive and not disposed.
    /// Do not cache this pointer beyond the lifetime of the display list.
    /// </para>
    /// </remarks>
    public IntPtr DangerousGetHandle() => _handle.DangerousGetHandle();

    /// <summary>
    /// Releases all resources used by the <see cref="ImpellerDisplayList"/>.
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
