# AI Provenance Log

This file tracks significant AI-assisted contributions to the Temple Delve codebase.
Entries are added before commits that include substantial AI-generated or AI-transformed work.

---

## Policy

- AI may assist with exploration, drafting, transformation, testing, critique, formatting,
  structured ideation, refactoring suggestions, and documentation cleanup.
- AI is **not** the final authority on design decisions, scientific or realism claims,
  social framing, legal/licensing judgments, release approval, or publication/repository policy.
- Each entry must note the nature of the work and confirm human review before commit.

---

## Log

### 2026-04-19 - Starter lexicon batch and generated syllabary asset pack

**Model / tool used:** Codex (GPT-5-based coding agent) via repository document editing, scripted SVG generation, and source-reference review.

**Task purpose:** Generate the first 100 working lexical items for the ancient language and produce a starter rune asset pack for the legal mora inventory.

**Input materials used:**
- Existing `Docs/LanguageSpec.md`
- Existing `Docs/GlossInventory.md`
- User-provided rune reference sheets in chat
- watabou `RuneGeneratorOS` repository page as an inspiration reference

**What AI produced:**
- Added a first-pass 100-word lexicon batch mapped to the project's priority gloss list.
- Added a deterministic syllabary generator script at `Scripts/Language/GenerateAncientScriptAssets.py`.
- Generated starter rune SVGs, a syllabary chart, and a mora manifest in `Assets/AncientScript/`.
- Added inspiration-credit metadata in `Assets/AncientScript/CREDITS.txt` and `Docs/Assets.md`.

**What the user accepted:** Pending review.

**What the user rejected:** None.

**What the user changed:** Requested that the starter glyph set take inspiration from the provided rune sheets and cite RuneGeneratorOS as inspiration in the asset area.

**Who approved the final version:** Pending human approval.

### 2026-04-19 - Gloss inventory and grammar expansion

**Model / tool used:** Codex (GPT-5-based coding agent) via web research, synthesis, and repository document editing.

**Task purpose:** Establish a large semantic basis for the future lexicon and expand the language rules with concrete phonotactics, legal morae, cases, verb morphology, and particles.

**Input materials used:**
- SIL Semantic Domains (`semdom.org`)
- Concepticon (`concepticon.clld.org`)
- FieldWorks semantic-domain workflow documentation
- Existing `Docs/LanguageSpec.md`
- User-provided language constraints from chat

**What AI produced:**
- Expanded `Docs/LanguageSpec.md` with a phonotactic matrix, legal mora table, case system, verb template, derivational and aspect markers, and particle inventory.
- Created `Docs/GlossInventory.md` as a curated 1000+ concept bank for lexicon planning.
- Identified the first 100 high-priority glosses for early translation gameplay and inscription authoring.

**What the user accepted:** Pending review.

**What the user rejected:** None.

**What the user changed:** Requested a full semantic basis before implementation and asked for concrete grammar / morphology details.

**Who approved the final version:** Pending human approval.

### 2026-04-19 - Ancient language rules document

**Model / tool used:** Codex (GPT-5-based coding agent) via document drafting and repository editing.

**Task purpose:** Create the initial rules document for the ancient language: phonology, mora structure, grammar direction, script assumptions, and register split, to serve as the foundation for later lexicon growth.

**Input materials used:**
- User-provided language requirements from chat
- Existing `Docs/GDD.md`
- Existing repository design context

**What AI produced:**
- Created `Docs/LanguageSpec.md` as a living language specification.
- Locked the current phonology, syllable constraints, script assumptions, grammar direction, and civic / sacred register relationship.
- Added explicit “locked vs not yet locked” sections to keep future expansion controlled.

**What the user accepted:** Pending review.

**What the user rejected:** None.

**What the user changed:** Selected the recommended vowel and consonant inventory, mora structure, register model, and grammar direction from the earlier proposal.

**Who approved the final version:** Pending human approval.

### 2026-04-19 - Sacred-site-first slice contract and focused backlog rewrite

**Model / tool used:** Codex (GPT-5-based coding agent) via local repository inspection and document editing.

**Task purpose:** Rewrite the current vertical slice around a single sacred field site and translation-first gameplay, then add a narrowly scoped immediate backlog.

**Input materials used:**
- `Docs/GDD.md`
- `Docs/TaskList.md`
- Prior slice contract drafted in chat
- Current repository structure and backlog state

**What AI produced:**
- Added a sacred-site-first current vertical slice target to `Docs/GDD.md`.
- Adjusted narrative framing so the first slice stops at “this site is linked to the ancient past” rather than broader continuity revelations.
- Added a short `Current slice focus` backlog to `Docs/TaskList.md`.
- Replaced the old institute-first vertical slice acceptance item with a field-only acceptance target.

**What the user accepted:** Pending review.

**What the user rejected:** Previous wider institute-first slice framing.

**What the user changed:** Requested that institute comparison and revisit beats be deferred to the next slice.

