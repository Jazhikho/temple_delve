# Task list 

---

## 0. Project shell and conventions

- [ ] Freeze **target Godot 4.6 .NET** and document engine upgrade policy in repo notes.
- [ ] Add **project naming / folder conventions** document (or enforce in reviews) for scenes, scripts, and resources.
- [ ] Define **one main gameplay scene flow**: boot → menu (optional) → hub or last save → site load → return.
- [ ] Add **build/smoke checklist** (open project, run main scene, no script errors) for CI or manual gate.

---

## 1. Core application and scene flow

- [ ] Implement or designate a **game/session coordinator** (autoload or root node) that owns run mode (hub, expedition, UI modal stack).
- [ ] Implement **scene transition API** (fade or cut) with load of packed hub/site scenes and teardown of previous world.
- [ ] Implement **pause stack** (journal open pauses world vs audio-only) and document the rule.
- [ ] Wire **main scene** in `project.godot` to the intended boot flow (not a permanent sandbox unless that is intentional).

---

## 2. Player entity and locomotion

- [x] Single **player CharacterBody3D** (or agreed type) as the only playable pawn. (`PlayerController.cs`)
- [x] **Walk and sprint** speeds driven from exported fields or resource; sprint gated by stamina if design requires it. (`PlayerController`, `GroundedState`, `PlayerStamina`)
- [x] **Jump** with gravity aligned to project physics settings. (`GroundedState`, `ProjectSettings` gravity)
- [ ] **Coyote time / jump buffer** policy (explicit on or off, documented).
- [x] **Climb** state: entry rules (ledge detect), exit rules, climb speed, fall-off. (`ClimbingState`, `GroundedState` / `AirborneState` entry)
- [x] **Mantle** or **ledge pull-up** if distinct from vertical climb in design. (`MantlingState`)
- [x] **Hang / traverse** on ledges if in vertical slice scope. (`HangingState`)
- [x] **Balance** traversal mode (beam, narrow mesh) with fall rules. (`BalancingState`, `PlayerController.IsOnNarrowSurface`)
- [ ] **Squeeze** passage mode (capsule or animation-driven) with trigger volumes.
- [ ] **Crouch** if required for inspection or low passages. (`ParkourState` duck/slide is not a general crouch mode.)
- [x] **Interaction ray or shape** from camera or chest bone; max distance and mask in one place. (`InteractionManager` as `Area3D` + shape on player; forward cone scoring in `_PhysicsProcess`)
- [x] **Stamina** resource: drain, regen, UI hook (if GDD stamina applies to sprint/climb). (`PlayerStamina`, `HUD` stamina bar)

---

## 3. Camera system

- [x] **Third-person orbit camera** behind the player with mouse yaw/pitch. (`PlayerCamera.cs`, `CameraPivot` / `Camera3D` in `Player.tscn`)
- [ ] **Collision pull-in** for the view (e.g. `SpringArm3D` or probe-based push-in) so walls do not clip the camera.
- [ ] **Camera collision smoothing** so geometry does not jitter the view.
- [x] **Default FOV** in agreed band (high 60s–low 70s); expose on player/camera node. (`Player.tscn` `Camera3D` `fov = 70`)
- [ ] **Inspection camera** sub-state: blend weight, look-at target, optional zoom limits. (Examining uses same rig; `LockBodyYaw` excludes `Examining`)
- [ ] **Framing helper** for inscription bounds (fit AABB or manual markers in scene).
- [ ] **Separate sensitivity** for exploration vs inspection if needed.
- [ ] **Reduce camera shake** option that dampens or disables procedural shake sources.

---

## 4. Interaction system

