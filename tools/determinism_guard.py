#!/usr/bin/env python3
"""Determinism and project-boundary guard for Eternal-War.

Comments and string literals are removed before scanning, so words inside
comments or messages do not trigger violations.

Checks:
  * Core and plugins: no non-deterministic or forbidden APIs, no Godot references,
    no reference to the client project.
  * Contracts: no Godot reference, no reference to Core or the client.
  * Client: EternalWar.Core may be referenced only from SimulationHost.cs (D-013).

Usage:
    python3 tools/determinism_guard.py [repo_root]

Exit code 0: clean (or nothing to scan yet). Exit code 1: violations found.
"""
from __future__ import annotations

import pathlib
import re
import sys

ROOT = (
    pathlib.Path(sys.argv[1]).resolve()
    if len(sys.argv) > 1
    else pathlib.Path(__file__).resolve().parents[1]
)

# Comments and literals are matched in one pass so that "//" inside a string is not
# mistaken for a comment.
TOKEN = re.compile(
    r"/\*.*?\*/"              # block comment
    r"|//[^\n]*"              # line comment
    r'|@"(?:""|[^"])*"'       # verbatim string
    r'|"(?:\\.|[^"\\\n])*"'   # regular string
    r"|'(?:\\.|[^'\\\n])'",   # char literal
    re.S,
)


def strip_comments_and_literals(source: str) -> str:
    def replace(match: re.Match) -> str:
        token = match.group(0)
        if token.startswith(("//", "/*")):
            return "\n" * token.count("\n")  # keep line numbers stable
        return "''" if token.startswith("'") else '""'

    return TOKEN.sub(replace, source)


FORBIDDEN_IN_CORE = [
    (r"\bfloat\b", "float is forbidden in Core; use int64 fixed-point (SCALE = 10_000)"),
    (r"\bdouble\b", "double is forbidden in Core; use int64 fixed-point"),
    (r"\bSingle\b", "System.Single is forbidden in Core"),
    (r"\bDouble\b", "System.Double is forbidden in Core"),
    (r"\bDateTime(?:Offset)?\b", "wall-clock time is forbidden in Core"),
    (r"\bRandom\b", "System.Random is forbidden; use the seeded Rng streams"),
    (r"\bGuid\s*\.\s*NewGuid\b", "random Guid is forbidden in Core"),
    (r"\.\s*GetHashCode\s*\(", "GetHashCode is not stable across processes; never use it for order or seeds"),
    (r"\bParallel\s*\.", "Parallel loops are forbidden in Core (order must be deterministic)"),
    (r"\bThread\b", "threads are forbidden in Core (single-threaded simulation, D-004)"),
    (r"\bTask\s*\.\s*Run\b", "background tasks are forbidden in Core"),
    (r"\bEnvironment\s*\.\s*TickCount", "environment time is forbidden in Core"),
]
GODOT_REF = (r"\bGodot\w*", "Godot reference is forbidden here")
CORE_REF = (r"EternalWar\.Core\b", "reference to EternalWar.Core is forbidden here")
CLIENT_REF = (r"EternalWar\.Client\b", "reference to EternalWar.Client is forbidden here")

RULES = {
    "src/EternalWar.Core": FORBIDDEN_IN_CORE + [GODOT_REF, CLIENT_REF],
    "src/EternalWar.Contracts": [GODOT_REF, CORE_REF, CLIENT_REF],
    "plugins": FORBIDDEN_IN_CORE + [GODOT_REF, CORE_REF, CLIENT_REF],
}
CLIENT_DIR = "src/EternalWar.Client"
CLIENT_HOST_FILE = "SimulationHost.cs"


def cs_files(relative: str) -> list[pathlib.Path]:
    base = ROOT / relative
    if not base.exists():
        return []
    return [
        path
        for path in base.rglob("*.cs")
        if not {"bin", "obj"} & set(path.relative_to(base).parts)
    ]


def main() -> int:
    violations: list[str] = []
    scanned = 0

    for relative, rules in RULES.items():
        for path in cs_files(relative):
            scanned += 1
            clean = strip_comments_and_literals(path.read_text(encoding="utf-8", errors="replace"))
            for lineno, line in enumerate(clean.splitlines(), start=1):
                for pattern, reason in rules:
                    if re.search(pattern, line):
                        violations.append(f"{path.relative_to(ROOT)}:{lineno}: {reason}")

    for path in cs_files(CLIENT_DIR):
        scanned += 1
        clean = strip_comments_and_literals(path.read_text(encoding="utf-8", errors="replace"))
        if path.name == CLIENT_HOST_FILE:
            continue
        for lineno, line in enumerate(clean.splitlines(), start=1):
            if re.search(CORE_REF[0], line):
                violations.append(
                    f"{path.relative_to(ROOT)}:{lineno}: Core may be referenced only from {CLIENT_HOST_FILE} (D-013)"
                )

    if violations:
        print("\n".join(violations))
        print(f"FAIL: {len(violations)} violation(s) in {scanned} C# file(s).")
        return 1

    if scanned == 0:
        print("OK: no C# sources yet; nothing to scan (Stage 0 not started).")
    else:
        print(f"OK: determinism guard passed ({scanned} C# file(s) scanned).")
    return 0


if __name__ == "__main__":
    sys.exit(main())
