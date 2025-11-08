// <copyright file="TextDecoration.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

namespace Impeller;

/// <summary>
/// Represents text decoration configuration including type, style, and color.
/// </summary>
/// <remarks>
/// Text decorations can include underlines, overlines, and line-through (strikethrough).
/// Multiple decoration types can be combined using bitwise OR on the <see cref="Type"/> property.
/// </remarks>
public readonly struct TextDecoration
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TextDecoration"/> struct.
    /// </summary>
    /// <param name="type">The type of decoration (can be combined flags).</param>
    /// <param name="style">The style of the decoration line.</param>
    /// <param name="color">The color of the decoration.</param>
    public TextDecoration(TextDecorationType type, TextDecorationStyle style, Color color)
    {
        Type = type;
        Style = style;
        Color = color;
    }

    /// <summary>
    /// Gets the type of text decoration (flags that can be combined).
    /// </summary>
    public TextDecorationType Type { get; init; }

    /// <summary>
    /// Gets the style of the decoration line.
    /// </summary>
    public TextDecorationStyle Style { get; init; }

    /// <summary>
    /// Gets the color of the decoration.
    /// </summary>
    public Color Color { get; init; }

    /// <summary>
    /// Gets a text decoration with no decoration.
    /// </summary>
    public static TextDecoration None => new(TextDecorationType.None, TextDecorationStyle.Solid, Color.Black);

    /// <summary>
    /// Creates a solid underline decoration with the specified color.
    /// </summary>
    /// <param name="color">The color of the underline.</param>
    /// <returns>A new <see cref="TextDecoration"/> with a solid underline.</returns>
    public static TextDecoration Underline(Color color) =>
        new(TextDecorationType.Underline, TextDecorationStyle.Solid, color);

    /// <summary>
    /// Creates a solid overline decoration with the specified color.
    /// </summary>
    /// <param name="color">The color of the overline.</param>
    /// <returns>A new <see cref="TextDecoration"/> with a solid overline.</returns>
    public static TextDecoration Overline(Color color) =>
        new(TextDecorationType.Overline, TextDecorationStyle.Solid, color);

    /// <summary>
    /// Creates a solid line-through decoration with the specified color.
    /// </summary>
    /// <param name="color">The color of the line-through.</param>
    /// <returns>A new <see cref="TextDecoration"/> with a solid line-through.</returns>
    public static TextDecoration LineThrough(Color color) =>
        new(TextDecorationType.LineThrough, TextDecorationStyle.Solid, color);
}
