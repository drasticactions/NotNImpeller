using Impeller.Internal;

namespace Impeller;

/// <summary>
/// Provides version information for Impeller.
/// </summary>
public static class ImpellerVersion
{
    /// <summary>
    /// Gets the version string in a human-readable format
    /// </summary>
    /// <returns>Version string (e.g., "1.4.0")</returns>
    public static string GetVersionString()
    {
        var version = GetVersion();
        var (variant, major, minor, patch) = UnpackVersion(version);
        return $"{major}.{minor}.{patch}";
    }

    /// <summary>
    /// Gets the version of the Impeller standalone API.
    /// This is the version that will be accepted for validity checks
    /// when provided to context creation methods.
    /// </summary>
    /// <returns>The version of the standalone API</returns>
    private static uint GetVersion()
    {
        return NativeMethods.ImpellerGetVersion();
    }

    /// <summary>
    /// Unpacks a version number into its components
    /// </summary>
    /// <param name="version">The packed version number</param>
    /// <returns>A tuple containing (variant, major, minor, patch)</returns>
    private static (uint variant, uint major, uint minor, uint patch) UnpackVersion(uint version)
    {
        uint variant = (version >> 29) & 0x7;
        uint major = (version >> 22) & 0x7F;
        uint minor = (version >> 12) & 0x3FF;
        uint patch = version & 0xFFF;
        return (variant, major, minor, patch);
    }
}