- [x] **Interactable** contract: `CanInteract`, `Interact`, optional `Focus`/`Blur` for prompts. (`WorldObject`: `CanAct`, `Act`; `Interactable` / `PickupItem` / `Examinable`)
- [x] **InteractionManager** (or equivalent) centralizes current target, priority queue, and input action. (`InteractionManager.cs` + `GroundedState` interact input)
- [x] **Prompt UI** widget bound to manager (show key, short string). (`InteractionPrompt.cs`)
- [x] **Examinable** path opens inspection UI without destroying world stream. (`ExaminingState` + `ExaminePanel`)
- [x] **Pickup** path with inventory handoff and world despawn or hide. (`PickupItem` + `PlayerInventory`)
- [ ] **Use-in-world** actions (e.g. place tablet on stand) if design needs them—one generic `Use` channel or per-type scripts. (`Interactable` emits `Activated`; no generic `Use` pipeline beyond that)
- [ ] **Consistent metadata** on interactables: `interaction_id`, `text_group_id`, `site_id`, `clue_tags` (resource or dictionary shape frozen in code review). (`DisplayName` / `Description` / `ItemId` on pickup only)

---

## 5. Language data layer

- [x] **`LexiconEntry`** resource (or record): surface form, internal id, optional gloss fields, flags. (`LexiconEntry.cs` — word + tags)
- [x] **`Lexicon`** aggregate resource listing entries; load at run start. (`Lexicon.cs`, `Data/lexicon.tres`)
- [x] **`InscriptionData`** resource: ordered tokens, links to `LexiconEntry` ids, optional `known_at_start` flags. (`InscriptionData` — id, title, glyphs, context tags; tokens are glyph strings)
- [x] **`InscriptionLibrary`** (or catalog) resource mapping inscription id → data. (`InscriptionLibrary.cs`, `Data/library.tres`)
- [ ] **`TranslationConfidence`** enum: Unknown, Speculative, Likely, Confirmed, Contested (names aligned to GDD).
- [ ] **`TermHypothesis`** record: `lexicon_entry_id`, player gloss string, confidence, last updated site/tick. (Guesses are `Dictionary` glyph → string in `PlayerKnowledge` only)
- [x] **`PlayerKnowledge`** / runtime model holding hypotheses and discovered inscription ids. (`PlayerKnowledge.cs`)
- [ ] **Hypothesis CRUD API**: add, revise confidence, mark contested, never hard-delete without explicit player action (respect “no punitive wipe” rule in save policy).
- [ ] **Evaluator**: given knowledge + inscription, produce display string (known gloss vs unknown glyph). (Per-token UI in `Token` / `Inscription` approximates this; no central evaluator type)
- [ ] **Cross-link table**: optional many-to-many between inscriptions and archive records for journal graph.

---

## 6. Journal and archive UI (data + presentation)

- [ ] **`JournalEntry`** base type (class_id or enum discriminant + payload).
- [ ] **Inscription capture entry**: snapshot of rendered text, source `site_id`, `transform` or anchor name, timestamp.
- [x] **Object record entry**: mesh id, description text, photo slot optional. (`PlayerScanLibrary.ScanEntry` stores id/name/description/thumbnail/preview mesh)
- [ ] **Freeform note entry** and **map note entry** types.
- [ ] **Unresolved question** entry type or tag on other entries.
- [ ] **Journal repository** (list on autoload or in save DTO) with stable ordering and unique ids per entry.
- [x] **Journal screen** scene: list/detail split or tabbed layout. (Minimal: `LibraryPanel` lists inscriptions + `Inscription` detail; see `Scenes/UI` / translator flow)
- [ ] **Filter controls**: by site, term, object type, confidence, unresolved flag, narrative thread id.
- [ ] **Search** by substring on notes and captured text.
- [ ] **Link UI** to connect two entries; store edge list in save data.
- [ ] **Three-way text styling** in detail pane: observed raw, institute legacy translation, Tera hypothesis (separate labels/styles).
- [x] **Lexicon panel** bound to `PlayerKnowledge` (sort, filter, edit hypothesis). (`LibraryPanel` + `CandidatePanel` + `Inscription` / `Token` — edit via candidate choice → `SetGuess`)
- [x] **Candidate / translation workspace** UI if design uses token-drag or slot UI—wire to hypothesis API. (`CandidatePanel.cs`)

