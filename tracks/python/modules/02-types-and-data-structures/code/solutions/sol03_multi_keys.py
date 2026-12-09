"""Solution: exercise 3, a mapping with several keys for one value.

Module: python/02-types-and-data-structures (exercises)
Tests: uv run pytest -k multi_keys
"""


def build_index(aliases: dict[str, list[str]]) -> dict[str, str]:
    """Map every alias to its canonical name."""
    index: dict[str, str] = {}
    for canonical, names in aliases.items():
        index[canonical] = canonical
        for name in names:
            index[name] = canonical
    return index


if __name__ == "__main__":
    print(build_index({"python": ["py", "python3"], "javascript": ["js"]}))
