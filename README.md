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
3. Ensure the editor loads the C# solution (Godot .NET build). The main scene is **`Scenes/Boot.tscn`** (`run/main_scene` in `project.godot`); from there you can start a new game (which loads the starting site) or continue from a save.
4. Press **F5** (or **Play**) to run the project.

## Controls (Input Map)

| Action        | Default binding |
|---------------|-----------------|
| Move          | **W A S D**     |
| Jump          | **Space**       |
| Sprint        | **Shift**       |
| Interact      | **E**           |
| Toggle pause  | **Escape**      |

Additional actions can be added in **Project → Project Settings → Input Map**. While a session is active, **Escape** opens or closes the pause menu (save/load, main menu, quit).

## Audio

- **`default_bus_layout.tres`** (project root) defines **Master**, **Music**, **Ambience**, and **SFX** buses.
- **`AudioManager`** is an autoload (`Scenes/Audio/AudioManager.tscn`). State and streams are data-driven via **`Data/Audio/*.tres`**; assign **Music** / **Ambience** streams on `ExploreState.tres` and `MenuState.tres` when you have assets. Bus volumes persist to **`user://audio_settings.tres`** when the game exits or when you use **Save volumes** on the test panel.
- To exercise the system in isolation, open **`Scenes/UI/AudioSettingsMenu.tscn`** in the editor and run the current scene (**F6**); keep the **AudioManager** autoload enabled in project settings.

## Repository layout

| Path | Purpose |
|------|---------|
| `default_bus_layout.tres` | Audio bus layout (project root; picked up by Godot automatically) |
| `Scenes/` | `.tscn` scenes (player, sandbox test level, UI, audio autoload) |
| `Scripts/` | C# gameplay: player, states, interaction, language, UI, audio |
| `Data/` | `.tres` resources: lexicon, inscription library, audio state library, sample inscriptions, player knowledge |
| `Docs/` | Design notes (`GDD.md`) and third-party asset log (`Assets.md`) |

## Documentation

- **`Docs/GDD.md`** — High-level vision, prototype lineage, and current Godot scope.
- **`Docs/Assets.md`** — Third-party assets and engine defaults used in the project.

## License

See **`LICENSE`** (MIT).
