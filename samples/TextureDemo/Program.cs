using System.Reflection;
using System.Runtime.InteropServices;
using Impeller;
using Silk.NET.SDL;
using StbImageSharp;
using Color = Impeller.Color;

Console.WriteLine("Texture Demo");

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
            "Texture Demo",
            Sdl.WindowposUndefined,
            Sdl.WindowposUndefined,
            800,
            600,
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

                // Initialize physics state
                const int imageSize = 64;
                var physicsState = PhysicsState.CreateInitial(width, height, imageSize);

                // Logo
                var logoData = Utilities.GetPlaceholderIcon();
                if (logoData == null)
                {
                    Console.WriteLine("Failed to load placeholder icon");
                    return;
                }

                ImageResult image = ImageResult.FromMemory(logoData, ColorComponents.RedGreenBlueAlpha);

                var descriptor = new TextureDescriptor
                {
                    PixelFormat = Impeller.PixelFormat.RGBA8888,
                    Size = new Size(image.Width, image.Height),
                    MipCount = 1
                };

                // Create Impeller texture
                var texture = ImpellerTexture.CreateWithContents(
                    context,
                    descriptor,
                    image.Data);
                
                // ImpellerTexture? texture = null;

                // Timing
                ulong lastTicks = sdl.GetTicks64();
                ImpellerDisplayList? currentDisplayList = null;
                bool quit = false;
                bool needsSurfaceRecreate = false;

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
                            else if (evt.Key.Keysym.Sym == (int)KeyCode.KSpace)
                            {
                                // Reset position
                                physicsState = physicsState.Reset(width, height);
                            }
                        }
                        else if (evt.Type == (uint)EventType.Windowevent)
                        {
                            if (evt.Window.Event == (byte)WindowEventID.Resized ||
                                evt.Window.Event == (byte)WindowEventID.SizeChanged)
                            {
                                needsSurfaceRecreate = true;
                            }
                        }
                    }

                    // Handle window resize
                    if (needsSurfaceRecreate)
                    {
                        sdl.GetWindowSize(window, &width, &height);
                        surface.Dispose();

                        var newSurface = ImpellerSurface.WrapFramebuffer(
                            context,
                            fbo: 0,
                            Impeller.PixelFormat.RGBA8888,
                            new Size(width, height));

                        if (newSurface.IsInvalid)
                        {
                            Console.WriteLine("Failed to recreate surface after resize");
                            break;
                        }

                        // Clamp physics state to new bounds
                        physicsState = physicsState.ClampToViewport(width, height);

                        needsSurfaceRecreate = false;
                    }

                    ulong currentTicks = sdl.GetTicks64();
                    double deltaTimeMs = currentTicks - lastTicks;
                    double deltaTimeSeconds = deltaTimeMs / 1000.0;
                    lastTicks = currentTicks;

                    currentDisplayList?.Dispose();

                    var result = CreateDemo(
                        context,
                        typographyContext,
                        texture,
                        physicsState,
                        width,
                        height,
                        deltaTimeSeconds);

                    currentDisplayList = result.displayList;
                    physicsState = result.newState;

                    // Keep texture reference (created once, reused)
                    if (texture == null && result.texture != null)
                    {
                        texture = result.texture;
                    }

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
                    sdl.Delay(16);
                }

                currentDisplayList?.Dispose();
                texture?.Dispose();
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

