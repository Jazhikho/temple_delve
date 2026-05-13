# Third-party and engine-default assets

This file tracks assets and tooling **not** authored as original game art or audio for Temple Delve. Update it when you add licensed packs, fonts, audio, or significant engine templates.

| Asset / source | Type | License / terms | Notes |
|----------------|------|-------------------|-------|
| **Godot Engine** | Editor, runtime, default project icon | [MIT](https://github.com/godotengine/godot/blob/master/LICENSE.txt) | `project.godot` references `res://icon.svg` (default Godot icon unless replaced). |
| **Godot .NET / C#** | SDK, tooling | Godot MIT; .NET runtime under [.NET license](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT) | `Temple Delve.csproj` uses `Godot.NET.Sdk/4.6.1`, `net8.0`. |
| **ambientCG (bulk credit)** | PBR material assets (`Wood035`, `Paper005`) | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | Created using `Wood035` and `Paper005` from ambientCG.com, licensed under the Creative Commons CC0 1.0 Universal License. |
| **ShareTextures / CC0 Textures (`Fabric 128`)** | PBR material asset | Public domain / no copyright (as listed on source page) | Used for fabric material maps (`fabric_128_*` textures). Source: `cc0-textures.com` (Fabric 128 by ShareTextures). |
| **watabou / RuneGeneratorOS** | Visual inspiration reference for `Assets/AncientScript/` starter syllabary | Inspiration reference only; confirm upstream terms before any direct reuse | Temple Delve's rune glyphs are original project assets generated for this repo, but their angular visual direction was informed by user-provided reference sheets and the public RuneGeneratorOS project. No upstream source files or generated rune sheets were copied into the repo. |


## Placeholder / prototype art

Primitive meshes and solid materials in `Scenes/Sandbox.tscn` (and related test scenes) are **procedural placeholder geometry** for gameplay iteration, not shipped art.

## When you add content

Add a row above with: **name**, **path in repo**, **author / URL**, **license**, and **any attribution string** required by the license.
