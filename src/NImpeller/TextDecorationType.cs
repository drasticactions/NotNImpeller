// <copyright file="TextDecorationType.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

namespace Impeller;

/// <summary>
/// Specifies types of text decorations that can be applied.
/// </summary>
/// <remarks>
/// This is a flags enumeration, allowing multiple decorations to be combined using bitwise OR.
/// </remarks>
[Flags]
public enum TextDecorationType : uint
{
    /// <summary>
    /// No text decoration.
    /// </summary>
    None = 0,

    /// <summary>
    /// Underline the text.
    /// </summary>
    Underline = 1 << 0,

    /// <summary>
    /// Draw a line over the text.
    /// </summary>
    Overline = 1 << 1,

    /// <summary>
    /// Draw a line through the middle of the text (strikethrough).
    /// </summary>
    LineThrough = 1 << 2,
}
