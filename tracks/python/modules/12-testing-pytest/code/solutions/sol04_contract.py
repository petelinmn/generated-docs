"""Solution: exercise 4, one contract checked against several implementations.

Module: python/12-testing-pytest (exercises)
Tests: uv run pytest -k contract
"""


class ListStore:
    def __init__(self) -> None:
        self._items: list[tuple[str, int]] = []

    def put(self, key: str, value: int) -> None:
        self._items = [(k, v) for k, v in self._items if k != key]
        self._items.append((key, value))

    def get(self, key: str) -> int | None:
        return dict(self._items).get(key)


class DictStore:
    def __init__(self) -> None:
        self._data: dict[str, int] = {}

    def put(self, key: str, value: int) -> None:
        self._data[key] = value

    def get(self, key: str) -> int | None:
        return self._data.get(key)


if __name__ == "__main__":
    for store in (ListStore(), DictStore()):
        store.put("a", 1)
        print(type(store).__name__, store.get("a"))
