using System.Runtime.InteropServices;
using Silk.NET.SDL;

namespace Impeller;

public static class AppRunner
{
    public static void RunApp(ImpellerDisplayList displayList)
    {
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
                    "Impeller Sandbox",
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
                    // Create OpenGL context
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
                            var ptr = sdl.GLGetProcAddress(procName);
                            return (IntPtr)ptr;
                        });

                        if (context.IsInvalid)
                        {
                            Console.WriteLine("Failed to create Impeller context");
                            return;
                        }

                        Console.WriteLine("Impeller context created");
                        Console.WriteLine($"  Handle: 0x{context.DangerousGetHandle():X}");

                        int width, height;
                        sdl.GetWindowSize(window, &width, &height);

                        using var surface = ImpellerSurface.WrapFramebuffer(
                            context,
                            fbo: 0, // Default framebuffer
                            PixelFormat.RGBA8888,
                            new Size(width, height));

                        if (surface.IsInvalid)
                        {
                            Console.WriteLine("Failed to create Impeller surface");
                            return;
                        }

                        Console.WriteLine($"  Size: {width}x{height}");
                        Console.WriteLine($"  Handle: 0x{surface.DangerousGetHandle():X}");
                        Console.WriteLine();

                        Console.WriteLine("Render Loop Starting");
                        Console.WriteLine("Press ESC or close window to exit");
                        Console.WriteLine();

                        // Render loop
                        bool quit = false;
                        int frameCount = 0;
                        while (!quit)
                        {
                            // Process events
                            // This is claude coded, I don't know SDL.
                            Event evt;
                            while (sdl.PollEvent(&evt) != 0)
                            {
                                if (evt.Type == (uint)EventType.Quit)
                                {
                                    quit = true;
                                    Console.WriteLine("Window close requested");
                                }
                                else if (evt.Type == (uint)EventType.Keydown)
                                {
                                    if (evt.Key.Keysym.Sym == (int)KeyCode.KEscape)
                                    {
                                        quit = true;
                                        Console.WriteLine("ESC pressed - exiting");
                                    }
                                }
                                else if (evt.Type == (uint)EventType.Windowevent)
                                {
                                    if (evt.Window.Event == (byte)WindowEventID.Resized)
                                    {
                                        Console.WriteLine($"Window resized to: {evt.Window.Data1}x{evt.Window.Data2}");
                                    }
                                }
                            }

                            if (!surface.Draw(displayList))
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

                            frameCount++;

                            if (frameCount % 60 == 0)
                            {
                                Console.WriteLine($"Frame {frameCount}");
                            }

                            sdl.Delay(16); // 60 FPS, maybe. I think.
                        }

                        Console.WriteLine();
                        Console.WriteLine("Render Loop Completed");
                        Console.WriteLine($"Total frames rendered: {frameCount}");
                        Console.WriteLine();
                        Console.WriteLine("Cleaning up resources...");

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
    }
}