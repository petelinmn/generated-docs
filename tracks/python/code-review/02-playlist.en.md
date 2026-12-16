---
title: "02 · A user's playlist"
lang: en
track: python
kind: code-review
doc: task
slug: 02-playlist
part: 1
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 02 · A user's playlist 🟢

🌐 [Русский](02-playlist.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A music service is adding playlists. Requirements:

- Every user has their own list of tracks; a new playlist is empty unless tracks are passed.
- `add` appends a track.
- `remove_short` removes **all** tracks shorter than the given duration.
- `by_duration` returns the tracks ordered by duration and does **not change** the order inside the playlist.

## Code

`playlist.py`:

```python
from dataclasses import dataclass


@dataclass
class Track:
    title: str
    seconds: int


class Playlist:
    history = []

    def __init__(self, owner: str, tracks: list[Track] = []):
        self.owner = owner
        self.tracks = tracks

    def add(self, track: Track) -> None:
        self.tracks.append(track)
        self.history.append(track.title)

    def remove_short(self, min_seconds: int) -> None:
        for track in self.tracks:
            if track.seconds < min_seconds:
                self.tracks.remove(track)

    def by_duration(self) -> list[Track]:
        self.tracks.sort(key=lambda t: t.seconds)
        return self.tracks

    def total_seconds(self) -> int:
        return sum(t.seconds for t in self.tracks)
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 11 · blocker · the history is shared by all users**

`history` is declared in the class body, so there is one list for all instances. `self.history.append` does not create an instance attribute, it mutates the shared one. Users see each other's history. Create the list in `__init__`.

**PR comment:** "`history` is a class attribute and shared. Move it into `__init__`"

</details>

<details><summary>Problem 2</summary>

**Line 13 · blocker · a mutable default value**

The default is evaluated once, when the function is defined. All playlists without an explicit list get the same one. Use `None` and create the list inside; also copy the passed list so that outside code cannot change the playlist.

**PR comment:** "Mutable default: tracks leak between users"

</details>

<details><summary>Problem 3</summary>

**Line 24 · important · removing while iterating**

A list iterator walks by index. After `remove` the elements shift and the next one is skipped: of two short tracks in a row one survives. Build a new list: `[t for t in self.tracks if t.seconds >= min_seconds]`.

**PR comment:** "Neighbouring short tracks are skipped. Filter into a new list"

</details>

<details><summary>Problem 4</summary>

**Line 27 · important · a getter reorders the tracks**

`list.sort` sorts in place, while the requirement says the order stays. Use `sorted(...)`: it returns a new list, and the caller gets no reference to the internal one.

**PR comment:** "`by_duration` destroys the playlist order: use `sorted`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 31.** `sum` over a generator expression without square brackets is fine: no intermediate list is needed. An empty playlist gives `0`.

</details>

<details><summary>Comments that do not count</summary>

`Track` could be `frozen=True`. `owner` is not used anywhere. No tests.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/playlist.py](code/fixed/playlist.py), [code/tests/test_playlist.py](code/tests/test_playlist.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_playlist.py
```

</details>

<details><summary>Related materials</summary>

- [OOP](../modules/05-oop/overview.en.md)
- [Types and data structures](../modules/02-types-and-data-structures/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Default argument values](https://docs.python.org/3/tutorial/controlflow.html#default-argument-values)
- [Class and instance variables](https://docs.python.org/3/tutorial/classes.html#class-and-instance-variables)

</details>
