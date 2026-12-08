#!/usr/bin/env python3
"""Golden-value oracle for docs/spec/golden-values.md.

This script checks the NUMERIC SPECIFICATION with exact integer arithmetic.
It does not test the C# code. The C# unit tests must reproduce the same
values exactly (zero tolerance).

Usage:
    python3 tools/check_golden.py

Exit code 0: all golden values reproduce. Exit code 1: at least one mismatch.
Never edit an expected value to make a check pass; report the mismatch instead.
"""
from __future__ import annotations

import sys

SCALE = 10_000
MASK64 = (1 << 64) - 1


# ---------- FixedMath (C# integer semantics: division truncates toward zero) ----------

def tdiv(a: int, b: int) -> int:
    quotient = abs(a) // abs(b)
    return quotient if (a >= 0) == (b >= 0) else -quotient


def mul(a: int, b: int) -> int:
    return tdiv(a * b, SCALE)


def div(a: int, b: int) -> int:
    return 0 if b == 0 else tdiv(a * SCALE, b)


def clamp(value: int, low: int, high: int) -> int:
    return low if value < low else (high if value > high else value)


def hit_profile(visibility: int, speed: int, gun_profile: int) -> int:
    """Same operation order as ComputeHitProfileFactor in docs/spec/02-numeric-foundation.md."""
    if speed <= 0 or gun_profile <= 0:
        return SCALE
    ship = div(visibility * 100, speed)
    ratio = div(ship, gun_profile)
    return clamp(mul(ratio, ratio), 0, SCALE)


# ---------- PRNG (see docs/spec/golden-values.md, section PRNG) ----------

def splitmix64(state: int) -> tuple[int, int]:
    state = (state + 0x9E3779B97F4A7C15) & MASK64
    z = state
    z = ((z ^ (z >> 30)) * 0xBF58476D1CE4E5B9) & MASK64
    z = ((z ^ (z >> 27)) * 0x94D049BB133111EB) & MASK64
    return state, z ^ (z >> 31)


def rotl(x: int, k: int) -> int:
    return ((x << k) | (x >> (64 - k))) & MASK64


def xoshiro_next(s: list[int]) -> int:
    result = (rotl((s[1] * 5) & MASK64, 7) * 9) & MASK64
    t = (s[1] << 17) & MASK64
    s[2] ^= s[0]
    s[3] ^= s[1]
    s[1] ^= s[2]
    s[0] ^= s[3]
    s[2] ^= t
    s[3] = rotl(s[3], 45)
    return result


def stream_state(master_seed: int, stream_id: int) -> list[int]:
    state = (master_seed ^ ((stream_id * 0x9E3779B97F4A7C15) & MASK64)) & MASK64
    words = []
    for _ in range(4):
        state, out = splitmix64(state)
        words.append(out)
    return words


# ---------- Checks ----------

RESULTS: list[tuple[str, bool, str]] = []


def check(name: str, actual, expected) -> None:
    ok = actual == expected
    detail = "" if ok else f"expected {expected!r}, got {actual!r}"
    RESULTS.append((name, ok, detail))


# FixedMath basics
check("G01 Mul(1.5, 2.0) = 3.0", mul(15_000, 20_000), 30_000)
check("G02 Div(1.5, 2.0) = 0.75", div(15_000, 20_000), 7_500)
check("G03 Div(1, 3) truncated = 0.3333", div(10_000, 30_000), 3_333)
check("G04 Mul(-0.0001, 0.5) truncates toward zero", mul(-1, 5_000), 0)

# Peace/state value: Rhineland 1936 example (base 10, manpower 61.5, steel 35, buildings 99)
buildings = {"megalopolis": 48, "military": 24, "civilian": 20, "infrastructure": 4, "airbase": 3}
check("G05 Rhineland state value = 205.5", 100_000 + 615_000 + 350_000 + sum(buildings.values()) * SCALE, 2_055_000)
check("G05b Rhineland building sum = 99", sum(buildings.values()), 99)

