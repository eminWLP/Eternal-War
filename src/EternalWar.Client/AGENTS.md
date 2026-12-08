# AGENTS.md — EternalWar.Client (Godot 4.7.1 .NET)

Read the root AGENTS.md and ARCHITECTURE.md first.

## Scope

Presentation and input only: scenes, UI, map drawing, sending commands, and reading snapshots.
The client contains no simulation rules.

## Pinned versions

- Godot 4.7.1 (.NET). Changing it needs a DECISIONS.md entry (D-003).
- According to its release-candidate notes, Godot 4.8 requires .NET 10. Upgrading to 4.8 is a separate task.
- .NET SDK: the version in global.json.

## Rules

- Only SimulationHost.cs may reference EternalWar.Core. It creates the simulation, calls Tick, and exposes ISnapshotReader. tools/determinism_guard.py enforces this (D-013).
- Change simulation state only by enqueueing ICommand objects.
- Convert fixed-point values to float only when drawing.
- Create textures and buffers once and update them in place. Never create a texture per tick.
- Do not keep references to snapshot memory across frames.
- Do not use screenshot or vision models as a correctness gate (D-011). Use geometry checks and scene-load smoke tests.
- Stage 3 map: one texture updated in place, not one node per state.
