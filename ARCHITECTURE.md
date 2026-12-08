# ARCHITECTURE.md — Invariants

These rules must always hold. Changing one needs a human-approved entry in docs/DECISIONS.md.

## 1. Layers

| Project | May reference | Role |
|---|---|---|
| EternalWar.Contracts | nothing (no external packages) | ICommand, ISnapshotReader, render record types, IPlugin placeholder |
| EternalWar.Core | Contracts | Headless simulation: state, rules, Tick(), commands, RNG, hash, replay |
| EternalWar.Client | Contracts, Core (SimulationHost.cs only), GodotSharp | Godot scenes, input, drawing |
| plugins/* | Contracts | Deferred. No loader exists yet. |
| tests/* | Core, Contracts | Unit, golden, and replay tests |

Enforced by: csproj references (checked in review) and tools/determinism_guard.py in CI.

## 2. Numbers

- Fixed-point scale: SCALE = 10_000 (1.0 = 10_000) in int64.
- Mul(a, b) = (long)(((Int128)a * b) / SCALE).
- Div(a, b) = b == 0 ? 0 : (long)(((Int128)a * SCALE) / b).
- Rounding: truncation toward zero (C# integer division). No Math.Round and no floor. Example: Mul(-1, 5000) == 0.
- Intermediate products that may exceed long use Int128.
- Balance constants come from data/defines.json. Structural constants (SCALE, one tick = one hour) may live in code.

## 3. Determinism

Forbidden in Core and plugins: float, double, DateTime, Random, Guid.NewGuid, string.GetHashCode, Parallel, threads and tasks, environment time, and unordered iteration.

### Random numbers
- SplitMix64 expands seeds. xoshiro256** generates numbers. Both use unchecked 64-bit arithmetic.
- Stream initialization: x = masterSeed XOR (streamId * 0x9E3779B97F4A7C15). The four 64-bit state words are the next four SplitMix64 outputs starting from x.
- streamId is a constant integer defined in code. It is never derived from strings.
- Adding a subsystem must not change the output sequence of any other subsystem.
- Reference vectors: docs/spec/golden-values.md (G15 to G17).

### Ordering
- Iterate arrays by index, or SortedDictionary<TKey, TValue>.
- Commands are applied in the order (TickIndex, IssuerCountryId, SequenceNumber).
- The subsystem update order is one constant list (SimulationSchedule). Changing it breaks every replay and requires a corpus update.

### State hash
- FNV-1a 64-bit over a canonical byte stream.
- Integers are written explicitly in little-endian order, in a fixed field order (BinaryPrimitives).
- Computed at the end of each tick, or every N ticks. N is recorded in the replay file.

## 4. Time and threading

- One tick = one game hour. TickIndex is a 64-bit integer starting at 0.
- Tick order: (1) apply queued commands in sort order, (2) run subsystems in SimulationSchedule order, (3) build the snapshot, (4) record the checkpoint hash when due.
- Stages 0 to 3: the simulation runs on the main thread. Godot advances it from _Process within a per-frame tick budget. No background threads.
- Double-buffered snapshots are deferred. Introduce them only after profiling proves a need, and document the reader and writer protocol here first.
- Speed controls (pause, 1x, 2x, 3x) change how many ticks run per frame. They never change tick content.

## 5. Commands

- The Client creates ICommand objects and enqueues them into Core.
- Core validates every command. An invalid command is rejected and logged deterministically. No exception crosses the boundary.
- Every command carries IssuerCountryId. The queue assigns SequenceNumber in enqueue order.
- Commands are serializable. The replay format depends on it.

## 6. Snapshot and render boundary

- Snapshot records contain integers only: SCALE-scaled coordinates, ushort and byte indices, and a ulong tick. No float and no double.
- The Client converts to float only for drawing.
- Country and owner indices are ushort. ushort.MaxValue means "none". Province IDs are int.
- The Client reads snapshots during a frame and never keeps references to snapshot memory across frames.
- Textures and buffers are created once and updated in place. Never create a texture per tick.

## 7. Data

- data/defines.json holds scalar constants. data/focuses, data/technologies, and data/units hold content.
- Every data file has a schemaVersion and is validated against data/schemas/ at startup. Invalid data stops the game with a clear error.
- A value not yet decided uses `"status": "placeholder"` and `"decisionRef": "D-xxx"`. Placeholders are allowed in development. The release gate (Stage 6) requires zero open placeholders.
- A replay stores the hash of the data it was recorded with. Replaying with different data is an error.

## 8. Replay and save

- Replay file (JSON, Stage 1): formatVersion, masterSeed, dataHash, commands (tick, issuer, sequence, payload), checkpoints (tick, hash).
- The save format is undecided (D-018). Do not write save files until it is decided.

## 9. Tests

- Unit tests (xUnit): formulas and rules. Expected values come from docs/spec/golden-values.md.
- Property tests (optional): DAG invariants, such as cycle rejection and symmetric exclusivity.
- Replay tests: the same seed and commands produce the same checkpoint hashes on Windows and Linux (CI matrix).
- Client smoke test (Stage 3 onward): scenes load without errors in headless mode.
- Visual regression: deferred (D-011).

## 10. Plugins (deferred)

IPlugin may exist in Contracts as a placeholder. Do not add AssemblyLoadContext loading code until docs/PLAN.md says so.
