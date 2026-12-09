"""Example: an iterable collection that returns a fresh iterator each time.

Module: python/07-iterators-and-generators (advanced)
Tests: uv run pytest -k iterable
"""

class Playlist:
    def __init__(self, *tracks: str) -> None:
        self._tracks = list(tracks)

    def __iter__(self):
        return iter(self._tracks)       # a new iterator per loop, so it can be iterated many times

    def __len__(self) -> int:
        return len(self._tracks)


if __name__ == "__main__":
    pl = Playlist("a", "b")
    print(list(pl), list(pl))
