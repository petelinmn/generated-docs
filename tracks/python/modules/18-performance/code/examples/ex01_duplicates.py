"""Example: the same duplicate search in quadratic and linear time.

Module: python/18-performance (basics)
Tests: uv run pytest -k duplicates
"""

def duplicates_slow(items: list[int]) -> list[int]:
    result: list[int] = []
    for i, item in enumerate(items):
        if item in items[:i] and item not in result:   # O(n) scan inside an O(n) loop
            result.append(item)
    return result


def duplicates_fast(items: list[int]) -> list[int]:
    seen: set[int] = set()
    result: dict[int, None] = {}        # a dict keeps first-seen order
    for item in items:
        if item in seen:
            result[item] = None
        seen.add(item)
    return list(result)


if __name__ == "__main__":
    data = [1, 2, 3, 2, 1, 4]
    print(duplicates_slow(data), duplicates_fast(data))
