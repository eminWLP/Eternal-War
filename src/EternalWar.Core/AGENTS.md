# AGENTS.md — EternalWar.Core

Read the root AGENTS.md and ARCHITECTURE.md first. The rules here are stricter where they overlap.

## Scope

Headless simulation only: state, rules, Tick(), commands, RNG, state hash, replay.
No rendering, input, file dialogs, or Godot types.

## Project settings (Stage 0)

- TargetFramework: net10.0
- Nullable: enable
- TreatWarningsAsErrors: true
- CheckForOverflowUnderflow: false (the PRNG relies on 64-bit wrap-around; never enable checked arithmetic in Core)
- ProjectReference: ..\EternalWar.Contracts\EternalWar.Contracts.csproj only
- No NuGet packages

## Rules

- All game values use FixedMath with SCALE = 10_000 in int64. Intermediate products use Int128.
- Balance values come from loaded data. Only structural constants (SCALE, one tick = one hour) may live in code.
- No float, double, DateTime, Random, Guid.NewGuid, string.GetHashCode, Parallel, threads, Task.Run.
- Iterate arrays by index or SortedDictionary. Never iterate an unordered Dictionary or HashSet where order can change state.
- Random numbers come only from the Rng streams in ARCHITECTURE.md §3. Each subsystem uses its own constant streamId.
- State changes happen only inside Tick(): first queued commands, then subsystems in SimulationSchedule order.
- Types the Client needs (ICommand, ISnapshotReader, render records) belong in Contracts, not in Core.
- tools/determinism_guard.py enforces these rules. If a rule blocks your work, stop and report.

## Tests

- Every formula has a unit test. Use the values in docs/spec/golden-values.md.
- Never change an expected value to make a test pass.
- Add a replay test for each new subsystem once Stage 1 exists.
