#pragma warning disable SA1300 // Lowercase required for consistent configuration values.

namespace MediaBrowser.Model.Entities;

/// <summary>
/// Tone-mapping implementation to use when hardware tone mapping is enabled.
/// </summary>
public enum TonemappingBackend
{
    /// <summary>
    /// Select the existing hardware-specific implementation automatically.
    /// </summary>
    automatic = 0,

    /// <summary>
    /// Use the CUDA tone-mapping filter on NVIDIA hardware.
    /// </summary>
    cuda = 1,

    /// <summary>
    /// Use Vulkan with libplacebo on NVIDIA hardware.
    /// </summary>
    vulkan = 2
}
