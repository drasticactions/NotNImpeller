using Impeller.Internal;

namespace Impeller;

/// <summary>
/// A builder for recording drawing commands into an immutable display list.
/// </summary>
/// <remarks>
/// <para>
/// An <see cref="ImpellerDisplayListBuilder"/> allows you to record a sequence of drawing
/// commands that can be played back later as an immutable <see cref="ImpellerDisplayList"/>.
/// </para>
/// <para>
/// The builder maintains a current transform and clip state that can be saved and restored
/// using <see cref="Save"/> and <see cref="Restore"/>.
/// </para>
/// <para>
/// After calling <see cref="CreateDisplayList"/>, the builder remains valid and can be
/// reused to create additional display lists.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// using var builder = ImpellerDisplayListBuilder.Create();
/// using var paint = new ImpellerPaint();
///
/// paint.SetColor(Color.Red);
/// builder.DrawRect(new Rect(0, 0, 100, 100), paint);
///
/// using var displayList = builder.CreateDisplayList();
/// </code>
/// </example>
public sealed class ImpellerDisplayListBuilder : IDisposable
{
    private readonly ImpellerDisplayListBuilderHandle _handle;

    private ImpellerDisplayListBuilder(ImpellerDisplayListBuilderHandle handle)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
    }

    /// <summary>
    /// Creates a new display list builder.
    /// </summary>
    /// <param name="cullRect">
    /// Optional cull rectangle. Drawing commands outside this rectangle may be culled
    /// for performance. If null, no culling is performed.
    /// </param>
    /// <returns>A new <see cref="ImpellerDisplayListBuilder"/> instance.</returns>
    public static ImpellerDisplayListBuilder Create(Rect? cullRect = null)
    {
        unsafe
        {
            ImpellerRect* nativeCullRect = null;
            ImpellerRect cullRectValue = default;

            if (cullRect.HasValue)
            {
                cullRectValue = new ImpellerRect
                {
                    x = cullRect.Value.X,
                    y = cullRect.Value.Y,
                    width = cullRect.Value.Width,
                    height = cullRect.Value.Height,
                };
                nativeCullRect = &cullRectValue;
            }

            ImpellerDisplayListBuilder_* nativeHandle =
                NativeMethods.ImpellerDisplayListBuilderNew(nativeCullRect);

            var handle = new ImpellerDisplayListBuilderHandle((nint)nativeHandle);
            return new ImpellerDisplayListBuilder(handle);
        }
    }

    /// <summary>
    /// Creates an immutable display list from the recorded commands.
    /// </summary>
    /// <returns>A new <see cref="ImpellerDisplayList"/> containing the recorded commands.</returns>
    /// <remarks>
    /// The builder remains valid after this call and can continue recording commands
    /// for additional display lists.
    /// </remarks>
    public ImpellerDisplayList CreateDisplayList()
    {
        unsafe
        {
            ImpellerDisplayList_* nativeHandle = NativeMethods.ImpellerDisplayListBuilderCreateDisplayListNew(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle());

            var handle = new ImpellerDisplayListHandle((nint)nativeHandle);
            return new ImpellerDisplayList(handle);
        }
    }

    /// <summary>
    /// Fills the entire canvas with the specified paint.
    /// </summary>
    /// <param name="paint">The paint to use for filling.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="paint"/> is null.</exception>
    /// <remarks>
    /// This is useful for clearing the canvas with a solid color before drawing other content.
    /// </remarks>
    public void DrawPaint(ImpellerPaint paint)
    {
        ArgumentNullException.ThrowIfNull(paint);

        unsafe
        {
            NativeMethods.ImpellerDisplayListBuilderDrawPaint(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                (ImpellerPaint_*)paint.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Draws a rectangle.
    /// </summary>
    /// <param name="rect">The rectangle to draw.</param>
    /// <param name="paint">The paint to use for filling or stroking.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="paint"/> is null.</exception>
    public void DrawRect(Rect rect, ImpellerPaint paint)
    {
        ArgumentNullException.ThrowIfNull(paint);

        unsafe
        {
            ImpellerRect nativeRect = new()
            {
                x = rect.X,
                y = rect.Y,
                width = rect.Width,
                height = rect.Height,
            };

            NativeMethods.ImpellerDisplayListBuilderDrawRect(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                &nativeRect,
                (ImpellerPaint_*)paint.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Draws an oval inscribed in the specified bounding rectangle.
    /// </summary>
    /// <param name="bounds">The bounding rectangle for the oval.</param>
    /// <param name="paint">The paint to use for filling or stroking.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="paint"/> is null.</exception>
    public void DrawOval(Rect bounds, ImpellerPaint paint)
    {
        ArgumentNullException.ThrowIfNull(paint);

        unsafe
        {
            ImpellerRect nativeBounds = new()
            {
                x = bounds.X,
                y = bounds.Y,
                width = bounds.Width,
                height = bounds.Height,
            };

            NativeMethods.ImpellerDisplayListBuilderDrawOval(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                &nativeBounds,
                (ImpellerPaint_*)paint.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Saves the current transform and clip state.
    /// </summary>
    /// <remarks>
    /// The state can be restored later using <see cref="Restore"/>.
    /// Save and Restore calls must be balanced.
    /// </remarks>
    public void Save()
    {
        unsafe
        {
            NativeMethods.ImpellerDisplayListBuilderSave(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Restores the transform and clip state to the most recent <see cref="Save"/>.
    /// </summary>
    /// <remarks>
    /// Save and Restore calls must be balanced.
    /// </remarks>
    public void Restore()
    {
        unsafe
        {
            NativeMethods.ImpellerDisplayListBuilderRestore(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Gets the current save stack depth.
    /// </summary>
    /// <returns>The current save count (minimum 1 for initial state).</returns>
    public uint GetSaveCount()
    {
        unsafe
        {
            return NativeMethods.ImpellerDisplayListBuilderGetSaveCount(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Restores the save stack to a specific count.
    /// </summary>
    /// <param name="count">The save count to restore to (must be >= 1).</param>
    public void RestoreToCount(uint count)
    {
        if (count < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Count must be at least 1");
        }

        unsafe
        {
            NativeMethods.ImpellerDisplayListBuilderRestoreToCount(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                count);
        }
    }

    /// <summary>
    /// Translates the current transform by the specified offset.
    /// </summary>
    /// <param name="dx">The horizontal translation.</param>
    /// <param name="dy">The vertical translation.</param>
    /// <remarks>
    /// This affects all subsequent drawing operations until the state is restored.
    /// </remarks>
    public void Translate(float dx, float dy)
    {
        unsafe
        {
            NativeMethods.ImpellerDisplayListBuilderTranslate(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                dx,
                dy);
        }
    }

    /// <summary>
    /// Scales the current transform by the specified factors.
    /// </summary>
    /// <param name="sx">The horizontal scale factor.</param>
    /// <param name="sy">The vertical scale factor.</param>
    /// <remarks>
    /// This affects all subsequent drawing operations until the state is restored.
    /// </remarks>
    public void Scale(float sx, float sy)
    {
        unsafe
        {
            NativeMethods.ImpellerDisplayListBuilderScale(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                sx,
                sy);
        }
    }

    /// <summary>
    /// Rotates the current transform by the specified angle.
    /// </summary>
    /// <param name="degrees">The rotation angle in degrees (clockwise).</param>
    /// <remarks>
    /// This affects all subsequent drawing operations until the state is restored.
    /// </remarks>
    public void Rotate(float degrees)
    {
        unsafe
        {
            NativeMethods.ImpellerDisplayListBuilderRotate(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                degrees);
        }
    }

    /// <summary>
    /// Resets the transformation on top of the transformation stack to identity.
    /// </summary>
    public void ResetTransform()
    {
        unsafe
        {
            NativeMethods.ImpellerDisplayListBuilderResetTransform(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Clips subsequent drawing operations to the specified rectangle.
    /// </summary>
    /// <param name="rect">The clipping rectangle.</param>
    /// <remarks>
    /// Drawing operations outside this rectangle will be clipped.
    /// The clip is affected by the current transform.
    /// </remarks>
    public void ClipRect(Rect rect)
    {
        unsafe
        {
            ImpellerRect nativeRect = new()
            {
                x = rect.X,
                y = rect.Y,
                width = rect.Width,
                height = rect.Height,
            };

            // ClipOp: 0 = Intersect (default)
            NativeMethods.ImpellerDisplayListBuilderClipRect(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                &nativeRect,
                0);
        }
    }

    /// <summary>
    /// Clips subsequent drawing operations to an oval inscribed in the specified bounding rectangle.
    /// </summary>
    /// <param name="bounds">The bounding rectangle for the oval clip.</param>
    /// <remarks>
    /// Drawing operations outside this oval will be clipped.
    /// The clip is affected by the current transform.
    /// </remarks>
    public void ClipOval(Rect bounds)
    {
        unsafe
        {
            ImpellerRect nativeBounds = new()
            {
                x = bounds.X,
                y = bounds.Y,
                width = bounds.Width,
                height = bounds.Height,
            };

            // ClipOp: 0 = Intersect (default)
            NativeMethods.ImpellerDisplayListBuilderClipOval(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                &nativeBounds,
                0);
        }
    }

    /// <summary>
    /// Releases all resources used by the <see cref="ImpellerDisplayListBuilder"/>.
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
