# AGENTS.md — Eternal-War

Entry point for every AI coding agent (Codex, Antigravity CLI `agy`, others).
Read this file completely, then follow the read order. Keep your context small.

## What this project is

Eternal-War is a deterministic, headless C# (.NET 10) grand-strategy simulation core
with a thin Godot 4.7.1 (.NET) client. It is inspired by Hearts of Iron IV mechanics.
It is not a clone: never copy Paradox files, text, names, logos, or assets.

Current state: the repository contains documentation and tooling only. No solution exists yet.
Stage 0 is next. Read STATUS.md before doing anything.

## Read order (every session)

1. This file.
2. ARCHITECTURE.md: invariants. Do not re-derive them.
3. STATUS.md: current stage, next task, blockers.
4. docs/PLAN.md: only the section of the current stage.
5. docs/spec/README.md: find the ONE spec file your task needs, then read only that file.
6. docs/spec/corrections.md: only if the spec file you read has an E-number you do not understand.

Do not read docs/archive/ unless a human asks.

## Hard rules

Determinism (Core and plugins):
- No float, double, DateTime, Random, Random.Shared, Guid.NewGuid, Parallel, threads, Task.Run.
- No string.GetHashCode() and no hash-based ordering.
- Never iterate an unordered Dictionary or HashSet where order can change results. Use arrays indexed by ID, or SortedDictionary.
- Fixed-point only: SCALE = 10_000 in int64. Intermediate products use Int128. Division truncates toward zero.
- Random numbers come only from the seeded streams in ARCHITECTURE.md §3 (SplitMix64 + xoshiro256**).
- Balance numbers come from data files (data/*.json) validated by schemas. Never hardcode them.

Boundaries:
- EternalWar.Core references EternalWar.Contracts only. Core never references Godot.
- EternalWar.Client changes no simulation state directly. It enqueues ICommand objects and reads snapshots.
- The Client references Core only in src/EternalWar.Client/SimulationHost.cs (D-013).
- Plugins reference Contracts only.
- tools/determinism_guard.py enforces these rules. Never weaken it to make CI pass.

Values and sources:
- If a number is not in the spec, do not invent it. Add `"status": "placeholder"` and a decisionRef to the data, add an open entry to docs/DECISIONS.md, and ask the human before any gameplay-visible use.
- The golden values in docs/spec/golden-values.md are the test oracle. Never change an expected value to make a test pass. If a golden value looks wrong, stop and report it.

Dependencies and content:
- Do not add a NuGet, npm, or pip dependency without human approval.
- Do not copy files, text, or assets from Paradox Interactive, Hearts of Iron IV, or any commercial game.
- Never commit bin/, obj/, .godot/, artifacts/, or other generated files.

## Commands

Available now:
- `python3 tools/determinism_guard.py`
- `python3 tools/check_golden.py`

Available after the solution exists (Stage 0):
- `dotnet restore`
- `dotnet test --no-restore --configuration Release`

Later stages add: replay verification (Stage 1) and a Godot headless smoke test (Stage 3).

## Task workflow

1. Take one task from STATUS.md. If there is none, stop and ask.
2. Read the one spec file the task needs.
3. Write or extend the tests first. Use golden values where they exist.
4. Implement the smallest change that makes the tests pass.
5. Run the tests, the determinism guard, and the golden check. All must pass.
6. Update STATUS.md with one log line. Add to DECISIONS.md only for real decisions.
7. Commit one logical change with a short message, for example `core: add FixedMath.Div with truncation tests`.

Stop and report to the human, instead of continuing, when:
- the same test still fails after two attempts,
- a spec contradicts ARCHITECTURE.md,
- a change touches a public contract (ICommand, ISnapshotReader, IPlugin), the replay format, or a data schema,
- the task needs a value the spec does not provide.

## Token discipline

- Do not load the whole repository or every spec file. Route with llms.txt and docs/spec/README.md.
- Prefer ripgrep (`rg`) to reading whole files.
- One system or one fix per change. Keep diffs small.
- Do not paste spec sections into code comments. Cite the spec file name instead.

## Language policy

- Agent-facing process files (AGENTS.md, ARCHITECTURE.md, llms.txt, STATUS.md, src/*/AGENTS.md): English.
- Domain specifications (docs/spec/*) and human-facing files (README.md, docs/PLAN.md, docs/DECISIONS.md): Turkish.
- Code identifiers, code comments, and commit messages: English.