static (ImpellerDisplayList displayList, PhysicsState newState, ImpellerTexture? texture) CreateDemo(
        ImpellerContext context,
        ImpellerTypographyContext typographyContext,
        ImpellerTexture? texture,
        PhysicsState state,
        int width,
        int height,
        double deltaTimeSeconds)
{
    // Create texture if not provided
    if (texture == null || texture.IsInvalid)
    {
        int imageSize = 64;
        var imageData = CreateTestImage(imageSize, imageSize, 0.0f);
        var descriptor = new TextureDescriptor
        {
            PixelFormat = Impeller.PixelFormat.RGBA8888,
            Size = new Size(imageSize, imageSize),
            MipCount = 1
        };
        texture = ImpellerTexture.CreateWithContents(context, descriptor, imageData);
    }

    // Update physics
    var newState = UpdatePhysics(state, width, height, deltaTimeSeconds);

    // Build display list
    using var builder = ImpellerDisplayListBuilder.Create();
    using var paint = new ImpellerPaint();

    // Background
    paint.SetColor(Color.FromRGBA(0.1f, 0.1f, 0.15f, 1.0f));
    builder.DrawPaint(paint);

    paint.SetColor(Color.White);
    builder.DrawTexture(
        texture,
        new Impeller.Point(newState.X, newState.Y),
        TextureSampling.Linear,
        paint);

    // Draw debug info
    DrawDebugInfo(typographyContext, builder, paint, newState, width, height);

    return (builder.CreateDisplayList(), newState, texture);
}


static byte[] CreateTestImage(int width, int height, float hue)
{
    byte[] pixels = new byte[width * height * 4];

    for (int y = 0; y < height; y++)
    {
        for (int x = 0; x < width; x++)
        {
            int index = (y * width + x) * 4;

            bool isBorder = x < 2 || x >= width - 2 || y < 2 || y >= height - 2;
            bool isPattern = (x / 8 + y / 8) % 2 == 0;

            if (isBorder || isPattern)
            {
                var color = ColorFromHSV(hue, 0.8f, 1.0f);
                pixels[index] = (byte)(color.R * 255);
                pixels[index + 1] = (byte)(color.G * 255);
                pixels[index + 2] = (byte)(color.B * 255);
                pixels[index + 3] = 255; // Alpha
            }
            else
            {
                pixels[index] = 0;
                pixels[index + 1] = 0;
                pixels[index + 2] = 0;
                pixels[index + 3] = 0;
            }
        }
    }

    return pixels;
}

/// <summary>
/// Updates the physics state for bouncing motion.
/// </summary>
static PhysicsState UpdatePhysics(PhysicsState state, int viewportWidth, int viewportHeight, double deltaTime)
{
    // Update position based on velocity
    float newX = state.X + (float)(state.VelocityX * deltaTime);
    float newY = state.Y + (float)(state.VelocityY * deltaTime);

    float newVx = state.VelocityX;
    float newVy = state.VelocityY;
    float newHue = state.Hue;

    // Collision detection with boundaries
    // Right wall
    if (newX + state.ImageSize >= viewportWidth)
    {
        newX = viewportWidth - state.ImageSize;
        newVx = -Math.Abs(newVx); // Bounce left
        newHue = (newHue + 0.1f) % 1.0f; // Change color
    }
    // Left wall
    else if (newX <= 0)
    {
        newX = 0;
        newVx = Math.Abs(newVx); // Bounce right
        newHue = (newHue + 0.1f) % 1.0f; // Change color
    }

    // Bottom wall
    if (newY + state.ImageSize >= viewportHeight)
    {
        newY = viewportHeight - state.ImageSize;
        newVy = -Math.Abs(newVy); // Bounce up
        newHue = (newHue + 0.1f) % 1.0f; // Change color
    }
    // Top wall
    else if (newY <= 0)
    {
        newY = 0;
        newVy = Math.Abs(newVy); // Bounce down
        newHue = (newHue + 0.1f) % 1.0f; // Change color
    }

    return new PhysicsState(newX, newY, newVx, newVy, state.ImageSize, newHue);
}

/// <summary>
/// Draws debug information overlay.
/// </summary>
static void DrawDebugInfo(
    ImpellerTypographyContext context,
    ImpellerDisplayListBuilder builder,
    ImpellerPaint paint,
    PhysicsState state,
    int width,
    int height)
{
    using var paragraphBuilder = ImpellerParagraphBuilder.Create(context);
    using var style = ImpellerParagraphStyle.Create();

    style.SetFontSize(14.0f);
    paint.SetColor(Color.FromRGBA(0.9f, 0.9f, 0.9f, 1.0f));
    style.SetForeground(paint);

    paragraphBuilder.PushStyle(style);
    paragraphBuilder.AddText($"Texture Demo\n");
    paragraphBuilder.AddText($"Position: ({state.X:F1}, {state.Y:F1})\n");
    paragraphBuilder.AddText($"Velocity: ({state.VelocityX:F1}, {state.VelocityY:F1})\n");
    paragraphBuilder.AddText($"Viewport: {width} × {height}\n");
    paragraphBuilder.AddText($"Press ESC to exit, SPACE to reset");

    using var paragraph = paragraphBuilder.Build(400);
    builder.DrawParagraph(paragraph, new Impeller.Point(10, 10));
}

