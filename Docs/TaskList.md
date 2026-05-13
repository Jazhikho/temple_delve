# Task list

---

## Current slice focus

This section defines the **next small, narrow backlog** for the current milestone: one playable sacred field site with translation as the primary showcase. Items below are the immediate target; the rest of the document remains the broader backlog for later slices.

- [ ] Write a **slice brief** for `Contact Shrine / Memorial Court`: arrival fantasy, start-to-finish route, ending beat, and what the player should understand by the end.
- [ ] Define the **field-only translation contract**: vocabulary count, confidence states used in this slice, how hypotheses are entered, and how revision works without institute comparison.
- [ ] Define the site's **teaching set**: 2 to 3 inscriptions, 1 inspectable object, 1 architecture-text clue, and which repeated tokens each one teaches.
- [ ] Author the sacred site's **critical path traversal**: one climb, one balance section, one squeeze / tight passage, and one close-inspection reveal, each tied to a clue rather than movement for its own sake.
- [ ] Implement a **field notebook MVP**: inscription capture, object note, hypothesis note, and unresolved-question entry types only.
- [ ] Implement **inspection readability** for the slice: camera framing, zoom, and clear distinction between observed text and current hypothesis.
- [ ] Create the first pass of the **translation UI flow**: select token, assign hypothesis, review current guess, and see repeated uses across the level.
- [ ] Build the sacred site as a **playable level** with a complete start, mid-level discovery beat, and closing vista / note that establishes the ancient-language mystery.
- [ ] Add a **field-only acceptance checklist** and smoke test path for this slice.

---

## Design

### Narrative, tone, and endings (GDD 1.01)

- [ ] Choose and document the **core myth / sacred narrative placeholder** (one focal taboo, term, route, or separation story) for the vertical slice; specify how layers are revealed without a single “religion disproved” beat.
- [ ] **Pressure cast** for the slice: which NPC roles from the GDD (custodian, elder, mentor, reformist, bureaucrat, desecration-fear believer, skeptical scholar, “publish at any cost”) appear, and what each wants from Tera’s disclosures.
- [ ] **Predecessor scholar note chain** for the slice: define what the buried / missing institute scholar discovered, where their notes surface, and how they expose archival distortion without replacing player interpretation.
- [ ] **Ending axes** design: map player-visible outcomes to GDD victory logic—what Tera concludes, how confidently she speaks, what she reveals, to whom, when—plus stances (corrective scholar, custodian, destabilizer, collaborative synthesis) without reducing stakes to faction legitimacy or war verdict.
- [ ] **Writing pass** against GDD **non-goals**: no “superstition vs science” framing, no automatic emancipation through truth, no simple ownership claim over the past; audit placeholder strings and early VO/script outlines.

### Sites, pacing, and return visits

- [ ] **Site briefs** for each major location using the GDD rule: ancient function, present meaning to descendants, how and why they diverged (include Site 4 domestic / mixed continuity and institute-as-distorting-archive).
- [ ] **Revisit beats**: authored “new read” moments when returning with translation, artifact, or oral-comparison knowledge—not only new pickups.
- [ ] Align **region map / site IDs** with GDD working titles when art direction locks (e.g. legacy `FrontierWatch` data vs current five-site ladder).

### Player-facing systems (paper design before scope creep)

- [ ] **Translation confidence** player contract: names (Unknown → Contested), when the world reacts to confidence, and how contested readings surface in UI and NPC reactivity.
- [ ] **Artifact inspection** cue vocabulary: wear, repair, residue, reuse, sacralization-over-time—what the player can infer at a glance vs only after comparison.
- [ ] **Oral and Ritual Analysis Module** spec: which phrase types exist (prayer, chant, place-name, taboo speech, ritual formula), explicit **no auto-solve** rule, and how patterns are surfaced without forcing a single reading.
- [ ] **Workstation** flows beyond scan compare: ritual vs inscriptional lines, institute legacy gloss vs descendant usage, mapping sacred routes to older civic/funerary geography (what is MVP for slice vs later).
- [ ] **Pause / modal behavior** design doc: which overlays freeze physics, which pause the whole tree, audio behavior (`PauseMenu` vs inventory vs future journal)—so engineering implements one coherent rule.

### Opposition and pressure (non-combat)

- [ ] **Interpretive opposition** beats: how custodial, bureaucratic, and communal pushback escalates when findings threaten sacred narrative (not only permit denial).

---

## Art

### Character (Tera)

- [ ] **Tera** final or slice-quality model and materials (prototype mesh remains placeholder until this lands).
- [ ] **AnimationTree** or state machine for locomotion blend; additive inspection poses (tablet, note-taking).
- [ ] **Prop attachment** points or IK for field lamp and journal device.

### Environments and props

