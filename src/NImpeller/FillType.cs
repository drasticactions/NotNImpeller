// <copyright file="FillType.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

namespace Impeller;

/// <summary>
/// Specifies the fill rule algorithm used to determine which regions of a path are inside the shape.
/// </summary>
/// <remarks>
/// <para>
/// The fill type determines how overlapping or self-intersecting paths are filled.
/// There are two standard fill rules:
/// </para>
/// <list type="bullet">
/// <item>
/// <term>NonZero (default)</term>
/// <description>Uses the non-zero winding rule. Counts the number of times the path winds around a point.
/// A point is considered inside if the winding number is non-zero. This is the most intuitive fill rule
/// for simple shapes and handles overlapping regions by summing winding directions.</description>
/// </item>
/// <item>
/// <term>EvenOdd</term>
/// <description>Uses the even-odd rule. Counts the number of times a ray from the point crosses the path boundary.
/// A point is considered inside if the crossing count is odd. This rule is useful for creating holes
/// in shapes by drawing overlapping sub-paths.</description>
/// </item>
/// </list>
/// <para>
/// Example: Creating a rectangle with a hole using EvenOdd fill:
/// <code>
/// using var builder = ImpellerPathBuilder.Create();
/// builder.AddRect(new Rect(0, 0, 200, 200));      // Outer rectangle
/// builder.AddRect(new Rect(50, 50, 100, 100));    // Inner rectangle
/// using var path = builder.CreatePath(FillType.EvenOdd);
/// // The inner rectangle creates a hole in the outer rectangle
/// </code>
/// </para>
/// </remarks>
public enum FillType : uint
{
    /// <summary>
    /// Non-zero winding rule (default). Most intuitive for simple shapes.
    /// </summary>
    NonZero = 0,

    /// <summary>
    /// Even-odd winding rule. Useful for creating holes and cutouts.
    /// </summary>
    EvenOdd = 1,
}
