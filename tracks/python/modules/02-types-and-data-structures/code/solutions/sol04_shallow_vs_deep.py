"""Solution: exercises 4 and 5, shallow and deep copies.

Module: python/02-types-and-data-structures (exercises)
Tests: uv run pytest -k shallow_vs_deep
"""

import copy


def shallow_shares_inner() -> bool:
    original = [[1, 2], [3]]
    clone = original.copy()
    clone[0].append(99)
    return original[0] == [1, 2, 99]    # the inner list is shared


def deep_is_independent() -> bool:
    original = [[1, 2], [3]]
    clone = copy.deepcopy(original)
    clone[0].append(99)
    return original[0] == [1, 2]        # the inner list was copied too


if __name__ == "__main__":
    print(shallow_shares_inner(), deep_is_independent())
