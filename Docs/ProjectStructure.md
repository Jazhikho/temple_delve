# Project Structure

This document highlights the important files and folders used by the playable Godot project. It is intentionally focused on game-relevant content and excludes generated editor/cache files such as `.godot/` data and C# `.uid` companions.

## Directory Overview

```text
temple_delve/
├── project.godot
├── default_bus_layout.tres
├── README.md
├── LICENSE
├── Assets/
│   ├── book1/
│   ├── bookshelf1/
│   ├── openbook1/
│   └── table1/
├── Data/
│   ├── lexicon.tres
│   ├── library.tres
│   ├── player_knowledge.tres
│   ├── Audio/
│   │   ├── AudioStateLibrary.tres
│   │   ├── DefaultAudioSettings.tres
│   │   ├── ExploreState.tres
│   │   ├── MenuState.tres
│   │   └── SilenceState.tres
│   ├── Inscriptions/
│   │   ├── hello_world.tres
│   │   ├── river_stone.tres
│   │   └── sky_temple.tres
│   └── Items/
│       ├── AncientBook.tres
│       ├── AncientTablet.tres
│       ├── GoldBar.tres
│       ├── Potion.tres
│       ├── RubyGem.tres
│       └── WoodenShield.tres
├── Docs/
│   ├── Assets.md
│   ├── GDD.md
│   ├── ProjectStructure.md
│   └── TaskList.md
├── Scenes/
│   ├── Boot.tscn
│   ├── Sandbox.tscn
│   ├── AnalysisSandbox.tscn
│   ├── Player.tscn
│   ├── Translator.tscn
│   ├── Audio/
│   │   └── AudioManager.tscn
│   ├── Core/
│   │   ├── GameManager.tscn
│   │   └── WorldFlags.tscn
│   ├── World/
│   │   ├── SiteManager.tscn
│   │   └── WorldState.tscn
│   ├── AnalysisWorkstation/
│   │   ├── AnalysisStage.tscn
│   │   ├── AnalysisWorkstation.tscn
│   │   ├── ObjectViewer3D.tscn
│   │   ├── ScanTagPanel.tscn
│   │   └── SourceListPanel.tscn
│   ├── Objects/
│   │   ├── Book1.tscn
│   │   ├── DroppedPickup.tscn
│   │   ├── OpenBook1.tscn
│   │   └── Table1.tscn
│   └── UI/
│       ├── AudioSettingsMenu.tscn
│       ├── CandidatePanel.tscn
│       ├── HUD.tscn
│       ├── Inscription.tscn
│       ├── LibraryPanel.tscn
│       ├── PauseMenu.tscn
│       ├── SaveLoadMenu.tscn
│       └── Token.tscn
└── Scripts/
    ├── Core/
    │   ├── GameManager.cs
    │   ├── InventoryItemSave.cs
    │   ├── ObjectStateRecordSave.cs
    │   ├── PlayerSaveData.cs
    │   ├── PropertyBagEntry.cs
    │   ├── SaveData.cs
    │   ├── SaveMetadata.cs
    │   ├── SaveSystem.cs
    │   ├── ScanSave.cs
    │   ├── SiteStateSave.cs
    │   ├── SpawnedItemRecordSave.cs
    │   ├── Vec3Save.cs
    │   └── WorldFlags.cs
    ├── Audio/
    │   ├── AudioBusName.cs
    │   ├── AudioManager.cs
    │   ├── AudioSettingsResource.cs
    │   ├── AudioState.cs
    │   ├── AudioStateConfig.cs
    │   └── AudioStateLibrary.cs
    ├── AnalysisWorkstation/
    │   ├── AnalysisStage.cs
    │   ├── AnalysisWorkstation.cs
    │   ├── ObjectViewer3D.cs
    │   ├── ScanTagCatalog.cs
    │   ├── ScanTagPanel.cs
    │   └── SourceListPanel.cs
    ├── Interaction/
    │   ├── Examinable.cs
    │   ├── Interactable.cs
    │   ├── InteractionManager.cs
    │   ├── PickupItem.cs
    │   └── WorldObject.cs
    ├── Inventory/
    │   └── ItemData.cs
    ├── Language/
    │   ├── Inscription.cs
    │   ├── InscriptionData.cs
    │   ├── InscriptionLibrary.cs
    │   ├── Lexicon.cs
    │   ├── LexiconEntry.cs
    │   └── Token.cs
    ├── Player/
    │   ├── PlayerCamera.cs
    │   ├── PlayerController.cs
    │   ├── PlayerInventory.cs
    │   ├── PlayerKnowledge.cs
    │   ├── PlayerScanLibrary.cs
    │   ├── PlayerStamina.cs
    │   ├── PlayerState.cs
    │   └── States/
    │       ├── AirborneState.cs
    │       ├── BalancingState.cs
    │       ├── ClimbingState.cs
    │       ├── ExaminingState.cs
    │       ├── GroundedState.cs
    │       ├── HangingState.cs
    │       ├── InventoryState.cs
    │       ├── MantlingState.cs
    │       └── ParkourState.cs
    ├── World/
    │   ├── ObjectStateRecord.cs
    │   ├── PersistentObject.cs
    │   ├── RegionMapData.cs
    │   ├── SiteData.cs
    │   ├── SiteIdentifier.cs
    │   ├── SiteManager.cs
    │   ├── SiteState.cs
    │   ├── SpawnedItemRecord.cs
    │   ├── TransitRoute.cs
    │   └── WorldState.cs
    ├── Temp/
    │   ├── AnalysisSandbox.cs
    │   └── TestPickupDisplay.cs
    └── UI/
        ├── AudioSettingsMenu.cs
        ├── BootMenu.cs
        ├── CandidatePanel.cs
        ├── ExaminePanel.cs
        ├── HUD.cs
        ├── InteractionPrompt.cs
        ├── InventoryUI.cs
        ├── LibraryPanel.cs
        ├── PauseMenu.cs
        └── SaveLoadMenu.cs
```

