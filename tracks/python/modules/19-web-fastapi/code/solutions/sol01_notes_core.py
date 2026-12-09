"""Solution: exercises 1 to 3, notes store, API key check and pagination (framework-free core).

Module: python/19-web-fastapi (exercises)
Tests: uv run pytest -k notes_core
"""

import hmac


class NotFound(Exception):
    pass


class NoteStore:
    def __init__(self) -> None:
        self._notes: dict[int, str] = {}
        self._next_id = 1

    def create(self, text: str) -> dict:
        note = {"id": self._next_id, "text": text}
        self._notes[self._next_id] = text
        self._next_id += 1
        return note

    def get(self, note_id: int) -> dict:
        if note_id not in self._notes:
            raise NotFound(note_id)
        return {"id": note_id, "text": self._notes[note_id]}

    def delete(self, note_id: int) -> None:
        if self._notes.pop(note_id, None) is None:
            raise NotFound(note_id)

    def page(self, offset: int, limit: int) -> dict:
        ids = sorted(self._notes)
        chunk = ids[offset: offset + limit]
        return {
            "items": [{"id": i, "text": self._notes[i]} for i in chunk],
            "total": len(ids),
            "next_offset": offset + limit if offset + limit < len(ids) else None,
        }


def key_is_valid(provided: str | None, expected: str) -> bool:
    # compare_digest avoids leaking the match length through timing
    return provided is not None and hmac.compare_digest(provided.encode(), expected.encode())


if __name__ == "__main__":
    store = NoteStore()
    store.create("a")
    print(store.page(0, 10), key_is_valid("k", "k"))
