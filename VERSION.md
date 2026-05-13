# Temple Delve — Version History

## Version 0.0.1.1 (current)

**Engine:** Godot 4.6 .NET

### Notes
- Fixed `PropertyBagEntry` integer round-tripping so persisted 64-bit values are preserved.
- Added a headless PowerShell test runner for the Godot test scene and tightened suite failure reporting.
- Initial working prototype. Core systems in place: player locomotion state machine,
  grid inventory, world persistence (PersistentObject + WorldState + SiteState),
  save/load with atomic JSON writes, site travel via SiteManager + TransitScreen,
  analysis workstation, audio state management, and PlayerKnowledge for inscription tracking.

---

## Versioning Policy

| Change type | Increment |
|---|---|
| Save-breaking release, final product, or explicit user direction | +1.0 (reset lower numbers) |
| Release build or refactor | +0.1 (reset lower numbers) |
| Feature | +0.0.1 (reset patch) |
| Bug fix, hotfix, patch, or documentation-only | +0.0.0.1 |

Keep `VERSION.md`, `project.godot` (`application/config/version`), export preset
version metadata, and any user-facing in-game version labels in sync on every version change.