## Important Root Files

- `project.godot` - Main Godot project configuration, including the main run scene (`Boot.tscn`), autoloads (`WorldFlags`, `AudioManager`, `SiteManager`, `WorldState`, `GameManager`), `application/config/version`, `application/config/auto_accept_quit`, the `toggle_pause` input action, and engine settings.
- `default_bus_layout.tres` - Project-wide audio buses (`Master`, `Music`, `Ambience`, `SFX`). Godot loads this automatically from the project root.
- `README.md` - Setup instructions, controls, and a high-level repository overview.
- `LICENSE` - Repository license information.

## Important Data Files

- `Data/lexicon.tres` - Core lexicon resource for translation and discovered meanings.
- `Data/library.tres` - Inscription library used by the translation and analysis systems.
- `Data/player_knowledge.tres` - Stored player knowledge/progression data resource.
- `Data/Inscriptions/hello_world.tres` - Sample inscription data resource.
- `Data/Inscriptions/river_stone.tres` - Inscription content for a world artifact.
- `Data/Inscriptions/sky_temple.tres` - Inscription content tied to temple exploration.
- `Data/Items/AncientBook.tres` - Item definition for an examinable collectible.
- `Data/Items/AncientTablet.tres` - Item definition for a translation-themed artifact.
- `Data/Items/GoldBar.tres` - Item definition for loot/resource pickup.
- `Data/Items/Potion.tres` - Item definition for consumable-style content.
- `Data/Items/RubyGem.tres` - Item definition for collectible treasure.
- `Data/Items/WoodenShield.tres` - Item definition for equipment-style inventory content.

## Important Scenes

