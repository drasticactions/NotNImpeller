using System.Runtime.InteropServices;
using Impeller;
using Silk.NET.SDL;

Console.WriteLine("Animation Demo");

unsafe
{
    var sdl = Sdl.GetApi();
    if (sdl.Init(Sdl.InitVideo) < 0)
    {
        Console.WriteLine($"Failed to initialize SDL: {sdl.GetErrorS()}");
        return;
    }

    try
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            sdl.GLSetAttribute(GLattr.ContextMajorVersion, 3);
            sdl.GLSetAttribute(GLattr.ContextMinorVersion, 3);
            sdl.GLSetAttribute(GLattr.ContextProfileMask, (int)GLprofile.Core);
            sdl.GLSetAttribute(GLattr.ContextFlags, (int)GLcontextFlag.ForwardCompatibleFlag);
        }
        else
        {
            sdl.GLSetAttribute(GLattr.ContextMajorVersion, 3);
            sdl.GLSetAttribute(GLattr.ContextMinorVersion, 0);
            sdl.GLSetAttribute(GLattr.ContextProfileMask, (int)GLprofile.ES);
        }

        var window = sdl.CreateWindow(
            "Animation Demo",
            Sdl.WindowposUndefined,
            Sdl.WindowposUndefined,
            900,
            700,
            (uint)(WindowFlags.Opengl | WindowFlags.Shown | WindowFlags.Resizable));

        if (window == null)
        {
            Console.WriteLine($"Failed to create window: {sdl.GetErrorS()}");
            return;
        }

        try
        {
            var glContext = sdl.GLCreateContext(window);
            if (glContext == null)
            {
                Console.WriteLine($"Failed to create GL context: {sdl.GetErrorS()}");
                return;
            }

            try
            {
                sdl.GLMakeCurrent(window, glContext);

                using var context = ImpellerContext.CreateOpenGLES(procName =>
                {
                    return (IntPtr)sdl.GLGetProcAddress(procName);
                });

                if (context.IsInvalid)
                {
                    Console.WriteLine("Failed to create Impeller context");
                    return;
                }

                using var typographyContext = ImpellerTypographyContext.Create();
                if (typographyContext.IsInvalid)
                {
                    Console.WriteLine("Failed to create typography context");
                    return;
                }

                int width, height;
                sdl.GetWindowSize(window, &width, &height);

                using var surface = ImpellerSurface.WrapFramebuffer(
                    context,
                    fbo: 0,
                    Impeller.PixelFormat.RGBA8888,
                    new Size(width, height));

                if (surface.IsInvalid)
                {
                    Console.WriteLine("Failed to create Impeller surface");
                    return;
                }

                // Get start time for animations
                ulong startTicks = sdl.GetTicks64();
                ImpellerDisplayList? currentDisplayList = null;
                bool quit = false;

                while (!quit)
                {
                    Event evt;
                    while (sdl.PollEvent(&evt) != 0)
                    {
                        if (evt.Type == (uint)EventType.Quit)
                        {
                            quit = true;
                        }
                        else if (evt.Type == (uint)EventType.Keydown)
                        {
                            if (evt.Key.Keysym.Sym == (int)KeyCode.KEscape)
                            {
                                quit = true;
                            }
                        }
                    }

                    // Calculate elapsed time
                    ulong currentTicks = sdl.GetTicks64();
                    double elapsedMs = currentTicks - startTicks;

                    // Dispose previous display list
                    currentDisplayList?.Dispose();

                    // Create new display list with current animation state
                    currentDisplayList = CreateAnimationDemo(
                        typographyContext,
                        width,
                        height,
                        elapsedMs);

                    if (!surface.Draw(currentDisplayList))
                    {
                        Console.WriteLine("Draw failed");
                        break;
                    }

                    if (!surface.Present())
                    {
                        Console.WriteLine("Present failed");
                        break;
                    }

                    sdl.GLSwapWindow(window);
                    sdl.Delay(16); // ~60 FPS
                }

                // Cleanup: dispose final display list
                currentDisplayList?.Dispose();
            }
            finally
            {
                sdl.GLDeleteContext(glContext);
            }
        }
        finally
        {
            sdl.DestroyWindow(window);
        }
    }
    finally
    {
        sdl.Quit();
    }
}

