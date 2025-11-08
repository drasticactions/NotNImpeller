// <copyright file="TextDecorationStyle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

namespace Impeller;

/// <summary>
/// Specifies the style of text decoration lines.
/// </summary>
public enum TextDecorationStyle : uint
{
    /// <summary>
    /// Solid line decoration.
    /// </summary>
    Solid = 0,

    /// <summary>
    /// Double line decoration.
    /// </summary>
    Double = 1,

    /// <summary>
    /// Dotted line decoration.
    /// </summary>
    Dotted = 2,

    /// <summary>
    /// Dashed line decoration.
    /// </summary>
    Dashed = 3,

    /// <summary>
    /// Wavy line decoration.
    /// </summary>
    Wavy = 4,
}