- [ ] **Institute** scene: collision-complete shell, lighting pass, replace placeholder geo; visual read of “neglected archive that misfiled living continuity” (folklore shelves, decontextualized sacred objects as display pieces—per GDD).
- [ ] **Field sites** per milestone: modular kits, hero inscriptions, decals, authored lighting for Sites 1–5 as they enter production order.
- [ ] **Living sacred geography** readability for Site 1 (approach route, memorial layering, colonial intervention visible in stonework).

### Audio (assets and mixing targets)

- [ ] **Footstep** material map and asset set (surface → clip) once floor tags exist in sites.
- [ ] **Reverb** profiles per major interior (chamber size presets).
- [ ] **Wartime one-shots** (distant flyover, etc.) as optional layers tied to **war pressure** tier when that system exists.

---

## Programming

### Session, flow, and transitions

- [ ] **Scene transition API** polish: standardized fade/cut/load hooks beyond current `TransitScreen` + `ChangeSceneToFile` (teardown, input mode, error handling).
- [ ] **Journal / analysis / inventory** integration with a single **pause policy** (see Design doc)—implement and test edge cases (e.g. pause while UI open).

### Player and camera

- [ ] **Coyote time / jump buffer** policy: implement or explicitly omit and document in player controller.
- [ ] **Squeeze** passages (capsule or animation) with trigger volumes.
- [ ] **Crouch** mode if required for inspection or low passages (parkour duck/slide is not general crouch).
- [ ] **Camera collision** pull-in (`SpringArm3D` or probe) to prevent wall clipping; smoothing to reduce jitter.
- [ ] **Inspection camera** sub-state: blend weights, look-at target, zoom limits (examining already excludes `LockBodyYaw` on main rig).
- [ ] **Inscription framing** helper (AABB or markers) for readable composition.
- [ ] **Optional** separate mouse sensitivity for exploration vs inspection.
- [ ] **Accessibility**: camera shake reduction option wired to any procedural shake sources.

### Interaction and world metadata

- [ ] **Use-in-world** pipeline if design needs it (place tablet on stand, etc.)—generic `Use` channel or typed behaviors beyond `Interactable.Activated`.
- [ ] **Interactable metadata** contract: `interaction_id`, `text_group_id`, `site_id`, `clue_tags` (resource or frozen dictionary shape)—today pickup uses `DisplayName` / `Description` / `ItemId` only.

### Language, knowledge, and gating

- [ ] **`TranslationConfidence`** enum aligned to GDD: Unknown, Speculative, Likely, Confirmed, Contested.
- [ ] **Translation group** authoring model: data-driven grouping for related glyphs / terms / teaching clusters so unlock and comparison logic does not live only in scene scripts.
- [ ] **`TermHypothesis`** (or equivalent) with `lexicon_entry_id`, gloss, confidence, site/tick provenance—move beyond raw `Dictionary` glyph → string in `PlayerKnowledge` when ready.
- [ ] **Hypothesis CRUD**: revise confidence, mark contested, no silent deletion (respect “no punitive wipe” save policy).
- [ ] **Evaluator** service: given knowledge + inscription, produce display string (known gloss vs unknown glyph); centralize what `Token` / `Inscription` do ad hoc today.
- [ ] **Cross-link** model: optional many-to-many between inscriptions and archive records for journal graph edges.

### Journal, archive UI, and workstation

- [ ] **`JournalEntry`** model with discriminant (inscription capture, note, map pin, unresolved question, link edge, etc.).
- [ ] **`ArchiveRecord`** resource / DTO + authoring workflow for institute notes, oral fragments, colonial records, and predecessor-scholar material; make them linkable from journal and workstation views.
- [ ] **Inscription capture** entries: snapshot text, `site_id`, anchor/transform, timestamp.
- [ ] **Journal repository** in save DTO: stable ordering, unique ids, filters (site, term, object type, confidence, unresolved, narrative thread), substring search, manual **link** edges.
- [ ] **Three-way** text styling in detail views: observed raw, institute legacy translation, Tera hypothesis.
- [ ] **Oral and Ritual Analysis Module** implementation: data model + UI that surfaces patterns only—**no** automatic “correct answer” output (follow Design spec).

### Inspection gameplay

- [ ] **Zoom** axis active only in inspection where appropriate.
- [ ] **Rotating inspection light** rig with input.
- [ ] **Note pin** action creating a journal entry linked to inspection id.

### Hub and strategic layer

- [ ] **Institute gameplay hooks**: archive terminal or desk opens correct journal/archive tab; optional **mission board** or objective provider from flags.
- [ ] **Rest / save anchors**: decide institute and expedition rest-point behavior, then wire diegetic save points if the GDD save policy is kept instead of pause-menu-only saving.
- [ ] **Site lead / dependency** definitions: data-driven archive leads, translation gates, permit requirements, route-safety requirements, and unlock reasons for travel progression.
- [ ] **Travel resolver** expansion: permits, war blocks, standardized deny reason/message (`CanTravelTo` today: availability + route blocked only).
- [ ] **Return-to-hub** flow polish from expedition scenes (consistent with `SiteManager.TravelTo`).

