# Jellyfin FFmpeg and CUDA build

## Current known-good toolchain

- GPU: Quadro P400, PCI ID `10de:1cb3`, Pascal GP107, compute capability 6.1.
- Driver: NVIDIA 580.196.07 (R580).
- FFmpeg source: Git commit `c707d0ca3164d6abd6dca3df97304d6feef0faf4`,
  reported as `9.2.0-Jellyfin` by this Jellyfin-specific binary.
- CUDA toolkit: 12.8.1, `nvcc` 12.8.93, built with `compute_61` / `sm_61`.
- NVCC host compiler: GCC 14.4.1 (`/usr/bin/g++-14`). FFmpeg's ordinary C/C++
  build uses the system GCC 16.
- CUDA runfile SHA-256:
  `228f6bcaf5b7618d032939f431914fc92d0e5ed39ebe37098a24502f26a19797`.

CUDA 12.9 generated PTX 9.5, which the installed R580 driver rejected during
PTX JIT (the driver's diagnostic identified PTX 9.0 as its supported maximum).
CUDA 12.8.1 generated PTX 8.7 and the P400 executed the resulting
`tonemap_cuda` kernel. This is a build-toolkit choice; FFmpeg itself remains the
current 9.2 development source. CUDA 12.8.1 is the latest toolkit version
verified here with this FFmpeg-generated PTX and this driver.

## Restore the isolated toolkit

The local CUDA toolkit and FFmpeg build tree were removed after producing and
verifying the `pkgrel=5` package to save disk space. Restore the toolkit with
the following commands before rebuilding; the FFmpeg AUR recipe intentionally
fails with a clear message if it is absent.

Download the official NVIDIA toolkit-only runfile:

```sh
curl -fL 'https://developer.download.nvidia.com/compute/cuda/12.8.1/local_installers/cuda_12.8.1_570.124.06_linux.run' -o /tmp/cuda_12.8.1_570.124.06_linux.run
echo '228f6bcaf5b7618d032939f431914fc92d0e5ed39ebe37098a24502f26a19797  /tmp/cuda_12.8.1_570.124.06_linux.run' | sha256sum -c -
sh /tmp/cuda_12.8.1_570.124.06_linux.run --silent --toolkit --toolkitpath=/home/frozen/ffjellystuff/ffmpeg/aur-ffmpeg-git-p400-jellyfin/.toolchains/cuda-12.8.1 --override --no-man-page
```

This installs toolkit files side by side under the FFmpeg checkout; do not pass
`--driver` and do not install the CUDA runtime over Arch's NVIDIA packages.
Apply the local header adjustment after toolkit extraction:

```sh
cd /home/frozen/ffjellystuff/ffmpeg/aur-ffmpeg-git-p400-jellyfin/.toolchains/cuda-12.8.1/targets/x86_64-linux/include/crt
patch -p0 -i /home/frozen/ffjellystuff/jellyfin/FrozenGalaxy-jellyfin-vulkan_tonemap/mods/ffmpeg/patches/cuda-12.8.1-host-noexcept.patch
```

The build requires the installed `gcc14` package and sets `NVCC_CCBIN` to
`/usr/bin/g++-14`. The package recipe is preserved at
`mods/ffmpeg/PKGBUILD`; its FFmpeg patches are in `mods/ffmpeg/patches/`.

## Build and verify without installing

In `/home/frozen/ffjellystuff/ffmpeg/aur-ffmpeg-git-p400-jellyfin`, `makepkg -f` builds the package archive but does not
install it. The package installs only its own `ffmpeg` and `ffprobe` under
`/usr/lib/jellyfin-ffmpeg/`; it does not provide/conflict with system FFmpeg or
replace system x264/x265 libraries. The application dynamically links host
system/driver libraries, while its codec libraries are built privately and
statically.

As of 2026-12-05, the installed `ffmpeg-git-jellyfin` package is still
`9.2.r129527.gaf5109d99c-1`; its version banner says `9.2.0-Jellyfin`, but it
does **not** contain `tonemap_cuda`. The corrected `pkgrel=5` archive was built
from the already-verified FFmpeg build tree and its embedded binary was
rechecked with the P400/R580 CUDA and Vulkan smoke transcodes. That archive is
at `/home/frozen/ffjellystuff/ffmpeg/aur-ffmpeg-git-p400-jellyfin/ffmpeg-git-jellyfin-9.2.r129527.gaf5109d99c-5-x86_64.pkg.tar.zst`
and has not been installed. Check the filter list rather than relying on the
version banner when confirming an installation.

Verify the produced binary before considering any package installation:

```sh
/usr/lib/jellyfin-ffmpeg/ffmpeg -version
/usr/lib/jellyfin-ffmpeg/ffmpeg -hide_banner -filters | rg 'tonemap_cuda|libplacebo'
/usr/lib/jellyfin-ffmpeg/ffmpeg -hide_banner -encoders | rg 'h264_nvenc|hevc_nvenc'
```

The successful 4K HDR CUDA route used `tonemap_cuda=tonemap=bt2390:format=yuv420p`
followed by `h264_nvenc`. The successful Vulkan route used
`hwupload=derive_device=vulkan`, `libplacebo=format=nv12`,
`hwupload=derive_device=cuda`, and `h264_nvenc`.

The goal to later replace Jellyfin's private FFmpeg with one global, clean,
vanilla bleeding-edge system FFmpeg is deferred. Its only intended local source
modification is the CUDA tone-map compatibility fix; it is not part of this
Jellyfin selector change.
