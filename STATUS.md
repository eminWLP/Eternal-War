# STATUS

Last updated: 2026-12-08

## Now

- Stage: 0 (Foundation). No C# code yet.
- Done: revision files added (AGENTS.md, ARCHITECTURE.md, llms.txt, docs/, starter configuration, tools).
- Next task: create the solution skeleton (docs/PLAN.md, Stage 0, step 3).

## Stage 0 checklist

- [ ] LICENSE added after decision D-014
- [ ] `EternalWar.sln` with `src/EternalWar.Contracts`, `src/EternalWar.Core`, `tests/EternalWar.Core.Tests`
- [ ] Core targets net10.0, Nullable enabled, warnings as errors
- [ ] Smoke test: Core and Contracts build, and at least one xUnit test passes (golden tests start in Stage 1)
- [ ] CI green on ubuntu-latest and windows-latest
- [ ] `python3 tools/determinism_guard.py` passes
- [ ] `python3 tools/check_golden.py` passes

## Waiting for a human

- D-014: license choice (blocks publishing, not coding)
- D-016: uncontested multiplier constant (needed before Stage 3 bids)
- D-019: first slice countries and region (needed before Stage 3)
- D-017: world tension variables (needed before Stage 4)

## Log (newest first, one line per entry)

- 2026-12-08: Planning revision applied. Spec split into docs/spec/, errata recorded in corrections.md, golden values verified, guards added.