---

## 7. Inspection mode (gameplay + UI)

- [x] **Inspection state** on player FSM: movement locked or restricted, camera blended. (`ExaminingState` freezes velocity; no separate camera blend)
- [x] **Inspection target** reference (Node3D or SubViewport target) for framed object. (`WorldObject` target on state)
- [ ] **Zoom** input axis bound in inspection only.
- [ ] **Rotating light** rig (SpotLight3D parented to pivot) with input.
- [ ] **Note pin** action creates journal entry linked to this inspection id.
- [x] **Exit inspection** input and escape from modal stack without corrupting camera. (`ui_cancel` → `Grounded`; `ExaminePanel` hides)

---

## 8. Hub (Institute) gameplay systems

- [ ] **Institute scene** shell with collision, lighting pass, and placeholder geo replaced per art milestone.
- [ ] **Archive terminal or desk interaction** that opens journal on archive tab with institute filter.
- [x] **Object comparison** UI or table (two slots, show fields diff) if in scope for slice. (`AnalysisWorkstation` compare mode with Stage A/B + tag match summary)
- [ ] **Mission planning board** or simple **next objective** provider driven by story flags.
- [ ] **Rest / save station** volume at institute triggering manual save UI.

---

## 9. Strategic travel and region graph

- [ ] **`RegionSiteDef`** resource: `site_id`, display name, scene path, unlock requirements expression.
- [ ] **`TravelNetwork`** resource listing edges (site ↔ hub, site ↔ site) and active flags.
- [ ] **Region map UI** (2D) or **transit menu** listing destinations with lock reasons.
- [ ] **Travel resolver**: evaluate permits, war blocks, story flags; return allowed / denied + message code.
- [ ] **Load site scene** on confirm; persist return portal to hub.
- [ ] **Transit beat** optional: short non-playable sequence or fade with narrative text—data-driven string table.

---

## 10. Time, war pressure, and authored lighting states

- [ ] **`TimePhase`** or int counter for “expedition number” / story phase (no wall clock required).
- [ ] **War pressure level** int or enum driving travel denials and ambient audio tier.
- [ ] **`TimeOfDayPreset`** resource (direction, color, exposure) applied to world environment on beat change.
- [ ] **Hook** from narrative flags to apply preset (institute morning, site dusk, etc.).

---

## 11. Narrative and progression flags

- [ ] **`StoryFlags`** dictionary or typed container with **known keys** in one source file (no string typos across scenes).
- [ ] **Flag mutation API** with optional **journal log** entry on important changes.
- [ ] **Endgame choice** data: publication / suppression / staged release / entrusted transfer as enum + resolution handler.
- [ ] **Ending scoring** inputs: evidence completeness, hypothesis accuracy metrics, harm counters—define formulas or tables.
- [ ] **Credits or stinger** scene triggered from resolution handler.

---

## 12. Site content and world state

- [ ] **`SiteState`** per site id: opened doors, moved objects, read inscriptions bitfield or explicit list.
- [ ] **Serialize** `SiteState` into save DTO.
- [ ] **Apply** `SiteState` on site load (hide collected pickups, show opened doors).
- [ ] **One-shot interactables** vs repeatable—metadata on interactable.
- [ ] **Inscription read tracking** separate from physical pickup for wall text.

---

## 13. Tools (gameplay systems)

- [ ] **Field lamp** toggle with battery or cooldown if design requires limits.
- [ ] **Lamp modes** (white, narrow, wide) or **scanner post-process** toggle—implement minimal viable mode first.
- [ ] **Journal device** quick-open binding and animation cue on character.
- [ ] **Sample kit** UI flow (inspect residue → append journal note) if in slice; else stub behind flag.
- [ ] **Climbing gear** gate: boolean player flag checked by climb volumes.
- [ ] **Emergency deterrent** single action (stun, noise, flash) with long cooldown—no upgrade tree.

