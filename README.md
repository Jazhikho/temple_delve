# Temple Delve

Temple Delve is a **3D exploration game** built in **Godot 4.6** with **C# (.NET 8)**. You investigate an ancient temple complex, interact with objects, and gradually decipher a lost language using inscriptions, a player lexicon, and translation UI.

This repository is the **Godot implementation**. Design and scope grew out of an earlier **text-based Python prototype** (separate repo) that focused on vocabulary, journaling, and temple exploration as a parser-driven experience. This project carries the same core fantasy—**translation through context**—into a first-person 3D loop with parkour-style movement and data-driven language resources.

## Requirements

- **Godot Engine 4.6** (matching the project’s `config/features`; see `project.godot`)
- **.NET 8 SDK** for C# scripting
- **Windows** is the primary development target in `project.godot` (D3D12); other platforms follow Godot’s usual export rules

## Open and run

1. Clone or copy this folder.
2. In Godot, use **Project → Import** and select `project.godot`, or open the folder as an existing project.
3. Ensure the editor loads the C# solution (Godot .NET build). The main scene is **`Scenes/Sandbox.tscn`** (`run/main_scene` in `project.godot`).
4. Press **F5** (or **Play**) to run the sandbox scene.

## Controls (Input Map)

| Action        | Default binding |
|---------------|-----------------|
| Move          | **W A S D**     |
| Jump          | **Space**       |
| Sprint        | **Shift**       |
| Interact      | **E**           |

Additional actions can be added in **Project → Project Settings → Input Map**.

## Repository layout

| Path | Purpose |
|------|---------|
| `Scenes/` | `.tscn` scenes (player, sandbox test level, UI) |
| `Scripts/` | C# gameplay: player, states, interaction, language, UI |
| `Data/` | `.tres` resources: lexicon, inscription library, sample inscriptions, player knowledge |
| `Docs/` | Design notes (`GDD.md`) and third-party asset log (`Assets.md`) |

## Documentation

- **`Docs/GDD.md`** — High-level vision, prototype lineage, and current Godot scope.
- **`Docs/Assets.md`** — Third-party assets and engine defaults used in the project.

## License

See **`LICENSE`** (MIT).
