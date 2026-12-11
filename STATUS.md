# STATUS

Last updated: 2026-12-11

## Now

- Stage: 1 (deterministic core) is in. Next is Stage 2 (data and focus DAG).
- Done: Stage 0 skeleton. FixedMath (G01–G04, G12–G13). Seeded streams (G15–G17). Command queue, hourly tick, counter subsystem, FNV-1a state hash, JSON replay. One game year (8,760 ticks) matches across runs.
- Next task: Stage 2 — `data/defines.json`, schemas, focus DAG, daily progress every 24 ticks, data hash on replay.

## Stage 0 checklist

- [ ] LICENSE added after decision D-014
- [x] `EternalWar.sln` with `src/EternalWar.Contracts`, `src/EternalWar.Core`, `tests/EternalWar.Core.Tests`
- [x] Core targets net10.0, Nullable enabled, warnings as errors
- [x] Smoke test: Core and Contracts build, and at least one xUnit test passes (golden tests G01–G04 and G12–G13 are in Core.Tests)
- [x] CI green on ubuntu-latest and windows-latest
- [x] `python3 tools/determinism_guard.py` passes
- [x] `python3 tools/check_golden.py` passes

## Waiting for a human

- D-014: license choice (blocks publishing, not coding)
- D-016: uncontested multiplier constant (needed before Stage 3 bids)
- D-019: first slice countries and region (needed before Stage 3)
- D-017: world tension variables (needed before Stage 4)

## Log (newest first, one line per entry)

- 2026-12-11: core: command queue, hourly tick, FNV-1a hash, and JSON replay. 8,760-tick year matches.
- 2026-12-11: CI green on ubuntu-latest and windows-latest through the RNG commit.
- 2026-12-11: core: SplitMix64 and xoshiro256** streams with golden tests G15–G17.
- 2026-12-11: core: FixedMath with golden tests G01–G04 and hit-profile tests G12–G13.
- 2026-12-11: Stage 0 solution skeleton and smoke test added. LICENSE still blocked on D-014.
- 2026-12-08: Planning revision applied. Spec split into docs/spec/, errata recorded in corrections.md, golden values verified, guards added.
