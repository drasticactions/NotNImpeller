// <copyright file="FontWeight.cs" company="Drastic Actions">
// Copyright (c) Drastic Actions. All rights reserved.
// </copyright>

namespace Impeller;

/// <summary>
/// Specifies the weight (thickness) of a font.
/// </summary>
/// <remarks>
/// Font weights range from 100 (Thin) to 900 (Black) in increments of 100.
/// The most common weights are 400 (Normal/Regular) and 700 (Bold).
/// </remarks>
public enum FontWeight : uint
{
    /// <summary>
    /// Thin weight (100).
    /// </summary>
    Thin = 0,

    /// <summary>
    /// Extra-light weight (200).
    /// </summary>
    ExtraLight = 1,

    /// <summary>
    /// Light weight (300).
    /// </summary>
    Light = 2,

    /// <summary>
    /// Normal/Regular weight (400). This is the default weight.
    /// </summary>
    Normal = 3,

    /// <summary>
    /// Medium weight (500).
    /// </summary>
    Medium = 4,

    /// <summary>
    /// Semi-bold weight (600).
    /// </summary>
    SemiBold = 5,

    /// <summary>
    /// Bold weight (700).
    /// </summary>
    Bold = 6,

    /// <summary>
    /// Extra-bold weight (800).
    /// </summary>
    ExtraBold = 7,

    /// <summary>
    /// Black weight (900).
    /// </summary>
    Black = 8,
}
