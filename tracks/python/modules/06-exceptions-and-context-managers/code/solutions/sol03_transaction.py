"""Solution: exercise 3, transaction context manager with rollback.

Module: python/06-exceptions-and-context-managers (exercises)
Tests: uv run pytest -k transaction
"""

class Transaction:
    def __init__(self, data: dict) -> None:
        self.data = data
        self._snapshot: dict = {}

    def __enter__(self) -> dict:
        self._snapshot = dict(self.data)
        return self.data

    def __exit__(self, exc_type, exc, tb) -> bool:
        if exc_type is not None:
            self.data.clear()
            self.data.update(self._snapshot)   # roll back on any error
        return False


if __name__ == "__main__":
    store = {"a": 1}
    try:
        with Transaction(store) as tx:
            tx["a"] = 2
            raise RuntimeError("boom")
    except RuntimeError:
        pass
    print(store)
