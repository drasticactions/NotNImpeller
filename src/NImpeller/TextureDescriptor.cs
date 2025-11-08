namespace Impeller;

/// <summary>
/// Describes the format, dimensions, and mipmap configuration of a texture.
/// </summary>
/// <remarks>
/// <para>
/// The <see cref="TextureDescriptor"/> specifies all parameters needed to create a texture,
/// including its pixel format, dimensions, and mipmap count.
/// </para>
/// <para>
/// <b>Memory Considerations:</b>
/// </para>
/// <list type="bullet">
/// <item>RGBA8888 textures use 4 bytes per pixel</item>
/// <item>A 1024×1024 texture uses approximately 4 MB of GPU memory</item>
/// <item>Mipmaps add approximately 33% more memory (mip_count &gt; 1)</item>
/// </list>
/// <example>
/// Create a descriptor for a 256×256 RGBA texture with no mipmaps:
/// <code>
/// var descriptor = new TextureDescriptor
/// {
///     PixelFormat = PixelFormat.RGBA8888,
///     Size = new Size(256, 256),
///     MipCount = 1  // No mipmaps
/// };
/// </code>
/// </example>
/// </remarks>
public struct TextureDescriptor
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TextureDescriptor"/> struct with default values.
    /// </summary>
    public TextureDescriptor()
    {
        MipCount = 1;
    }

    /// <summary>
    /// Gets or sets the pixel format of the texture.
    /// </summary>
    /// <remarks>
    /// Common formats:
    /// <list type="bullet">
    /// <item><see cref="PixelFormat.RGBA8888"/> - 8 bits per channel, universally supported</item>
    /// <item><see cref="PixelFormat.BGRA8888"/> - Common on Windows/DirectX platforms</item>
    /// </list>
    /// Format support may vary by rendering backend. RGBA8888 is the safest default.
    /// </remarks>
    public PixelFormat PixelFormat { get; set; }

    /// <summary>
    /// Gets or sets the dimensions of the texture in pixels.
    /// </summary>
    /// <remarks>
    /// Both width and height must be greater than zero. Maximum dimensions are backend-dependent.
    /// </remarks>
    public Size Size { get; set; }

    /// <summary>
    /// Gets or sets the number of mipmap levels for the texture.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <list type="bullet">
    /// <item><c>1</c> - No mipmaps (base level only)</item>
    /// <item><c>&gt; 1</c> - Include mipmaps (implementation-generated)</item>
    /// </list>
    /// </para>
    /// <para>
    /// Mipmaps improve rendering quality and performance when textures are viewed at small sizes,
    /// but increase memory usage by approximately 33%.
    /// </para>
    /// <para>
    /// Default value is 1 (no mipmaps).
    /// </para>
    /// </remarks>
    public uint MipCount { get; set; } = 1;
}