**Who approved the final version:** Pending human approval.

### 2026-04-19 - Task list audit against GDD and current codebase

**Model / tool used:** Codex (GPT-5-based coding agent) via local repository inspection and document editing.

**Task purpose:** Audit `Docs/TaskList.md` against `Docs/GDD.md`, repo governance docs, and the current Godot/C# implementation; remove already-complete tracked tasks and add missing GDD-implied work.

**Input materials used:**
- `Docs/GDD.md`
- `Docs/TaskList.md`
- `Docs/ProjectStructure.md`
- `AGENTS.md`
- Current `Scripts/`, `Scenes/`, and `Data/` tree

**What AI produced:**
- Removed completed production tasks already covered by `AGENTS.md` and `ProjectStructure.md`.
- Added untracked tasks for predecessor-scholar narrative content, translation groups, archive records, site lead/dependency data, expedition rest/save anchors, authored weather states, and optional guidance cues.
- Prepared a structured next-steps recommendation based on the updated list.

**What the user accepted:** Pending review.

**What the user rejected:** None.

**What the user changed:** None recorded in this entry.

**Who approved the final version:** Pending human approval.

### 2026-04-19 - Review follow-up fixes and test runner setup

**Scope:** Addressed code review findings in persistence and test infrastructure.

**Input materials used:**
- Existing repository source files.
- Review findings for `PropertyBagEntry` and `TestRunner`.

**What AI produced:**
- Fixed `PropertyBagEntry.ToVariant` to preserve 64-bit integer values.
- Added a regression test covering 64-bit integer round-trip behavior.
- Reworked `TestRunner` so suite return values and thrown exceptions are recorded as failures.
- Added process exit codes to the Godot test runner scene so shell automation can detect pass/fail.
- Added `Scripts/Tests/RunTests.ps1` to launch the test scene headless from PowerShell.
- Updated version metadata for the bug-fix release.

**What the user accepted:** Pending review.

**What the user rejected:** None.

**What the user changed:** None recorded in this entry.

**Who approved the final version:** Pending human approval.

### 2026-04-17 — Code review and multi-file cleanup

**Scope:** Review of all 77 C# scripts; fixes applied across 15+ files.

**Contributions:**
- Bug fix: `AnalysisWorkstation.LoadInventoryItemIntoStage` always loaded cell (0,0);
  corrected to search `PlayerInventory.Items` by `itemId`.
- Bug fix: `SiteManager.ExecuteTransit` did not check `ChangeSceneToFile` return value;
  added guard and abort path.
- Rule fix: Ternary operator removed from `SiteManager.ExecuteTransit`.
- Rule fix: Missing braces on single-line `if` statements in `InteractionManager`,
  `ExaminingState`, `AirborneState`, `BalancingState`, `HangingState`, `MantlingState`,
  `ParkourState`, `ClimbingState`.
- Rule fix: `var` replaced with explicit types in `HangingState`, `ClimbingState`,
  `ParkourState`.
- Rule fix: Ternary operators removed from `HangingState.FindLocalLedgeY`,
  `MantlingState.Tick`, `PlayerKnowledge.GetGuess`.
- Rule fix: `PropertyBagEntry.ToVariant` now emits `GD.PrintErr` on parse failure
  instead of silently defaulting to 0.
- Rule fix: `PersistentObject.RestoreState` now logs an error when WorldState or
  SiteManager is null.
- Architecture: `WorldState._registeredObjects` changed from `HashSet<PersistentObject>`
  to `Dictionary<string, PersistentObject>` for O(1) duplicate detection.
- Architecture: `SiteManager` TransitScreen and RegionMap scene paths promoted to
  `[Export]` fields.
- Architecture: `GameManager` caches `PlayerKnowledge` at `_Ready` instead of calling
  `GD.Load` on every save/load/reset.
- Architecture: `GameManager` `RegisterPlayer`/`UnregisterPlayer` API added;
  `PlayerController` calls these on enter/exit tree, replacing fragile group-based lookup.
- Quality: `PlayerController.AirMomentum` and `GrabCooldown` promoted from public
  fields to `{ get; set; }` properties.
- Quality: Redundant fully-qualified generic type names cleaned up in `WorldState`.
- Quality: Class-level doc blocks added to `PlayerController`, `PlayerInventory`,
  `PlayerKnowledge`, `GroundedState`, `ExaminingState`, `InventoryState`, `AirborneState`,
  `BalancingState`, `HangingState`, `ClimbingState`, `MantlingState`, `ParkourState`.
- Quality: `PlayerInventory.PlacedItem` fields promoted to properties; doc block added.
- Created `VERSION.md` to track version history per project policy.
- Created `AI-Provenance-Log.md` (this file).
- Created `Scripts/Tests/` with `TestRunner.cs`, `PropertyBagEntryTests.cs`,
  and `PlayerInventoryTests.cs` for critical logic coverage.

**Human review status:** Pending — author must verify before commit.
