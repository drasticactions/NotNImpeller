// <copyright file="TileMode.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

namespace Impeller;

/// <summary>
/// Specifies how gradients repeat beyond their defined boundaries.
/// </summary>
/// <remarks>
/// TileMode controls what happens when a gradient is drawn outside its natural range.
/// For example, a linear gradient from (0,0) to (100,0) has a natural range of 0-100 on the x-axis.
/// TileMode determines how colors are rendered at x &lt; 0 or x &gt; 100.
/// <para>
/// Visual Examples:
/// <code>
/// Original Gradient: [Red ──► Blue]
///
/// Clamp:  Red Red [Red ──► Blue] Blue Blue
///         (edge colors extend infinitely)
///
/// Repeat: [Red ──► Blue][Red ──► Blue][Red ──► Blue]
///         (pattern repeats continuously)
///
/// Mirror: [Red ──► Blue][Blue ──► Red][Red ──► Blue]
///         (pattern mirrors on each repeat)
///
/// Decal:  Transparent [Red ──► Blue] Transparent
///         (transparent outside bounds)
/// </code>
/// </para>
/// </remarks>
public enum TileMode : uint
{
    /// <summary>
    /// Extend the edge colors infinitely beyond the gradient boundaries.
    /// This is the default mode and most intuitive for most use cases.
    /// </summary>
    /// <remarks>
    /// Example: A gradient from red to blue will render as solid red before the start point
    /// and solid blue after the end point.
    /// </remarks>
    Clamp = 0,

    /// <summary>
    /// Repeat the gradient pattern continuously beyond the boundaries.
    /// </summary>
    /// <remarks>
    /// Example: A gradient from red to blue will repeat [red→blue][red→blue][red→blue]...
    /// This creates a striped pattern when the gradient is small relative to the drawn shape.
    /// </remarks>
    Repeat = 1,

    /// <summary>
    /// Repeat the gradient pattern with alternating mirror reflections.
    /// </summary>
    /// <remarks>
    /// Example: A gradient from red to blue will render as [red→blue][blue→red][red→blue]...
    /// This creates smooth transitions between repeated patterns without hard edges.
    /// </remarks>
    Mirror = 2,

    /// <summary>
    /// Render transparent pixels outside the gradient boundaries.
    /// </summary>
    /// <remarks>
    /// Example: A gradient from red to blue will render as transparent before and after the gradient.
    /// Useful for creating isolated gradient effects without background color.
    /// </remarks>
    Decal = 3,
}
