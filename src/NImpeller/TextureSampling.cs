namespace Impeller;

/// <summary>
/// Specifies the sampling mode for texture filtering.
/// </summary>
public enum TextureSampling
{
    /// <summary>
    /// Nearest-neighbor sampling. Selects the closest texel to the sample point.
    /// Produces sharp, pixelated results. Best for pixel art and UI elements where crisp edges are desired.
    /// </summary>
    NearestNeighbor = 0,

    /// <summary>
    /// Linear (bilinear) sampling. Interpolates between the four nearest texels.
    /// Produces smooth results. Best for photographic images and smooth graphics.
    /// </summary>
    Linear = 1
}
