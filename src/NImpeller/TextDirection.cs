namespace Impeller;

/// <summary>
/// Specifies the reading direction for text.
/// </summary>
public enum TextDirection : uint
{
    /// <summary>
    /// Right-to-left text direction (e.g., Arabic, Hebrew).
    /// </summary>
    RTL = 0,

    /// <summary>
    /// Left-to-right text direction (e.g., English, most Latin scripts).
    /// </summary>
    LTR = 1,
}
