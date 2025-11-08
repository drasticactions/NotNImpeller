// <copyright file="ClipOp.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

namespace Impeller;

/// <summary>
/// Specifies the clipping operation to perform when applying a clip path or clip region.
/// </summary>
public enum ClipOp : uint
{
    /// <summary>
    /// Intersect the new clip region with the current clip region.
    /// Only areas within both regions will be visible.
    /// </summary>
    Intersect = 0,

    /// <summary>
    /// Subtract the new clip region from the current clip region (difference operation).
    /// Areas within the new region will be removed from the visible area.
    /// </summary>
    Difference = 1,
}
