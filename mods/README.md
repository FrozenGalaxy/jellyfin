# Jellyfin and FFmpeg local modifications

This directory is the recovery and maintenance bundle for the local Jellyfin
Vulkan tone-mapping work and the separate Jellyfin FFmpeg build. The Jellyfin
source change is also committed on branch `vulkan_tonemap` in this repository.

## Current state

- Jellyfin server branch: `vulkan_tonemap` (commit `37f68e1e31`).
- Dashboard change: `jellyfin-web` branch `vulkan_tonemap` (commit `c92c303b30`);
  its patch is stored here so the AUR recipe can fetch both patches from the
  Jellyfin fork branch.
- Fork: `https://github.com/FrozenGalaxy/jellyfin`, branch `vulkan_tonemap`.
- AUR checkout is stored at
  `/home/frozen/ffjellystuff/jellyfin/aur-jellyfin-git` and remains on its
  existing branch. Its `prepare()` step fetches the
  fork branch and applies the server and dashboard patch files to the current
  upstream source checkouts.
- FFmpeg remains at upstream Git snapshot `c707d0ca3164` (FFmpeg 9.2 development
  snapshot), built using CUDA 12.8.1. The local toolkit/build cache was removed
  after producing the verified package; restore it using the instructions in
  `docs/ffmpeg-cuda-build.md` before rebuilding. No system FFmpeg, driver, or
  CUDA package was downgraded or replaced by this work.

## Files

- `patches/jellyfin-server.patch` adds the persisted/API tone-mapping backend
  option and NVIDIA CUDA↔Vulkan/libplacebo filter path.
- `patches/jellyfin-web.patch` adds the Dashboard selector.
- `ffmpeg/PKGBUILD` and `ffmpeg/patches/` preserve the Jellyfin FFmpeg package
  recipe and its patches.
- `ffmpeg/patches/cuda-12.8.1-host-noexcept.patch` preserves the small local
  toolkit-header adjustment needed by the successful build.
- `docs/` records implementation, verification, toolchain recovery, and deferred
  Vulkan Video work.
- `aur/PKGBUILD-current` is a snapshot of the modified AUR recipe. The live
  recipe is `/home/frozen/ffjellystuff/jellyfin/aur-jellyfin-git/PKGBUILD`.

## Recovery

Clone the fork branch to restore the Jellyfin working tree:

```sh
git clone --branch vulkan_tonemap https://github.com/FrozenGalaxy/jellyfin.git /home/frozen/ffjellystuff/jellyfin/FrozenGalaxy-jellyfin-vulkan_tonemap
```

The associated Jellyfin-Web patch remains in
`/home/frozen/ffjellystuff/jellyfin/FrozenGalaxy-jellyfin-vulkan_tonemap/mods/patches/jellyfin-web.patch`; it is not necessary to
switch the AUR checkout to either feature branch. Restore the AUR recipe from
`mods/aur/PKGBUILD-current` only if its local copy is lost.

See [Jellyfin Vulkan tone mapping](docs/jellyfin-vulkan-tonemapping.md),
[FFmpeg and CUDA build](docs/ffmpeg-cuda-build.md), and
[deferred Vulkan Video investigation](docs/deferred-vulkan-video.md) before
updating either build.
