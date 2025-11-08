// <copyright file="DrawStyle.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

namespace Impeller;

/// <summary>
/// Specifies how shapes should be drawn (filled or stroked).
/// </summary>
public enum DrawStyle : uint
{
    /// <summary>
    /// Fill the interior of the shape.
    /// </summary>
    Fill = 0,

    /// <summary>
    /// Stroke the outline of the shape.
    /// </summary>
    Stroke = 1,
}
