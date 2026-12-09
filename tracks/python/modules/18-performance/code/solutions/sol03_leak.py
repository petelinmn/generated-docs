"""Solution: exercise 3, find a leak by counting objects and tracing allocations.

Module: python/18-performance (exercises)
Tests: uv run pytest -k leak
"""

import tracemalloc

_cache: list[bytes] = []


def leaky(n: int) -> None:
    _cache.append(b"x" * n)             # grows forever: nothing ever removes entries


def measure(n_calls: int, size: int) -> int:
    """Return how many bytes the retained allocations occupy after n_calls."""
    _cache.clear()
    tracemalloc.start()
    before, _ = tracemalloc.get_traced_memory()
    for _ in range(n_calls):
        leaky(size)
    after, _ = tracemalloc.get_traced_memory()
    tracemalloc.stop()
    return after - before


if __name__ == "__main__":
    print(measure(100, 1000) > 100_000)
