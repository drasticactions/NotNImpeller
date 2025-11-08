// <copyright file="PixelFormat.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

namespace Impeller;

/// <summary>
/// Represents the pixel format for surfaces.
/// </summary>
public enum PixelFormat : uint
{
    /// <summary>
    /// RGBA with 8 bits per channel (32 bits total).
    /// Most commonly used format for standard rendering.
    /// </summary>
    RGBA8888 = 0, // kImpellerPixelFormatRGBA8888
}
