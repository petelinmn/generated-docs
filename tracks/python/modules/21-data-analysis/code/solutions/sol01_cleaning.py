"""Solution: exercises 1 and 4, normalization and cleaning in plain Python.

Module: python/21-data-analysis (exercises)
Tests: uv run pytest -k cleaning
"""

def min_max(values: list[float]) -> list[float]:
    low, high = min(values), max(values)
    if low == high:
        return [0.0 for _ in values]    # avoid division by zero for constant data
    return [(v - low) / (high - low) for v in values]


def clean(rows: list[dict]) -> list[dict]:
    """Strip names, drop rows without a name, parse numbers, keep the first row per name."""
    seen: set[str] = set()
    result: list[dict] = []
    for row in rows:
        name = (row.get("name") or "").strip().lower()
        if not name or name in seen:
            continue
        try:
            score = float(str(row.get("score", "")).replace(",", "."))
        except ValueError:
            continue
        seen.add(name)
        result.append({"name": name, "score": score})
    return result


if __name__ == "__main__":
    print(min_max([1, 2, 3]))
    print(clean([{"name": " Ann ", "score": "4,5"}, {"name": "ann", "score": "1"}, {"name": "", "score": "2"}]))
