"""Solution: exercises 1, 2 and 4, name normalization, version choice and bumping.

Module: python/16-packaging (exercises)
Tests: uv run pytest -k versions
"""

import re


def normalize_name(name: str) -> str:
    """PEP 503: runs of '-', '_' and '.' collapse to one '-', lowercased."""
    return re.sub(r"[-_.]+", "-", name).lower()


def parse_version(text: str) -> tuple[int, ...]:
    return tuple(int(part) for part in text.split("."))


def pick_version(available: list[str], major: int) -> str | None:
    candidates = [v for v in available if parse_version(v)[0] == major]
    return max(candidates, key=parse_version, default=None)


def bump(version: str, part: str) -> str:
    major, minor, patch = parse_version(version)
    if part == "major":
        return f"{major + 1}.0.0"
    if part == "minor":
        return f"{major}.{minor + 1}.0"
    if part == "patch":
        return f"{major}.{minor}.{patch + 1}"
    raise ValueError(f"unknown part {part!r}")


if __name__ == "__main__":
    print(normalize_name("Foo_Bar.baz"), pick_version(["1.2.0", "1.10.0", "2.0.0"], 1), bump("1.2.3", "minor"))