---

## 14. Opposition and hazards (non-core-combat)

- [ ] **Environmental hazard** base: damage volume, crush volume, falling prop trigger.
- [ ] **AI or scripted human blocker** placeholder with patrol and “halt player” interaction (no full combat loop unless scoped).
- [ ] **Detection radius** optional for stealth-lite escape from ruin looters—only if slice includes it.

---

## 15. Characters and animation (technical)

- [ ] **Tera** imported model with materials; one default outfit. (Prototype mesh in scene; not final character pass)
- [ ] **AnimationTree** or state machine for locomotion blend.
- [ ] **Additive inspection** animations (look tablet, write note).
- [ ] **IK or attachment** points for lamp and journal prop.
- [ ] **Lip sync or static portrait** decision for NPC conversations—implement minimal (subtitle-only counts as done if agreed).

---

## 16. Audio systems

- [ ] **Music bus** and **ambience bus** layout in default audio layout.
- [ ] **Music state machine** (explore, tension, inspection, silence) driven by game coordinator.
- [ ] **Footstep** surface detector (ray to floor material → event table).
- [ ] **Reverb areas** (Area3D) for chamber size presets per site.
- [ ] **Wartime one-shots** (distant flyover) triggered from war pressure changes.

---

## 17. UI shell and accessibility

- [ ] **Main menu** scene: new game, continue, settings, quit.
- [ ] **Settings resource** persisted: mouse sensitivity, invert Y, FOV override, subtitles on/off, text scale, UI opacity, camera shake reduction, input remap map.
- [ ] **Remap UI** reading Godot InputMap or custom action list.
- [ ] **Subtitle panel** with speaker name and text chunk queue for VO or future VO.
- [ ] **Controller focus** navigation on journal and menus (if gamepad supported in slice).

---

## 18. Save and load (engineering)

- [ ] **Save file format version** integer at file start.
- [ ] **`SaveGameDto`** plain class or Godot resource holding all persisted slices: flags, knowledge, journal, site states, player transform, region state, settings mirror.
- [ ] **JSON or binary serializer** (pick one; document path and extension).
- [ ] **Autosave** on hub entry, on site exit, on major flag change—debounced.
- [ ] **Manual save** RPC from rest stations.
- [ ] **Load validation**: unknown version → migrate or show error with path.
- [ ] **Explicit policy**: loading never clears translation hypotheses unless player uses a dedicated “reset progress” dev tool.

---

## 19. Debug and content tools (internal)

- [ ] **Debug overlay** toggle: show `site_id`, interaction ids, flag dump.
- [ ] **Translation debugger** panel: force-set hypothesis, simulate inscription read, print evaluator output.
- [ ] **Inscription lint** pass: every `InscriptionData` in library referenced by at least one scene marker or reported orphan.
- [ ] **Flag reachability** test scene listing impossible orders (optional automation later).

---

## 20. Rendering and performance hooks (code-side)

- [ ] **Occluder nodes** or manual portal policy documented for artists.
- [ ] **Import settings** script or checklist for hero meshes (generate LODs where applicable).
- [ ] **Layer names** contract for camera culling masks vs character vs interactable.
- [ ] **Water volumes** limited to tagged areas; code guard warns if count exceeds budget in debug.

---

## 21. Vertical slice acceptance (systems demo)

- [ ] **One institute scene** loadable from boot with hub coordinator.
- [ ] **One field site** reachable via travel UI and returnable to hub.
- [ ] **At least three interactables** demonstrating: examine, pickup, inscription read → journal capture.
- [ ] **One translation puzzle** gate (door or terminal) solved only by setting hypothesis confidence to threshold.
- [ ] **Save mid-site, quit, load** restores journal, flags, site state, and player position.