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
    /// Draws a line from one point to another.
    /// </summary>
    /// <param name="from">The starting point.</param>
    /// <param name="to">The ending point.</param>
    /// <param name="paint">The paint to use for stroking.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="paint"/> is null.</exception>
    public void DrawLine(Point from, Point to, ImpellerPaint paint)
    {
        ArgumentNullException.ThrowIfNull(paint);

        unsafe
        {
            ImpellerPoint nativeFrom = new() { x = from.X, y = from.Y };
            ImpellerPoint nativeTo = new() { x = to.X, y = to.Y };

            NativeMethods.ImpellerDisplayListBuilderDrawLine(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                &nativeFrom,
                &nativeTo,
                (ImpellerPaint_*)paint.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Draws a line with a dash pattern.
    /// </summary>
    /// <param name="from">The starting point of the line.</param>
    /// <param name="to">The ending point of the line.</param>
    /// <param name="onLength">The length of each dash segment.</param>
    /// <param name="offLength">The length of each gap between dashes.</param>
    /// <param name="paint">The paint to use for drawing.</param>
    public void DrawDashedLine(Point from, Point to, float onLength, float offLength, ImpellerPaint paint)
    {
        ArgumentNullException.ThrowIfNull(paint);

        if (onLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(onLength), "On length must be positive");
        }

        if (offLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(offLength), "Off length must be positive");
        }

        unsafe
        {
            ImpellerPoint nativeFrom = new() { x = from.X, y = from.Y };
            ImpellerPoint nativeTo = new() { x = to.X, y = to.Y };

            NativeMethods.ImpellerDisplayListBuilderDrawDashedLine(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                &nativeFrom,
                &nativeTo,
                onLength,
                offLength,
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
    /// Draws a rectangle with rounded corners.
    /// </summary>
    /// <param name="rect">The rectangle bounds.</param>
    /// <param name="radii">The corner radii.</param>
    /// <param name="paint">The paint to use for drawing.</param>
    public void DrawRoundedRect(Rect rect, RoundingRadii radii, ImpellerPaint paint)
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

            // Native struct has different field order: top_left, bottom_left, top_right, bottom_right
            ImpellerRoundingRadii nativeRadii = new()
            {
                top_left = new ImpellerPoint { x = radii.TopLeft.X, y = radii.TopLeft.Y },
                bottom_left = new ImpellerPoint { x = radii.BottomLeft.X, y = radii.BottomLeft.Y },
                top_right = new ImpellerPoint { x = radii.TopRight.X, y = radii.TopRight.Y },
                bottom_right = new ImpellerPoint { x = radii.BottomRight.X, y = radii.BottomRight.Y },
            };

            NativeMethods.ImpellerDisplayListBuilderDrawRoundedRect(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                &nativeRect,
                &nativeRadii,
                (ImpellerPaint_*)paint.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Draws the difference between two rounded rectangles (creates a donut or frame shape).
    /// </summary>
    /// <param name="outerRect">The outer rectangle bounds.</param>
    /// <param name="outerRadii">The outer corner radii.</param>
    /// <param name="innerRect">The inner rectangle bounds.</param>
    /// <param name="innerRadii">The inner corner radii.</param>
    /// <param name="paint">The paint to use for drawing.</param>
    public void DrawRoundedRectDifference(Rect outerRect, RoundingRadii outerRadii, Rect innerRect, RoundingRadii innerRadii, ImpellerPaint paint)
    {
        ArgumentNullException.ThrowIfNull(paint);

        unsafe
        {
            ImpellerRect nativeOuterRect = new()
            {
                x = outerRect.X,
                y = outerRect.Y,
                width = outerRect.Width,
                height = outerRect.Height,
            };

            ImpellerRoundingRadii nativeOuterRadii = new()
            {
                top_left = new ImpellerPoint { x = outerRadii.TopLeft.X, y = outerRadii.TopLeft.Y },
                bottom_left = new ImpellerPoint { x = outerRadii.BottomLeft.X, y = outerRadii.BottomLeft.Y },
                top_right = new ImpellerPoint { x = outerRadii.TopRight.X, y = outerRadii.TopRight.Y },
                bottom_right = new ImpellerPoint { x = outerRadii.BottomRight.X, y = outerRadii.BottomRight.Y },
            };

            ImpellerRect nativeInnerRect = new()
            {
                x = innerRect.X,
                y = innerRect.Y,
                width = innerRect.Width,
                height = innerRect.Height,
            };

            ImpellerRoundingRadii nativeInnerRadii = new()
            {
                top_left = new ImpellerPoint { x = innerRadii.TopLeft.X, y = innerRadii.TopLeft.Y },
                bottom_left = new ImpellerPoint { x = innerRadii.BottomLeft.X, y = innerRadii.BottomLeft.Y },
                top_right = new ImpellerPoint { x = innerRadii.TopRight.X, y = innerRadii.TopRight.Y },
                bottom_right = new ImpellerPoint { x = innerRadii.BottomRight.X, y = innerRadii.BottomRight.Y },
            };

            NativeMethods.ImpellerDisplayListBuilderDrawRoundedRectDifference(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                &nativeOuterRect,
                &nativeOuterRadii,
                &nativeInnerRect,
                &nativeInnerRadii,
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
    /// Saves a new layer with optional bounds, paint effects, and backdrop filters.
    /// </summary>
    /// <param name="bounds">The bounds of the layer.</param>
    /// <param name="paint">Optional paint to apply to the layer (can be null).</param>
    /// <param name="backdrop">Optional backdrop image filter (can be null).</param>
    public void SaveLayer(Rect bounds, ImpellerPaint? paint, ImpellerImageFilter? backdrop)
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

            NativeMethods.ImpellerDisplayListBuilderSaveLayer(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                &nativeBounds,
                paint != null ? (ImpellerPaint_*)paint.DangerousGetHandle() : null,
                backdrop != null ? (ImpellerImageFilter_*)backdrop.DangerousGetHandle() : null);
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
    /// Appends the provided transformation matrix to the transformation already on the save stack.
    /// </summary>
    /// <param name="matrix">The transformation matrix to append.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="matrix"/> is null.</exception>
    public void Transform(Matrix matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        unsafe
        {
            fixed (float* matrixPtr = matrix.M)
            {
                NativeMethods.ImpellerDisplayListBuilderTransform(
                    (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                    (ImpellerMatrix*)matrixPtr);
            }
        }
    }

    /// <summary>
    /// Clears the transformation on top of the save stack and replaces it with a new value.
    /// </summary>
    /// <param name="matrix">The new transformation matrix.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="matrix"/> is null.</exception>
    public void SetTransform(Matrix matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        unsafe
        {
            fixed (float* matrixPtr = matrix.M)
            {
                NativeMethods.ImpellerDisplayListBuilderSetTransform(
                    (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                    (ImpellerMatrix*)matrixPtr);
            }
        }
    }

    /// <summary>
    /// Gets the transformation currently built up on the top of the save stack.
    /// </summary>
    /// <returns>The current transformation matrix.</returns>
    public Matrix GetTransform()
    {
        var matrixArray = new float[16];

        unsafe
        {
            fixed (float* matrixPtr = matrixArray)
            {
                NativeMethods.ImpellerDisplayListBuilderGetTransform(
                    (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                    (ImpellerMatrix*)matrixPtr);
            }
        }

        return new Matrix(matrixArray);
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
    /// Draws a path with the specified paint.
    /// </summary>
    /// <param name="path">The path to draw.</param>
    /// <param name="paint">The paint to use for filling or stroking.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="path"/> or <paramref name="paint"/> is null.</exception>
    /// <remarks>
    /// <para>
    /// The path can be filled or stroked depending on the paint's draw style.
    /// Use <see cref="ImpellerPaint.SetDrawStyle"/> to control fill vs. stroke rendering.
    /// </para>
    /// <para>
    /// Paths are created using <see cref="ImpellerPathBuilder"/> and can contain lines,
    /// curves, and complex shapes.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// using var pathBuilder = ImpellerPathBuilder.Create();
    /// pathBuilder.MoveTo(new Point(100, 50));
    /// pathBuilder.LineTo(new Point(150, 150));
    /// pathBuilder.LineTo(new Point(50, 150));
    /// pathBuilder.Close();
    /// using var path = pathBuilder.CreatePath();
    ///
    /// using var paint = new ImpellerPaint();
    /// paint.SetColor(Color.Blue);
    /// paint.SetDrawStyle(DrawStyle.Fill);
    /// builder.DrawPath(path, paint);
    /// </code>
    /// </example>
    public void DrawPath(ImpellerPath path, ImpellerPaint paint)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(paint);

        unsafe
        {
            NativeMethods.ImpellerDisplayListBuilderDrawPath(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                (ImpellerPath_*)path.DangerousGetHandle(),
                (ImpellerPaint_*)paint.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Clips subsequent drawing operations to the specified path.
    /// </summary>
    /// <param name="path">The path to use for clipping.</param>
    /// <param name="clipOp">The clipping operation to perform. Defaults to <see cref="ClipOp.Intersect"/>.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="path"/> is null.</exception>
    /// <remarks>
    /// <para>
    /// Drawing operations outside the path (or inside, depending on <paramref name="clipOp"/>) will be clipped.
    /// The clip is affected by the current transform and respects the path's fill rule.
    /// </para>
    /// <para>
    /// Use <see cref="ClipOp.Intersect"/> to restrict rendering to the path's interior.
    /// Use <see cref="ClipOp.Difference"/> to exclude the path's interior from rendering.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Create a circular clip
    /// using var pathBuilder = ImpellerPathBuilder.Create();
    /// pathBuilder.AddOval(new Rect(0, 0, 200, 200));
    /// using var clipPath = pathBuilder.CreatePath();
    ///
    /// builder.Save();
    /// builder.ClipPath(clipPath, ClipOp.Intersect);
    /// // Draw content that will be clipped to the circle
    /// builder.DrawRect(new Rect(0, 0, 300, 300), paint);
    /// builder.Restore();
    /// </code>
    /// </example>
    public void ClipPath(ImpellerPath path, ClipOp clipOp = ClipOp.Intersect)
    {
        ArgumentNullException.ThrowIfNull(path);

        unsafe
        {
            NativeMethods.ImpellerDisplayListBuilderClipPath(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                (ImpellerPath_*)path.DangerousGetHandle(),
                (uint)clipOp);
        }
    }

    /// <summary>
    /// Clips the rendering region to a rounded rectangle.
    /// </summary>
    /// <param name="rect">The rectangle bounds.</param>
    /// <param name="radii">The corner radii.</param>
    /// <param name="op">The clip operation (default is Intersect).</param>
    public void ClipRoundedRect(Rect rect, RoundingRadii radii, ClipOp op)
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

            // Native struct has different field order: top_left, bottom_left, top_right, bottom_right
            ImpellerRoundingRadii nativeRadii = new()
            {
                top_left = new ImpellerPoint { x = radii.TopLeft.X, y = radii.TopLeft.Y },
                bottom_left = new ImpellerPoint { x = radii.BottomLeft.X, y = radii.BottomLeft.Y },
                top_right = new ImpellerPoint { x = radii.TopRight.X, y = radii.TopRight.Y },
                bottom_right = new ImpellerPoint { x = radii.BottomRight.X, y = radii.BottomRight.Y },
            };

            NativeMethods.ImpellerDisplayListBuilderClipRoundedRect(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                &nativeRect,
                &nativeRadii,
                (uint)op);
        }
    }

    /// <summary>
    /// Draws a texture at the specified position.
    /// </summary>
    /// <param name="texture">The texture to draw. Must not be null or invalid.</param>
    /// <param name="point">The position where the texture should be drawn (top-left corner).</param>
    /// <param name="sampling">The sampling mode for texture filtering.</param>
    /// <param name="paint">The paint configuration for blending and alpha. Must not be null or invalid.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="texture"/> or <paramref name="paint"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="texture"/> or <paramref name="paint"/> is invalid.</exception>
    /// <remarks>
    /// <para>
    /// The texture is drawn at its native size with the top-left corner at the specified point.
    /// The current transform matrix applies to the drawing position.
    /// </para>
    /// <para>
    /// <b>Sampling Modes:</b>
    /// </para>
    /// <list type="bullet">
    /// <item><see cref="TextureSampling.NearestNeighbor"/> - Sharp, pixelated appearance. Best for pixel art.</item>
    /// <item><see cref="TextureSampling.Linear"/> - Smooth, filtered appearance. Best for photographic images.</item>
    /// </list>
    /// </remarks>
    /// <example>
    /// Draw a texture at position (100, 50) with linear filtering:
    /// <code>
    /// using var texture = ImpellerTexture.CreateWithContents(
    ///     context, descriptor, pixels);
    /// using var paint = new ImpellerPaint();
    ///
    /// builder.DrawTexture(texture, new Point(100, 50),
    ///     TextureSampling.Linear, paint);
    /// </code>
    /// </example>
    public void DrawTexture(
        ImpellerTexture texture,
        Point point,
        TextureSampling sampling,
        ImpellerPaint paint)
    {
        ArgumentNullException.ThrowIfNull(texture);
        ArgumentNullException.ThrowIfNull(paint);

        if (texture.IsInvalid)
            throw new ArgumentException("Texture is invalid", nameof(texture));

        unsafe
        {
            var nativePoint = new ImpellerPoint
            {
                x = point.X,
                y = point.Y
            };

            NativeMethods.ImpellerDisplayListBuilderDrawTexture(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                (ImpellerTexture_*)texture.DangerousGetHandle(),
                &nativePoint,
                (uint)sampling,
                (ImpellerPaint_*)paint.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Draws a rectangular region of a texture to a destination rectangle with optional scaling and cropping.
    /// </summary>
    /// <param name="texture">The texture to draw. Must not be null or invalid.</param>
    /// <param name="source">The source rectangle within the texture (in texture pixel coordinates). Specifies which region of the texture to draw.</param>
    /// <param name="destination">The destination rectangle on the canvas. The source region will be scaled to fit this rectangle.</param>
    /// <param name="sampling">The sampling mode for texture filtering when scaling.</param>
    /// <param name="paint">The paint configuration for blending and alpha. Must not be null or invalid.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="texture"/> or <paramref name="paint"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="texture"/> or <paramref name="paint"/> is invalid.</exception>
    /// <remarks>
    /// <para>
    /// This method allows precise control over both the source region (what part of the texture to draw)
    /// and the destination region (where and how large to draw it). The source region is scaled to fit
    /// the destination rectangle, enabling both cropping and scaling operations.
    /// </para>
    /// <para>
    /// The current transform matrix applies to the destination rectangle coordinates.
    /// </para>
    /// <para>
    /// <b>Sampling Mode Choice:</b>
    /// </para>
    /// <list type="bullet">
    /// <item><see cref="TextureSampling.NearestNeighbor"/> - Preserves sharp edges during scaling. Best for pixel art and UI.</item>
    /// <item><see cref="TextureSampling.Linear"/> - Smooths edges during scaling. Best for photographic images.</item>
    /// </list>
    /// </remarks>
    /// <example>
    /// Draw the top-left quarter of a 256×256 texture, scaled to 512×512:
    /// <code>
    /// using var texture = ImpellerTexture.CreateWithContents(
    ///     context, descriptor, pixels);
    /// using var paint = new ImpellerPaint();
    ///
    /// // Draw top-left 128×128 region, scaled to 512×512
    /// builder.DrawTextureRect(
    ///     texture,
    ///     source: new Rect(0, 0, 128, 128),
    ///     destination: new Rect(50, 50, 512, 512),
    ///     TextureSampling.Linear,
    ///     paint);
    /// </code>
    /// </example>
    public void DrawTextureRect(
        ImpellerTexture texture,
        Rect source,
        Rect destination,
        TextureSampling sampling,
        ImpellerPaint paint)
    {
        ArgumentNullException.ThrowIfNull(texture);
        ArgumentNullException.ThrowIfNull(paint);

        if (texture.IsInvalid)
            throw new ArgumentException("Texture is invalid", nameof(texture));

        unsafe
        {
            var nativeSource = new ImpellerRect
            {
                x = source.X,
                y = source.Y,
                width = source.Width,
                height = source.Height
            };

            var nativeDest = new ImpellerRect
            {
                x = destination.X,
                y = destination.Y,
                width = destination.Width,
                height = destination.Height
            };

            NativeMethods.ImpellerDisplayListBuilderDrawTextureRect(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                (ImpellerTexture_*)texture.DangerousGetHandle(),
                &nativeSource,
                &nativeDest,
                (uint)sampling,
                (ImpellerPaint_*)paint.DangerousGetHandle());
        }
    }

    /// <summary>
    /// Draws a paragraph at the specified offset.
    /// </summary>
    /// <param name="paragraph">The paragraph to draw.</param>
    /// <param name="offset">The offset at which to draw the paragraph's top-left corner.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="paragraph"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="paragraph"/> is invalid.</exception>
    /// <remarks>
    /// <para>
    /// The paragraph is drawn with its top-left corner at the specified offset position.
    /// The current transform and clip state are applied to the paragraph.
    /// </para>
    /// <para>
    /// The paragraph must have been created by calling <see cref="ImpellerParagraphBuilder.Build"/>.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Create and build a paragraph
    /// using var builder = ImpellerParagraphBuilder.Create(typographyContext);
    /// using var style = ImpellerParagraphStyle.Create();
    /// using var paint = new ImpellerPaint();
    ///
    /// paint.SetColor(Color.Black);
    /// style.SetForeground(paint);
    /// style.SetFontSize(16);
    ///
    /// builder.PushStyle(style);
    /// builder.AddText("Hello, World!");
    /// using var paragraph = builder.Build(maxWidth: 400);
    ///
    /// // Draw the paragraph
    /// displayListBuilder.DrawParagraph(paragraph, new Point(10, 10));
    /// </code>
    /// </example>
    public void DrawParagraph(ImpellerParagraph paragraph, Point offset)
    {
        ArgumentNullException.ThrowIfNull(paragraph);

        if (paragraph.IsInvalid)
        {
            throw new ArgumentException("Paragraph is invalid", nameof(paragraph));
        }

        unsafe
        {
            var nativeOffset = new ImpellerPoint
            {
                x = offset.X,
                y = offset.Y
            };

            NativeMethods.ImpellerDisplayListBuilderDrawParagraph(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                (ImpellerParagraph_*)paragraph.DangerousGetHandle(),
                &nativeOffset);
        }
    }

    /// <summary>
    /// Draws another display list into this builder with the specified opacity.
    /// </summary>
    /// <param name="displayList">The display list to embed.</param>
    /// <param name="opacity">The opacity to apply (0.0 = transparent, 1.0 = opaque).</param>
    public void DrawDisplayList(ImpellerDisplayList displayList, float opacity)
    {
        ArgumentNullException.ThrowIfNull(displayList);

        if (opacity < 0.0f || opacity > 1.0f)
        {
            throw new ArgumentOutOfRangeException(nameof(opacity), "Opacity must be between 0.0 and 1.0");
        }

        unsafe
        {
            NativeMethods.ImpellerDisplayListBuilderDrawDisplayList(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                (ImpellerDisplayList_*)displayList.DangerousGetHandle(),
                opacity);
        }
    }

    /// <summary>
    /// Draws a shadow cast by a path.
    /// </summary>
    /// <param name="path">The path casting the shadow.</param>
    /// <param name="color">The shadow color.</param>
    /// <param name="elevation">The elevation of the shadow (affects size and softness).</param>
    /// <param name="occluderIsTransparent">Whether the occluder is transparent.</param>
    /// <param name="devicePixelRatio">The device pixel ratio for shadow quality.</param>
    public void DrawShadow(ImpellerPath path, Color color, float elevation, bool occluderIsTransparent, float devicePixelRatio)
    {
        ArgumentNullException.ThrowIfNull(path);

        unsafe
        {
            ImpellerColor nativeColor = new()
            {
                red = color.R,
                green = color.G,
                blue = color.B,
                alpha = color.A,
            };

            NativeMethods.ImpellerDisplayListBuilderDrawShadow(
                (ImpellerDisplayListBuilder_*)_handle.DangerousGetHandle(),
                (ImpellerPath_*)path.DangerousGetHandle(),
                &nativeColor,
                elevation,
                occluderIsTransparent,
                devicePixelRatio);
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
