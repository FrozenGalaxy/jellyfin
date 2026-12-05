# Jellyfin Vulkan tone mapping

## What changed

The default `Automatic` tone-mapping backend preserves Jellyfin's current
hardware-specific behavior. For NVIDIA hardware acceleration, the new
`Vulkan (libplacebo)` choice routes supported 10-bit HDR to SDR transcodes
through `libplacebo` on Vulkan and returns the output frame to CUDA for NVENC
and the existing CUDA subtitle overlay path. The default does not change.

The Dashboard selector appears when hardware acceleration is set to NVIDIA,
tone mapping is enabled, and FFmpeg reports Vulkan plus `libplacebo`. If those
FFmpeg capabilities are unavailable, the server falls back to the existing
CUDA path.

The implementation derives Vulkan from the selected CUDA device. This keeps
both APIs on the same GPU and lets FFmpeg handle the required CUDA/Vulkan image
interop. The Jellyfin-Web patch is separate because the Dashboard is maintained
in its own upstream repository.

## Verified on sakura

The test input was a locally generated 3840×2160, 10-bit HEVC HDR10 clip.
It was hardware-decoded with NVDEC, tone-mapped with libplacebo on Vulkan,
transferred back to CUDA, and encoded with `h264_nvenc`. Two frames completed
without error at the original 3840×2160 output size. FFmpeg logged successful
CUDA-to-Vulkan and Vulkan-to-CUDA transfers.

The corresponding CUDA tone-map path also completed the same 4K HDR input with
`tonemap_cuda=format=yuv420p` and `h264_nvenc`. This is the planar output format
Jellyfin requests from `tonemap_cuda`.

Direct `tonemap_cuda` outputs to semi-planar `nv12`, `p010`, or `p016` currently
fail CUDA memory checking on this build. The error is isolated to those output
writers; planar `yuv420p` passes. It is not a CUDA 12.9 PTX compatibility error,
and the current Jellyfin path uses planar `yuv420p`. Keep this separate issue
visible when changing Jellyfin's requested output format.

## Applying and updating

The AUR checkout's `PKGBUILD` fetches the `vulkan_tonemap` branch as a separate
Git source on each `makepkg` source update, then applies the two files under
`mods/patches/`. It does not check out the feature branch in the AUR source tree.
Both patches were dry-run against the exact cached AUR source commits
(`6b786b36eed4` for the server and `0ba6ca616421` for the web client).

To update the feature after rebasing
`/home/frozen/ffjellystuff/jellyfin/FrozenGalaxy-jellyfin-vulkan_tonemap` onto
upstream:

1. Rebuild `mods/patches/jellyfin-server.patch` from the server feature commit.
2. Rebuild `mods/patches/jellyfin-web.patch` from the web feature commit.
3. Commit both patch files and any documentation changes to
   `vulkan_tonemap`.
4. Push that branch to `origin` (the FrozenGalaxy fork).
5. In `/home/frozen/ffjellystuff/jellyfin/aur-jellyfin-git`, run the usual
   source refresh and `makepkg`.

Before rebasing, inspect `git status` in both source repositories and preserve
local changes. The AUR package currently has a user-owned `pkgver` edit; do not
replace it while updating the patch source.