/// <summary>
/// Converts HSV to RGB color.
/// </summary>
static Color ColorFromHSV(float h, float s, float v)
{
    h = h % 1.0f;
    int hi = (int)(h * 6);
    float f = h * 6 - hi;
    float p = v * (1 - s);
    float q = v * (1 - f * s);
    float t = v * (1 - (1 - f) * s);

    return hi switch
    {
        0 => Color.FromRGBA(v, t, p, 1.0f),
        1 => Color.FromRGBA(q, v, p, 1.0f),
        2 => Color.FromRGBA(p, v, t, 1.0f),
        3 => Color.FromRGBA(p, q, v, 1.0f),
        4 => Color.FromRGBA(t, p, v, 1.0f),
        _ => Color.FromRGBA(v, p, q, 1.0f),
    };
}

/// <summary>
/// Represents the physics state of the bouncing image.
/// </summary>
public readonly record struct PhysicsState(
    float X,
    float Y,
    float VelocityX,
    float VelocityY,
    int ImageSize,
    float Hue)
{
    /// <summary>
    /// Creates an initial physics state centered in the viewport.
    /// </summary>
    public static PhysicsState CreateInitial(int viewportWidth, int viewportHeight, int imageSize)
    {
        return new PhysicsState(
            X: (viewportWidth - imageSize) / 2f,
            Y: (viewportHeight - imageSize) / 2f,
            VelocityX: 150f, // pixels per second
            VelocityY: 120f,
            ImageSize: imageSize,
            Hue: 0.0f);
    }

    /// <summary>
    /// Resets the position to center with randomized velocity.
    /// </summary>
    public PhysicsState Reset(int viewportWidth, int viewportHeight)
    {
        var random = new Random();
        return new PhysicsState(
            X: (viewportWidth - ImageSize) / 2f,
            Y: (viewportHeight - ImageSize) / 2f,
            VelocityX: random.Next(100, 200) * (random.Next(2) == 0 ? 1 : -1),
            VelocityY: random.Next(100, 200) * (random.Next(2) == 0 ? 1 : -1),
            ImageSize: ImageSize,
            Hue: (float)random.NextDouble());
    }

    /// <summary>
    /// Clamps the position to the viewport boundaries.
    /// </summary>
    public PhysicsState ClampToViewport(int viewportWidth, int viewportHeight)
    {
        float clampedX = Math.Clamp(X, 0, Math.Max(0, viewportWidth - ImageSize));
        float clampedY = Math.Clamp(Y, 0, Math.Max(0, viewportHeight - ImageSize));
        return new PhysicsState(clampedX, clampedY, VelocityX, VelocityY, ImageSize, Hue);
    }
}

static class Utilities
{
    /// <summary>
    /// Get the Default Placeholder Icon.
    /// </summary>
    /// <returns>Image Byte Array.</returns>
    /// <exception cref="Exception">Thrown if can't get the image.</exception>
    public static byte[] GetPlaceholderIcon()
    {
        var resource = GetResourceFileContent("Avalonia_logo.png");
        if (resource is null)
        {
            throw new Exception("Failed to get placeholder icon.");
        }

        using MemoryStream ms = new MemoryStream();
        resource.CopyTo(ms);
        return ms.ToArray();
    }

    /// <summary>
    /// Get Resource File Content via FileName.
    /// </summary>
    /// <param name="fileName">Filename.</param>
    /// <returns>Stream.</returns>
    public static Stream? GetResourceFileContent(string fileName)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = "TextureDemo." + fileName;
        if (assembly is null)
        {
            return null;
        }

        return assembly.GetManifestResourceStream(resourceName);
    }
}