static ImpellerDisplayList CreateAnimationDemo(
        ImpellerTypographyContext context,
        int width,
        int height,
        double elapsedMs)
{
    using var builder = ImpellerDisplayListBuilder.Create();
    using var paint = new ImpellerPaint();

    // Draw background
    paint.SetColor(Impeller.Color.FromRGBA(0.95f, 0.95f, 0.95f, 1.0f));
    builder.DrawPaint(paint);

    // Draw title
    DrawTitle(context, builder, paint, width / 2 - 100, 30);

    // Layout: 3 animations on top row, 2 on bottom row
    int cellWidth = width / 3;
    int cellHeight = (height - 100) / 2;
    int topY = 120;
    int bottomY = topY + cellHeight;

    // Top row
    DrawRotationAnimation(builder, paint, context, 0, topY, cellWidth, cellHeight, elapsedMs);
    DrawTranslationAnimation(builder, paint, context, cellWidth, topY, cellWidth, cellHeight, elapsedMs);
    DrawScaleAnimation(builder, paint, context, cellWidth * 2, topY, cellWidth, cellHeight, elapsedMs);

    // Bottom row (centered)
    int bottomCellWidth = width / 2;
    DrawColorAnimation(builder, paint, context, 0, bottomY, bottomCellWidth, cellHeight, elapsedMs);
    DrawCombinedAnimation(builder, paint, context, bottomCellWidth, bottomY, bottomCellWidth, cellHeight, elapsedMs);

    return builder.CreateDisplayList();
}

static void DrawTitle(ImpellerTypographyContext context, ImpellerDisplayListBuilder builder, ImpellerPaint paint, float x, float y)
{
    using var paragraphBuilder = ImpellerParagraphBuilder.Create(context);
    using var style = ImpellerParagraphStyle.Create();

    style.SetFontSize(28.0f);
    paint.SetColor(Impeller.Color.FromRGBA(0.2f, 0.2f, 0.2f, 1.0f));
    style.SetForeground(paint);

    paragraphBuilder.PushStyle(style);
    paragraphBuilder.AddText("Animation Demo");

    using var paragraph = paragraphBuilder.Build(600);
    builder.DrawParagraph(paragraph, new Impeller.Point(x, y));
}

static void DrawLabel(ImpellerTypographyContext context, ImpellerDisplayListBuilder builder, ImpellerPaint paint, string text, float x, float y)
{
    using var paragraphBuilder = ImpellerParagraphBuilder.Create(context);
    using var style = ImpellerParagraphStyle.Create();

    style.SetFontSize(16.0f);
    paint.SetColor(Impeller.Color.FromRGBA(0.3f, 0.3f, 0.3f, 1.0f));
    style.SetForeground(paint);

    paragraphBuilder.PushStyle(style);
    paragraphBuilder.AddText(text);

    using var paragraph = paragraphBuilder.Build(300);
    builder.DrawParagraph(paragraph, new Impeller.Point(x, y));
}

static void DrawRotationAnimation(
    ImpellerDisplayListBuilder builder,
    ImpellerPaint paint,
    ImpellerTypographyContext context,
    float cellX,
    float cellY,
    float cellWidth,
    float cellHeight,
    double elapsedMs)
{
    // Draw label
    DrawLabel(context, builder, paint, "Rotation", cellX + cellWidth / 2 - 40, cellY + 10);

    // Calculate rotation angle (full rotation every 2 seconds)
    float angle = (float)((elapsedMs / 2000.0) * 2.0 * MathF.PI);

    // Center of animation area
    float centerX = cellX + cellWidth / 2;
    float centerY = cellY + cellHeight / 2 + 20;

    // Square size
    float size = 60;

    builder.Save();

    // Translate to center, rotate, then offset back
    var translation = Matrix.CreateTranslation(centerX, centerY);
    var rotation = Matrix.CreateRotation(angle);
    var offset = Matrix.CreateTranslation(-size / 2, -size / 2);

    builder.SetTransform(translation.Multiply(rotation).Multiply(offset));

    paint.SetColor(Impeller.Color.FromRGBA(0.2f, 0.5f, 0.9f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, size, size), paint);

    builder.Restore();
}