- `Scenes/Boot.tscn` - Main menu (Continue / New Game / Load / Quit); project run entry scene.
- `Scenes/Sandbox.tscn` - Playable sandbox site scene (reachable after New Game or Load).
- `Scenes/AnalysisSandbox.tscn` - Sandbox focused on analysis and translation workflows.
- `Scenes/Player.tscn` - Player scene containing movement, camera, and state-driven behavior.
- `Scenes/Translator.tscn` - Translation interface scene.
- `Scenes/AnalysisWorkstation/AnalysisWorkstation.tscn` - Main analysis workstation scene assembly.
- `Scenes/AnalysisWorkstation/AnalysisStage.tscn` - Presentation stage for analyzed objects.
- `Scenes/AnalysisWorkstation/ObjectViewer3D.tscn` - 3D preview viewport for inspected objects.
- `Scenes/AnalysisWorkstation/ScanTagPanel.tscn` - UI panel for scan tags or analysis metadata.
- `Scenes/AnalysisWorkstation/SourceListPanel.tscn` - UI panel listing analysis sources.
- `Scenes/UI/HUD.tscn` - Main in-game HUD.
- `Scenes/UI/LibraryPanel.tscn` - UI for browsing discovered entries or reference material.
- `Scenes/UI/CandidatePanel.tscn` - UI for translation candidates.
- `Scenes/UI/Inscription.tscn` - UI component for displaying inscriptions.
- `Scenes/UI/Token.tscn` - UI component for rendering language tokens.
- `Scenes/Objects/Book1.tscn` - World object scene for a book prop.
- `Scenes/Objects/DroppedPickup.tscn` - Minimal pickup root used when spawning inventory drops and revisiting sites.
- `Scenes/Objects/OpenBook1.tscn` - World object scene for an open book prop.
- `Scenes/Objects/Table1.tscn` - World object scene for a table prop.
- `Scenes/Audio/AudioManager.tscn` - Autoload: buses, music/ambience players, references `Data/Audio/AudioStateLibrary.tres` and `DefaultAudioSettings.tres`.
- `Scenes/UI/AudioSettingsMenu.tscn` - Standalone panel to tune volumes, exercise states, test pooled SFX (generated beep), and save volumes to disk.
- `Scenes/Core/GameManager.tscn` - Autoload: sessions, save/load orchestration, auto-save, pause menu, quit-save when the window closes (`auto_accept_quit` off).
- `Scenes/Core/WorldFlags.tscn` - Autoload: cross-run flag/property bag snapshots included in saves.
- `Scenes/World/SiteManager.tscn` - Autoload scene for region travel and current site tracking.
- `Scenes/World/WorldState.tscn` - Autoload scene for per-site object persistence and dropped-item records.
- `Scenes/UI/PauseMenu.tscn` - In-game pause overlay (Save / Load / Main Menu / Quit).
- `Scenes/UI/SaveLoadMenu.tscn` - Slot list for manual save and load.

## Important Scripts

### Audio

- `Scripts/Audio/AudioManager.cs` - Autoload: state-driven music/ambience (from `AudioStateLibrary`), bus volumes (`AudioSettingsResource`, persisted to `user://audio_settings.tres` on exit or via test UI), pooled SFX (`PlaySfx`), and post-`Play()` validation to catch silent playback.
- `Scripts/Audio/AudioStateConfig.cs` / `AudioStateLibrary.cs` - Resource types mapping `AudioState` to streams and per-state dB targets (`Data/Audio/*.tres`).
- `Scripts/Audio/AudioSettingsResource.cs` - Default and user volume snapshot for the four buses.
- `Scripts/Audio/AudioBusName.cs` / `AudioState.cs` - Bus name constants and state enum.

### Core (save/session)

- `Scripts/Core/SaveSystem.cs` - JSON save I/O under `user://saves/` (atomic writes; main thread resolves paths with `EnsureSaveDirectoryExists` / `SerializeToJson`; worker threads only call `WriteAtomic` with absolute paths and `System.IO`).
- `Scripts/Core/SaveData.cs` - Root save document; `TryValidateForLoad` enforces exact schema version and required sections before applying a load.
- `Scripts/Core/SaveMetadata.cs` - Sidecar metadata for slot rows; `GameManager` cross-checks metadata schema version against the save body when both exist.
- `Scripts/Core/GameManager.cs` - Session lifecycle, threaded manual/auto saves, `LoadGame` validation, pause toggle (`toggle_pause`), and `NotificationWMCloseRequest` quit-save path.
- `Scripts/Core/WorldFlags.cs` - Serializable world flags for `SaveData.Flags`.
- Other `Scripts/Core/*Save.cs` and `PropertyBagEntry.cs` - DTOs for JSON persistence.

### Player

- `Scripts/Player/PlayerController.cs` - Core player movement and gameplay controller.
- `Scripts/Player/PlayerCamera.cs` - Player camera behavior and view control.
- `Scripts/Player/PlayerInventory.cs` - Inventory ownership and item storage logic.
- `Scripts/Player/PlayerKnowledge.cs` - Tracks translation/discovery knowledge for the player.
- `Scripts/Player/PlayerScanLibrary.cs` - Handles the player's collected scan/analysis references.
- `Scripts/Player/PlayerStamina.cs` - Stamina management for movement abilities.
- `Scripts/Player/PlayerState.cs` - Base class or shared logic for player states.

### Player States

- `Scripts/Player/States/GroundedState.cs` - Standard grounded locomotion state.
- `Scripts/Player/States/AirborneState.cs` - Falling and airborne movement state.
- `Scripts/Player/States/ClimbingState.cs` - Climbing behavior state.
- `Scripts/Player/States/HangingState.cs` - Hanging/ledge hold behavior state.
- `Scripts/Player/States/MantlingState.cs` - Mantle and climb-over transition state.
- `Scripts/Player/States/ParkourState.cs` - Parkour movement behavior state.
- `Scripts/Player/States/BalancingState.cs` - Balance-focused traversal state.
- `Scripts/Player/States/ExaminingState.cs` - State used while examining world objects.
- `Scripts/Player/States/InventoryState.cs` - State used while inventory UI is active.

