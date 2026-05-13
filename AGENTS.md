# Temple Delve Agent Rule Set

This file defines mandatory behavior for AI coding agents working in this repository.

## 1) Core Principles

- Follow explicit user instructions first.
- Keep behavior engine-first: configure in Godot editor/project settings when possible instead of coding around built-in systems.
- Prefer minimal, focused changes over broad rewrites.
- Keep a single source of truth for shared IDs, constants, and data definitions.
- Treat warnings as errors. Code should be clean and descriptive when failing.
- Do not treat AI output as final authority for design, policy, legal, licensing, or release approval decisions.

## 2) Required Workflow

Agents must follow this sequence unless the user explicitly requests otherwise:

1. Survey
   - Search for existing implementations, interfaces, and patterns before adding new code.
   - Reuse established architecture when possible.
2. Plan
   - Draft intended function list (name, parameters, return type, purpose) for non-trivial changes.
   - Clarify ambiguity before implementation.
3. Implement
   - Use explicit types and clear naming.
   - Keep changes scoped to the requested task.
4. Test
   - Add or update tests for critical logic and behavior changes.
   - Verify no regressions in adjacent systems.
5. Polish
   - Remove temporary debug logs.
   - Confirm zero warnings/errors.
   - Ensure docs and version metadata are synchronized before commit.

## 3) Architecture and Ownership

- Keep behavior with the owning entity or subsystem.
- Put cross-cutting state in dedicated services/data assets, not scattered scripts.
- Prefer signals/events over polling.
- Avoid duplicating logic across scripts; extract shared behavior where appropriate.

## 4) Engine-First Rules (Godot)

- **Engine version freeze:** Target **Godot 4.6 .NET** for this project. Engine upgrades are allowed only when they do **not** break the game (startup, save/load, core gameplay loops, or tooling). Any proposed upgrade must be tested against a current project build and rejected or rolled back if it introduces regressions.
- Use Input Map actions; do not hard-code keycodes.
- Configure collision layers/masks, rendering/environment, animation transitions, and similar systems in editor settings/scenes when possible.
- Use Resources (`.tres` / `.res`) for tunables, registries, and shared data.
- Cache node references via typed `@onready` fields when using GDScript.

## 5) Language and Style Rules

### Naming Clarity (applies to all code)

- Use descriptive names for classes, methods, variables, fields, constants, enums, and parameters.
- Names must be understandable from surrounding code context without guessing intent.
- Avoid single-letter or vague names except for well-established short-lived loop indices (`i`, `j`) in tiny local scopes.
- Prefer domain-specific names that communicate purpose, unit, or role (for example, `vehicle_speed` / `VehicleSpeed` instead of `s`).
- If a name cannot be understood by scanning nearby lines, rename it before finalizing the change.

### C# (primary in this repo)

- Prefer explicit types; avoid ambiguous `var`.
- Public members/methods: PascalCase.
- Private fields: descriptive names, optionally `_camelCase`.
- One class per file; file names are PascalCase.
- Method ordering guideline: fields, constructors, public methods, protected/internal methods, private helpers.
- Avoid ternary operators in committed code; use explicit `if` blocks.
- Avoid implicit conversions when units/space could be ambiguous.

### GDScript (if used)

- Functions must be snake_case.
- No `:=`.
- Use explicit typing for variables and signatures.
- Internal helpers start with `_` and appear before public/API functions.

## 6) Non-Negotiable Prohibitions

- No ternary operators in committed code.
- No hidden/silent fallbacks that mask errors.
- No commented-out legacy/replacement code.
- No duplicated IDs/constants across scripts.
- No temporary debug code left behind.

## 7) Documentation and Comments

- Keep docs synchronized with code changes.
- Before committing significant AI-assisted work, update `AI-Provenance-Log.md` if it exists and include required disclosure/human-audit notes in touched docs.
- Add concise comments only when they explain why, not what.
- Function-level docs should include purpose, parameters, and return value where applicable.
- Do not create new documentation files unless explicitly requested by the user.

## 8) Testing Rules

- Validate critical math/state logic with tests.
- Prefer robust tests over fragile frame-by-frame visual assertions.
- For Godot-focused test runs, use a repeatable scene/test harness when appropriate.
- Ensure changed behavior is covered by updated or new tests.

## 9) Performance and Runtime Hygiene

- Avoid heavy allocations in per-frame loops.
- Cache expensive references (`GetNode`, `GetComponent`, etc.) outside per-frame paths.
- Prefer signals/timers/coroutines over busy loops.
- Use pooling for frequently spawned entities when needed.
- Keep physics-affecting logic in fixed/physics update loops.

## 10) Error Handling and Logging

- Fail loudly and descriptively with context.
- Include expected vs actual values in error paths when relevant.
- Use temporary diagnostic logging only during active debugging, then remove.

## 11) File and Project Layout Conventions

- Prefer PascalCase for file and folder names.
- Keep script/data placement consistent with project structure (`Scenes/`, `Scripts/`, `Data/`, `Docs/`, etc.).
- Respect engine lifecycle/API naming requirements exactly where required by framework conventions.

## 12) Git and Commit Discipline

- Do not commit unless user explicitly asks for a commit.
- Never use destructive git operations unless explicitly approved.
- Before any commit:
  - Update affected documentation.
  - Ensure tests for changed logic are updated.
  - Ensure version metadata and user-facing version labels are synchronized when version changes.
  - Add large binary patterns to `.gitattributes` and manage large assets responsibly.

### Commit Message Format

Use:

`<type>: <subject>`

Optional body for rationale/impact.

Allowed types:

- `feat`
- `fix`
- `refactor`
- `release`
- `docs`
- `test`
- `chore`

## 13) Versioning Policy

Unless repo documentation or user direction overrides:

- Breaking release/final/save-breaking: `+1.0` and reset lower parts.
- Release build or refactor: `+0.1` and reset lower parts.
- Feature: `+0.0.1` and reset patch/build part.
- Bug fix/hotfix/patch/docs-only: `+0.0.0.1`.

Keep all version surfaces in sync:

- `VERSION.md`
- project metadata/version fields
- export preset version metadata
- user-facing in-app version labels

## 14) PR Readiness Checklist (Agent Self-Check)

- Names and placement follow project conventions.
- Typing is explicit and naming is descriptive.
- No ternary operators or prohibited syntax.
- Single source of truth preserved for IDs/shared data.
- Zero warnings/errors.
- Tests updated for critical logic.
- Documentation and version metadata synced where required.

## 15) Conflict Resolution and Escalation

- If rules conflict, follow this order:
  1. Direct user instruction
  2. Engine/framework hard requirements
  3. This file
  4. Existing local code conventions
- If uncertain, ask concise clarification before implementing risky changes.
