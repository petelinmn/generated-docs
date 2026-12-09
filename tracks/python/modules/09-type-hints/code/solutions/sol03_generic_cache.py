"""Solution: exercise 3, a generic cache with a size limit.

Module: python/09-type-hints (exercises)
Tests: uv run pytest -k generic_cache
"""

from collections import OrderedDict
from typing import Generic, TypeVar

K = TypeVar("K")
V = TypeVar("V")


class LruCache(Generic[K, V]):
    def __init__(self, capacity: int) -> None:
        self._capacity = capacity
        self._data: OrderedDict[K, V] = OrderedDict()

    def get(self, key: K, default: V | None = None) -> V | None:
        if key not in self._data:
            return default
        self._data.move_to_end(key)
        return self._data[key]

    def put(self, key: K, value: V) -> None:
        self._data[key] = value
        self._data.move_to_end(key)
        if len(self._data) > self._capacity:
            self._data.popitem(last=False)     # drop the least recently used

    def __len__(self) -> int:
        return len(self._data)


if __name__ == "__main__":
    cache: LruCache[str, int] = LruCache(2)
    cache.put("a", 1); cache.put("b", 2); cache.get("a"); cache.put("c", 3)
    print(cache.get("b"), cache.get("a"))
