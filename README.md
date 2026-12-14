# CS2MapCompilerCPU (improved fork)

Compile CS2 maps when your GPU has no ray tracing: world / physics / vis / nav are CPU jobs anyway,
and the lighting bake is a separate stage you can run on any RTX-capable machine.

Fork of [miifanboy/CS2MapCompilerCPU](https://github.com/miifanboy/CS2MapCompilerCPU) (MIT).

> **The honest part**
> - Valve removed the `-lightmapcpu` flag in early 2025, so CPU lightmap baking **no longer works on current CS2 builds**.
> - There is **no hybrid CPU+GPU mode**: the bake (`-bakelighting`, VRAD2) is a single GPU job that requires DXR
>   ray-tracing hardware (RTX 20xx+ / RX 6xxx+). A GTX 1050 Ti / 10-series card will be rejected.
> - What you CAN do is split the work: **stage 1 (geometry) on your own CPU, stage 2 (lighting) on any RTX machine.**
>   This fork makes that split one click.

## What this fork adds

- Auto threads (uses all your cores instead of the hardcoded `-threads 3`)
- **Staged compile**: stage 1 = world / physics / vis / nav (CPU), stage 2 = lighting bake only
- Three lighting modes: **GPU bake** (default), **CPU legacy** (`-lightmapcpu`, pre-2025 game builds only),
  **none** (`-nolightmaps` for quick playtests)
- Live streaming log in the window + a timestamped log file next to the output
- **Export .bat**: generates a batch file with your exact options, so you can run the lighting stage
  on another machine (rented RTX box, friend's PC) without installing anything
- Fixed: crash when clicking Cancel before a compile, frozen UI while reading compiler output

## Build

Open `CS2MapCompiler\CS2MapCompiler.sln` in Visual Studio (2019/2022, ".NET desktop development" workload)
and press Build. Target: .NET Framework 4.8, WinForms.

## No-build fast path

Use `compile_map_smart.bat` from the repo root: edit the four paths at the top and run it.
It runs stage 1 on your CPU, then attempts the lighting bake; if your GPU lacks DXR it tells you what to do next.

## Realistic plan for a weak PC (no RTX GPU)

1. Run stage 1 locally (world / physics / vis / nav). This is pure CPU work, `-threads N` helps.
2. For the lighting bake, rent an RTX machine for half an hour (e.g. vast.ai RTX 3090 from ~0.1-0.3 USD/hour,
   Windows image, install CS2 + Workshop Tools, copy the addon folder, run the exported .bat)
   or ask a friend with an RTX card.
3. Or skip baking entirely (`-nolightmaps`) while you iterate on gameplay, and bake once at the end.

## License

MIT, same as the original. Original tool by [miifanboy](https://github.com/miifanboy).