static void DrawTranslationAnimation(
    ImpellerDisplayListBuilder builder,
    ImpellerPaint paint,
    ImpellerTypographyContext context,
    float cellX,
    float cellY,
    float cellWidth,
    float cellHeight,
    double elapsedMs)
{
    // Draw label
    DrawLabel(context, builder, paint, "Translation", cellX + cellWidth / 2 - 50, cellY + 10);

    // Calculate circular motion (full circle every 3 seconds)
    float angle = (float)((elapsedMs / 3000.0) * 2.0 * MathF.PI);
    float radius = 50;

    float centerX = cellX + cellWidth / 2;
    float centerY = cellY + cellHeight / 2 + 20;

    float x = centerX + radius * MathF.Cos(angle);
    float y = centerY + radius * MathF.Sin(angle);

    // Draw circle (using oval with equal width/height)
    paint.SetColor(Impeller.Color.FromRGBA(0.9f, 0.3f, 0.3f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Fill);
    float circleRadius = 25;
    builder.DrawOval(new Rect(x - circleRadius, y - circleRadius, circleRadius * 2, circleRadius * 2), paint);
}

static void DrawScaleAnimation(
    ImpellerDisplayListBuilder builder,
    ImpellerPaint paint,
    ImpellerTypographyContext context,
    float cellX,
    float cellY,
    float cellWidth,
    float cellHeight,
    double elapsedMs)
{
    // Draw label
    DrawLabel(context, builder, paint, "Scale", cellX + cellWidth / 2 - 25, cellY + 10);

    // Calculate scale factor (pulse with 1 second period)
    float scale = (float)(1.0 + 0.3 * Math.Sin(elapsedMs / 1000.0 * 2.0 * Math.PI));

    // Center of animation area
    float centerX = cellX + cellWidth / 2;
    float centerY = cellY + cellHeight / 2 + 20;

    // Rectangle base size
    float baseWidth = 70;
    float baseHeight = 50;

    builder.Save();

    // Translate to center, scale, offset back
    var translation = Matrix.CreateTranslation(centerX, centerY);
    var scaleMatrix = Matrix.CreateScale(scale, scale);
    var offset = Matrix.CreateTranslation(-baseWidth / 2, -baseHeight / 2);

    builder.SetTransform(translation.Multiply(scaleMatrix).Multiply(offset));

    paint.SetColor(Impeller.Color.FromRGBA(0.3f, 0.7f, 0.3f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, baseWidth, baseHeight), paint);

    builder.Restore();
}

static void DrawColorAnimation(
    ImpellerDisplayListBuilder builder,
    ImpellerPaint paint,
    ImpellerTypographyContext context,
    float cellX,
    float cellY,
    float cellWidth,
    float cellHeight,
    double elapsedMs)
{
    // Draw label
    DrawLabel(context, builder, paint, "Color", cellX + cellWidth / 2 - 25, cellY + 10);

    // Define color stops
    var color1 = Impeller.Color.FromRGBA(0.9f, 0.2f, 0.2f, 1.0f); // Red
    var color2 = Impeller.Color.FromRGBA(0.2f, 0.2f, 0.9f, 1.0f); // Blue
    var color3 = Impeller.Color.FromRGBA(0.9f, 0.9f, 0.2f, 1.0f); // Yellow

    // Calculate interpolation factor (cycle every 2 seconds through 3 colors)
    double cycleDuration = 6000.0; // Total cycle through all 3 colors
    double t = (elapsedMs % cycleDuration) / cycleDuration;

    Impeller.Color currentColor;
    if (t < 0.33)
    {
        // Transition from color1 to color2
        float localT = (float)(t / 0.33);
        currentColor = LerpColor(color1, color2, localT);
    }
    else if (t < 0.67)
    {
        // Transition from color2 to color3
        float localT = (float)((t - 0.33) / 0.33);
        currentColor = LerpColor(color2, color3, localT);
    }
    else
    {
        // Transition from color3 to color1
        float localT = (float)((t - 0.67) / 0.33);
        currentColor = LerpColor(color3, color1, localT);
    }

    // Center of animation area
    float centerX = cellX + cellWidth / 2;
    float centerY = cellY + cellHeight / 2 + 20;

    // Draw rectangle with animated color
    paint.SetColor(currentColor);
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(centerX - 50, centerY - 30, 100, 60), paint);
}

static void DrawCombinedAnimation(
    ImpellerDisplayListBuilder builder,
    ImpellerPaint paint,
    ImpellerTypographyContext context,
    float cellX,
    float cellY,
    float cellWidth,
    float cellHeight,
    double elapsedMs)
{
    // Draw label
    DrawLabel(context, builder, paint, "Combined", cellX + cellWidth / 2 - 45, cellY + 10);

    // Calculate all transformation parameters
    float rotationAngle = (float)((elapsedMs / 2000.0) * 2.0 * MathF.PI);
    float scale = (float)(1.0 + 0.2 * Math.Sin(elapsedMs / 1000.0 * 2.0 * Math.PI));
    float orbitAngle = (float)((elapsedMs / 4000.0) * 2.0 * MathF.PI);
    float orbitRadius = 40;

    // Base position (center of cell)
    float baseCenterX = cellX + cellWidth / 2;
    float baseCenterY = cellY + cellHeight / 2 + 20;

    // Orbital offset
    float offsetX = orbitRadius * MathF.Cos(orbitAngle);
    float offsetY = orbitRadius * MathF.Sin(orbitAngle);

    // Final center position
    float centerX = baseCenterX + offsetX;
    float centerY = baseCenterY + offsetY;

    // Shape size
    float size = 50;

    builder.Save();

    // Combine transformations: translate to final position, rotate, scale, offset for centering
    var translation = Matrix.CreateTranslation(centerX, centerY);
    var rotation = Matrix.CreateRotation(rotationAngle);
    var scaleMatrix = Matrix.CreateScale(scale, scale);
    var offset = Matrix.CreateTranslation(-size / 2, -size / 2);

    builder.SetTransform(translation.Multiply(rotation).Multiply(scaleMatrix).Multiply(offset));

    paint.SetColor(Impeller.Color.FromRGBA(0.7f, 0.3f, 0.8f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, size, size), paint);

    builder.Restore();
}

static Impeller.Color LerpColor(Impeller.Color a, Impeller.Color b, float t)
{
    return Impeller.Color.FromRGBA(
        a.R + (b.R - a.R) * t,
        a.G + (b.G - a.G) * t,
        a.B + (b.B - a.B) * t,
        a.A + (b.A - a.A) * t);
}