# Air: CAS width limit and CAS bonus
check("G06 CAS width limit 3*20*(1-0.10) = 54", tdiv(3 * 20 * (SCALE - 1_000), SCALE), 54)
check("G07 CAS bonus 25% * 48/54 = 22.22% (scaled 2222)", tdiv(2_500 * 48, 54), 2_222)

# Peace conference score W = 1.35 * v * p (v = 100, p = 0.5); derived test vector
check("G08 W = 1.35 * 100 * 0.5 = 67.5", tdiv(13_500 * (100 * SCALE) * 5_000, SCALE * SCALE), 675_000)

# Contested bid multiplier: start 1.00, x1.20 per contested round, cap 15.00
contested = [SCALE]
while contested[-1] < 150_000:
    contested.append(min(150_000, tdiv(contested[-1] * 12_000, SCALE)))
check(
    "G09 contested multiplier sequence (cap 15.00 at round 15)",
    contested,
    [10000, 12000, 14400, 17280, 20736, 24883, 29859, 35830, 42996, 51595,
     61914, 74296, 89155, 106986, 128383, 150000],
)

# Forfeit refund: 100% at first contested round, -8 points per round, floor 76%
refund = [10_000]
for _ in range(4):
    refund.append(max(7_600, refund[-1] - 800))
check("G10 forfeit refund sequence", refund, [10000, 9200, 8400, 7600, 7600])

# Uncontested multiplier step (the constant c is still open: D-016)
check(
    "G11 uncontested step sequence t=0..4 (c not included)",
    [min(16_000, 11_500 + 1_500 * t) for t in range(5)],
    [11500, 13000, 14500, 16000, 16000],
)

# Hit profile
check("G12 hit profile (vis 10, speed 30, gun 50) = 0.4443", hit_profile(10 * SCALE, 30 * SCALE, 50 * SCALE), 4_443)
check("G13 hit profile (vis 120, speed 8, gun 30) clamps to 1.0", hit_profile(120 * SCALE, 8 * SCALE, 30 * SCALE), 10_000)

# Naval HP damage with the corrected formula (E01): 0.60 * dmg, dmg = 2.5
check("G14 naval HP damage 0.60 * 2.5 = 1.5 (corrected formula)", tdiv(25_000 * 6_000, SCALE), 15_000)

# PRNG reference vectors
_, first = splitmix64(0)
check("G15a SplitMix64(0) output 1", first, 0xE220A8397B1DCDAF)
_state = 0
outputs = []
for _ in range(3):
    _state, value = splitmix64(_state)
    outputs.append(value)
check("G15b SplitMix64(0) outputs 1..3", outputs, [0xE220A8397B1DCDAF, 0x6E789E6AA1B965F4, 0x06C45D188009454F])

_s = [1, 2, 3, 4]
check(
    "G16 xoshiro256** state [1,2,3,4] outputs 1..4",
    [xoshiro_next(_s) for _ in range(4)],
    [11520, 0, 1509978240, 1215971899390074240],
)

# Stream derivation regression vector (definition-based, see golden-values.md)
_s = stream_state(12_345, 1)
check(
    "G17 stream(master 12345, id 1) outputs 1..3 (regression)",
    [xoshiro_next(_s) for _ in range(3)],
    [15644863824077923962, 11347426106432351635, 13107477737336794434],
)


def main() -> int:
    failures = 0
    for name, ok, detail in RESULTS:
        status = "PASS" if ok else "FAIL"
        suffix = f"  -> {detail}" if detail else ""
        print(f"{status}  {name}{suffix}")
        failures += 0 if ok else 1
    total = len(RESULTS)
    if failures:
        print(f"FAIL: {failures} of {total} golden checks failed.")
        return 1
    print(f"OK: all {total} golden checks reproduced.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
