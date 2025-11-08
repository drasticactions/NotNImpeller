namespace Impeller;

/// <summary>
/// Specifies how colors are blended together.
/// </summary>
public enum BlendMode : uint
{
    /// <summary>
    /// Clear the destination (destination = 0).
    /// </summary>
    Clear = 0,

    /// <summary>
    /// Replace the destination with the source (destination = source).
    /// </summary>
    Source = 1,

    /// <summary>
    /// Keep the destination unchanged (destination = destination).
    /// </summary>
    Destination = 2,

    /// <summary>
    /// Source over destination (default Porter-Duff blend).
    /// </summary>
    SourceOver = 3,

    /// <summary>
    /// Destination over source.
    /// </summary>
    DestinationOver = 4,

    /// <summary>
    /// Source inside destination (source AND destination).
    /// </summary>
    SourceIn = 5,

    /// <summary>
    /// Destination inside source.
    /// </summary>
    DestinationIn = 6,

    /// <summary>
    /// Source outside destination.
    /// </summary>
    SourceOut = 7,

    /// <summary>
    /// Destination outside source.
    /// </summary>
    DestinationOut = 8,

    /// <summary>
    /// Source atop destination.
    /// </summary>
    SourceATop = 9,

    /// <summary>
    /// Destination atop source.
    /// </summary>
    DestinationATop = 10,

    /// <summary>
    /// Source XOR destination.
    /// </summary>
    Xor = 11,

    /// <summary>
    /// Add source and destination.
    /// </summary>
    Plus = 12,

    /// <summary>
    /// Modulate source and destination.
    /// </summary>
    Modulate = 13,
}