### World and travel

- `Scripts/World/SiteManager.cs` - Region map, travel validation, transit flow, and `TravelStarted` / `TravelCompleted` signals.
- `Scripts/World/SiteIdentifier.cs` - Declares the active site id in each site scene and notifies `WorldState` after load.
- `Scripts/World/WorldState.cs` - Per-site snapshots, removal flags, and respawn of dropped pickups across visits.
- `Scripts/World/PersistentObject.cs` - Optional component on a `Node3D` root to opt into persistence (transform, property bag, removal).
- `Scripts/World/SiteState.cs` - Runtime aggregate of `ObjectStateRecord` and `SpawnedItemRecord` entries for one site.
- `Scripts/World/ObjectStateRecord.cs` - Resource describing one persisted scene object snapshot.
- `Scripts/World/SpawnedItemRecord.cs` - Resource describing one player-dropped pickup for respawn.

### Interaction and Inventory

- `Scripts/Interaction/Interactable.cs` - Base interaction contract for world objects.
- `Scripts/Interaction/InteractionManager.cs` - Coordinates interaction detection and dispatch.
- `Scripts/Interaction/WorldObject.cs` - Shared world object behavior.
- `Scripts/Interaction/Examinable.cs` - Interaction component for examinable objects.
- `Scripts/Interaction/PickupItem.cs` - Interaction component for collectible items.
- `Scripts/Inventory/ItemData.cs` - Data definition backing inventory items.

### Language and Translation

- `Scripts/Language/Lexicon.cs` - Runtime lexicon logic and lookup behavior.
- `Scripts/Language/LexiconEntry.cs` - Individual lexicon entry representation.
- `Scripts/Language/InscriptionLibrary.cs` - Registry and access layer for inscriptions.
- `Scripts/Language/InscriptionData.cs` - Data container for inscription content.
- `Scripts/Language/Inscription.cs` - Scene/UI-side inscription behavior.
- `Scripts/Language/Token.cs` - Representation of a token or glyph element.

### Analysis Workstation

- `Scripts/AnalysisWorkstation/AnalysisWorkstation.cs` - Main controller for the analysis workstation flow.
- `Scripts/AnalysisWorkstation/AnalysisStage.cs` - Controls the presentation stage for analysis targets.
- `Scripts/AnalysisWorkstation/ObjectViewer3D.cs` - Handles 3D object preview logic.
- `Scripts/AnalysisWorkstation/ScanTagPanel.cs` - Populates scan tag UI.
- `Scripts/AnalysisWorkstation/SourceListPanel.cs` - Populates and manages analysis source UI.
- `Scripts/AnalysisWorkstation/ScanTagCatalog.cs` - Shared scan tag definitions/catalog logic.

### User Interface

- `Scripts/UI/BootMenu.cs` - Boot scene root: wires main menu buttons to `GameManager`.
- `Scripts/UI/PauseMenu.cs` - Pause overlay; pauses the scene tree and opens `SaveLoadMenu` for save or load.
- `Scripts/UI/SaveLoadMenu.cs` - Per-slot save/load/delete UI driven by `SaveSystem` metadata.
- `Scripts/UI/HUD.cs` - Main HUD behavior and wiring.
- `Scripts/UI/InteractionPrompt.cs` - Prompt shown when the player can interact.
- `Scripts/UI/InventoryUI.cs` - Inventory screen behavior.
- `Scripts/UI/LibraryPanel.cs` - UI for discovered text/library data.
- `Scripts/UI/ExaminePanel.cs` - UI shown while examining objects.
- `Scripts/UI/CandidatePanel.cs` - UI logic for choosing translation candidates.

## Supporting Assets

- `Assets/book1/` - Imported source assets for the closed book prop.
- `Assets/openbook1/` - Imported source assets for the open book prop.
- `Assets/bookshelf1/` - Imported source assets for the bookshelf prop set.
- `Assets/table1/` - Imported source assets for the table prop.

## Notes

- Assign `MusicTrack` / `AmbienceTrack` on `Data/Audio/ExploreState.tres` and `Data/Audio/MenuState.tres` when you add music and ambience assets; until then those states remain silent on those channels while still validating buses and players.
- `Scripts/Temp/` currently contains temporary or experimental scripts and is not part of the core structure documented above.
- Generated engine/editor files under `.godot/` are intentionally omitted from this overview.
