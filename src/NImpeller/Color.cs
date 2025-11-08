// <copyright file="Color.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

namespace Impeller;

/// <summary>
/// Represents an RGBA color with an associated color space.
/// </summary>
/// <remarks>
/// Color components are floating-point values in the range [0.0, 1.0].
/// The color space determines how these values are interpreted.
/// </remarks>
public readonly struct Color
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Color"/> struct.
    /// </summary>
    /// <param name="red">The red component (0.0 to 1.0).</param>
    /// <param name="green">The green component (0.0 to 1.0).</param>
    /// <param name="blue">The blue component (0.0 to 1.0).</param>
    /// <param name="alpha">The alpha component (0.0 to 1.0). Default is 1.0 (fully opaque).</param>
    /// <param name="colorSpace">The color space. Default is SRGB.</param>
    public Color(float red, float green, float blue, float alpha = 1.0f, ColorSpace colorSpace = ColorSpace.SRGB)
    {
        R = red;
        G = green;
        B = blue;
        A = alpha;
        ColorSpace = colorSpace;
    }

    /// <summary>
    /// Gets the red component (0.0 to 1.0).
    /// </summary>
    public float R { get; init; }

    /// <summary>
    /// Gets the green component (0.0 to 1.0).
    /// </summary>
    public float G { get; init; }

    /// <summary>
    /// Gets the blue component (0.0 to 1.0).
    /// </summary>
    public float B { get; init; }

    /// <summary>
    /// Gets the alpha component (0.0 to 1.0).
    /// </summary>
    public float A { get; init; }

    /// <summary>
    /// Gets the color space.
    /// </summary>
    public ColorSpace ColorSpace { get; init; }

    /// <summary>
    /// Gets a black color (0, 0, 0, 1).
    /// </summary>
    public static Color Black => new(0, 0, 0, 1);

    /// <summary>
    /// Gets a white color (1, 1, 1, 1).
    /// </summary>
    public static Color White => new(1, 1, 1, 1);

    /// <summary>
    /// Gets a red color (1, 0, 0, 1).
    /// </summary>
    public static Color Red => new(1, 0, 0, 1);

    /// <summary>
    /// Gets a green color (0, 1, 0, 1).
    /// </summary>
    public static Color Green => new(0, 1, 0, 1);

    /// <summary>
    /// Gets a blue color (0, 0, 1, 1).
    /// </summary>
    public static Color Blue => new(0, 0, 1, 1);

    /// <summary>
    /// Gets a yellow color (1, 1, 0, 1).
    /// </summary>
    public static Color Yellow => new(1, 1, 0, 1);

    /// <summary>
    /// Gets a cyan color (0, 1, 1, 1).
    /// </summary>
    public static Color Cyan => new(0, 1, 1, 1);

    /// <summary>
    /// Gets a magenta color (1, 0, 1, 1).
    /// </summary>
    public static Color Magenta => new(1, 0, 1, 1);

    /// <summary>
    /// Gets a transparent color (0, 0, 0, 0).
    /// </summary>
    public static Color Transparent => new(0, 0, 0, 0);

    /// <summary>
    /// Creates a color from RGBA components in the sRGB color space.
    /// </summary>
    /// <param name="red">The red component (0.0 to 1.0).</param>
    /// <param name="green">The green component (0.0 to 1.0).</param>
    /// <param name="blue">The blue component (0.0 to 1.0).</param>
    /// <param name="alpha">The alpha component (0.0 to 1.0). Default is 1.0.</param>
    /// <returns>A new Color instance.</returns>
    public static Color FromRGBA(float red, float green, float blue, float alpha = 1.0f) =>
        new(red, green, blue, alpha, ColorSpace.SRGB);

    /// <summary>
    /// Creates an opaque color from RGB components in the sRGB color space.
    /// </summary>
    /// <param name="red">The red component (0.0 to 1.0).</param>
    /// <param name="green">The green component (0.0 to 1.0).</param>
    /// <param name="blue">The blue component (0.0 to 1.0).</param>
    /// <returns>A new Color instance with alpha = 1.0.</returns>
    public static Color FromRGB(float red, float green, float blue) =>
        new(red, green, blue, 1.0f, ColorSpace.SRGB);
}
