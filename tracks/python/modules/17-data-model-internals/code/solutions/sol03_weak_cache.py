"""Solution: exercise 3, a cache that does not keep its values alive.

Module: python/17-data-model-internals (exercises)
Tests: uv run pytest -k weak_cache
"""

import weakref


class Heavy:
    def __init__(self, key: str) -> None:
        self.key = key


class WeakCache:
    def __init__(self) -> None:
        self._data: weakref.WeakValueDictionary[str, Heavy] = weakref.WeakValueDictionary()

    def get(self, key: str) -> Heavy:
        obj = self._data.get(key)
        if obj is None:
            obj = Heavy(key)
            self._data[key] = obj
        return obj

    def __len__(self) -> int:
        return len(self._data)


if __name__ == "__main__":
    cache = WeakCache()
    obj = cache.get("a")
    print(len(cache))
    del obj
    print(len(cache))                   # CPython frees the object at once, so the entry disappears
