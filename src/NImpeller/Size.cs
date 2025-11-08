// <copyright file="Size.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

namespace Impeller;

/// <summary>
/// Represents a 2D size with width and height dimensions.
/// </summary>
public readonly struct Size
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Size"/> struct.
    /// </summary>
    /// <param name="width">The width dimension.</param>
    /// <param name="height">The height dimension.</param>
    public Size(int width, int height)
    {
        this.Width = width;
        this.Height = height;
    }

    /// <summary>
    /// Gets the width dimension.
    /// </summary>
    public int Width { get; init; }

    /// <summary>
    /// Gets the height dimension.
    /// </summary>
    public int Height { get; init; }
}
