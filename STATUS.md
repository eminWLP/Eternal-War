# STATUS

Last updated: 2026-12-11

## Now

- Stage: 0 (Foundation) is implemented locally. CI on this commit still has to go green.
- Done: `EternalWar.sln` with Contracts, Core, and Core.Tests. Core and Contracts have no NuGet packages. The test project uses xUnit (required by Stage 0): Microsoft.NET.Test.Sdk, xunit, xunit.runner.visualstudio.
- Next task: confirm CI, then Stage 1 step 1 — FixedMath (`docs/spec/02-numeric-foundation.md`, golden tests G01–G04).

## Stage 0 checklist

- [ ] LICENSE added after decision D-014
- [x] `EternalWar.sln` with `src/EternalWar.Contracts`, `src/EternalWar.Core`, `tests/EternalWar.Core.Tests`
- [x] Core targets net10.0, Nullable enabled, warnings as errors
- [x] Smoke test: Core and Contracts build, and at least one xUnit test passes (golden tests start in Stage 1)
- [ ] CI green on ubuntu-latest and windows-latest
- [x] `python3 tools/determinism_guard.py` passes
- [x] `python3 tools/check_golden.py` passes

## Waiting for a human

- D-014: license choice (blocks publishing, not coding)
- D-016: uncontested multiplier constant (needed before Stage 3 bids)
- D-019: first slice countries and region (needed before Stage 3)
- D-017: world tension variables (needed before Stage 4)

## Log (newest first, one line per entry)

- 2026-12-11: Stage 0 solution skeleton and smoke test added. LICENSE still blocked on D-014.
- 2026-12-08: Planning revision applied. Spec split into docs/spec/, errata recorded in corrections.md, golden values verified, guards added.
