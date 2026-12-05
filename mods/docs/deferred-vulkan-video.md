# Deferred: Vulkan Video H.264/HEVC support in FFmpeg

The user wants Vulkan H.264/HEVC decode and encode investigated later, with a
future preference for an all-Vulkan video pipeline where the hardware and
software support it.

Current observations on the Quadro P400 / R580.196.07 system:

- `vulkaninfo` reports NVIDIA Vulkan Video queue and H.264/H.265 decode and
  encode extensions, as well as VP9 decode.
- The current FFmpeg 9.2 development binary exposes `h264_vulkan` and
  `hevc_vulkan` encoders, and no Vulkan H.264/HEVC decoders in `-decoders`.
- A 1080p one-frame test succeeded with each Vulkan encoder. The FFmpeg
  H.264/HEVC Vulkan decoder question remains open; do not infer unsupported
  hardware solely from the missing FFmpeg decoder wrappers.
- For 4K HDR today, Jellyfin uses NVDEC input decode, Vulkan/libplacebo tone
  mapping, and NVENC output encode. CUDA/Vulkan transfers were verified on the
  same P400 without a host-memory round trip in the filter graph.

Later investigation should check current FFmpeg upstream decoder implementation
and build flags, NVIDIA's current Vulkan Video driver notes, profile/format
capabilities exposed for Pascal, and a real 4K HDR end-to-end encode/decode
benchmark. Keep this separate from the current Jellyfin patch so the tested
NVDEC → Vulkan tone-map → NVENC path remains usable.
