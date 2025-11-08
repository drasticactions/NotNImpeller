// <copyright file="TextAlignment.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

namespace Impeller;

/// <summary>
/// Specifies how text is horizontally aligned within its layout bounds.
/// </summary>
public enum TextAlignment : uint
{
    /// <summary>
    /// Align text to the left edge.
    /// </summary>
    Left = 0,

    /// <summary>
    /// Align text to the right edge.
    /// </summary>
    Right = 1,

    /// <summary>
    /// Center text horizontally.
    /// </summary>
    Center = 2,

    /// <summary>
    /// Justify text by spacing words to fill the width.
    /// </summary>
    Justify = 3,

    /// <summary>
    /// Align to the start edge (left for LTR, right for RTL).
    /// </summary>
    Start = 4,

    /// <summary>
    /// Align to the end edge (right for LTR, left for RTL).
    /// </summary>
    End = 5,
}