### Time, atmosphere, and narrative flags

- [ ] **`TimePhase`** or expedition counter for authored beats (no wall-clock sim required).
- [ ] **War pressure** tier driving travel denials and optional audio one-shots (amplifier, not primary conflict—per GDD).
- [ ] **`TimeOfDayPreset`** resource and hooks from narrative flags (institute morning, site dusk, etc.).
- [ ] **`WeatherPreset`** or equivalent authored exterior states tied to mood, audio, and route-safety messaging; keep weather atmospheric rather than systemic survival.
- [ ] **Typed or generated `StoryFlags`** access: known keys in one module to avoid string drift; optional journal log on important mutations.
- [ ] **Endgame choice** data: publication / suppression / staged release / entrusted transfer / collaborative synthesis paths + resolution handler.
- [ ] **Ending scoring** inputs (evidence completeness, hypothesis metrics, harm counters—define tables or formulas).
- [ ] **Credits or stinger** scene from resolution handler.

### World state and tools

- [ ] **Interactable repeat rules** metadata (one-shot vs repeatable) aligned with `WorldState` moved/removed objects.
- [ ] **Inscription read tracking** distinct from physical pickup if wall reads must persist separately from `PlayerKnowledge.Found`.
- [ ] **Field lamp** toggle and optional limits; lamp modes or scanner post-process MVP.
- [ ] **Journal device** quick-open binding and character animation cue.
- [ ] **Sample kit** flow (residue → journal note) or stub behind flag.
- [ ] **Climbing gear** gate flag checked by climb volumes.
- [ ] **Emergency deterrent** single action with long cooldown (no upgrade tree).

### Hazards and human blockers

- [ ] **Environmental hazard** bases: damage volume, crush, falling prop triggers.
- [ ] **Human blocker** placeholder: patrol + halt interaction (no full combat loop unless scoped).
- [ ] **Optional** stealth-lite detection for ruin looters—only if slice includes it.

### Character tech (integration)

- [ ] **Lip sync vs portrait** decision; minimal path is subtitle-only if agreed.

### Audio code

- [ ] Extend **`AudioState`** coverage beyond Silence / Explore / Menu (e.g. tension, inspection) and wire from session / player FSM.

### UI shell, settings, accessibility

- [ ] **Gameplay settings** resource + persistence: mouse sensitivity, invert Y, FOV, subtitles, text scale, UI opacity, camera shake reduction, remapping data (audio buses already persist separately).
- [ ] **Remap UI** over Godot `InputMap` or curated action list.
- [ ] **Subtitle panel** with speaker name + queue for future VO.
- [ ] **Optional guidance cues** setting and hooks (route reminder, clue nudge, objective highlight) aligned with GDD accessibility appendix.
- [ ] **Controller focus** navigation on journal, workstation, and menus if gamepad is in slice scope.

### Save, load, and tools

- [ ] **Extend save DTOs** when journal, oral module, and settings grow beyond current `PlayerSaveData` / flags / site states.
- [ ] **Save schema migration** path (today: exact `Version` match rejects older files).
- [ ] **Document load policy**: translation and knowledge are never cleared on load except explicit player/dev reset.
- [ ] **Debug overlay**: `site_id`, interaction ids, flag dump.
- [ ] **Translation debugger**: force hypothesis, simulate reads, print evaluator output.
- [ ] **Inscription lint**: every `InscriptionData` referenced or reported orphan.
- [ ] **Optional** flag reachability automation.

### Rendering and performance (code-side)

- [ ] **Occluder / portal** policy doc for artists.
- [ ] **Import / LOD** checklist or script for hero meshes.
- [ ] **Layer mask** contract: camera culling vs character vs interactable.
- [ ] **Water** volume budget guard in debug (per GDD rarity).

---

## Production

- [ ] **Author scene-flow diagram**: boot → menu → load/new → hub or resume site → expedition → return (reference actual `GameManager` + `SiteManager` behavior).
- [ ] **Build / smoke checklist**: open project, run boot scene, no C# errors—manual gate or CI first step.
- [ ] **Current vertical slice acceptance** (field demo): one sacred field site playable start-to-finish; traversal touches climb, balance, squeeze, and close inspection; ≥3 clue encounters across inscription / object / architecture; player can assign and revise translation hypotheses in-level; field notebook captures findings; end beat establishes the ancient-language mystery without requiring institute comparison.

---

## Maintenance

When a Programming item ships, remove it from this list and optionally log the version in `VERSION.md` per project workflow. When Design decisions land, link the doc or section (e.g. GDD appendix) so Art and Programming do not fork.
