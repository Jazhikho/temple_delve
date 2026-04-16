# Project Structure

This document highlights the important files and folders used by the playable Godot project. It is intentionally focused on game-relevant content and excludes generated editor/cache files such as `.godot/` data and C# `.uid` companions.

## Directory Overview

```text
temple_delve/
├── project.godot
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
│   ├── Sandbox.tscn
│   ├── AnalysisSandbox.tscn
│   ├── Player.tscn
│   ├── Translator.tscn
│   ├── AnalysisWorkstation/
│   │   ├── AnalysisStage.tscn
│   │   ├── AnalysisWorkstation.tscn
│   │   ├── ObjectViewer3D.tscn
│   │   ├── ScanTagPanel.tscn
│   │   └── SourceListPanel.tscn
│   ├── Objects/
│   │   ├── Book1.tscn
│   │   ├── OpenBook1.tscn
│   │   └── Table1.tscn
│   └── UI/
│       ├── CandidatePanel.tscn
│       ├── HUD.tscn
│       ├── Inscription.tscn
│       ├── LibraryPanel.tscn
│       └── Token.tscn
└── Scripts/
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
    ├── Temp/
    │   ├── AnalysisSandbox.cs
    │   └── TestPickupDisplay.cs
    └── UI/
        ├── CandidatePanel.cs
        ├── ExaminePanel.cs
        ├── HUD.cs
        ├── InteractionPrompt.cs
        ├── InventoryUI.cs
        └── LibraryPanel.cs
```

## Important Root Files

- `project.godot` - Main Godot project configuration, including the main run scene and engine settings.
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

- `Scenes/Sandbox.tscn` - Current main playable sandbox scene.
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
- `Scenes/Objects/OpenBook1.tscn` - World object scene for an open book prop.
- `Scenes/Objects/Table1.tscn` - World object scene for a table prop.

## Important Scripts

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

- `Scripts/Temp/` currently contains temporary or experimental scripts and is not part of the core structure documented above.
- Generated engine/editor files under `.godot/` are intentionally omitted from this overview.
