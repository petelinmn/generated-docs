---
title: "Exercises: Testing with pytest"
lang: en
track: python
kind: module
doc: exercises
slug: 12-testing-pytest
part: 2
tags: [testing,pytest,fixtures,parametrize,mocking,unit-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2"
status: draft
updated: 2026-12-04
---

# Exercises: Testing with pytest

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 Tests for a function

**Task:** write tests for `is_palindrome(text)`: ordinary cases with `parametrize`, an empty string, `TypeError` for a non-string.

**Expected result:** `6 passed`.

<details><summary>Hint</summary>

`@pytest.mark.parametrize(("text", "expected"), [...])` and `pytest.raises(TypeError)`.

</details>

<details><summary>Solution</summary>

`pal.py`:

```python
def is_palindrome(text: str) -> bool:
    if not isinstance(text, str):
        raise TypeError("text must be a string")
    clean = [c.lower() for c in text if c.isalnum()]
    return clean == clean[::-1]
```

`test_pal.py`:

```python
import pytest

from pal import is_palindrome


@pytest.mark.parametrize(
    ("text", "expected"),
    [("level", True), ("A man, a plan, a canal: Panama", True), ("python", False), ("Ab", False)],
)
def test_is_palindrome(text, expected):
    assert is_palindrome(text) is expected


def test_empty():
    assert is_palindrome("")


def test_not_a_string():
    with pytest.raises(TypeError, match="string"):
        is_palindrome(121)
```

```python
import subprocess, sys
r = subprocess.run([sys.executable, "-m", "pytest", "-q", "-p", "no:cacheprovider"], capture_output=True, text=True)
print(r.stdout.strip().splitlines()[-1].split(" in ")[0])
```

```text
6 passed
```

</details>

## 2. 🟡 A fixture with teardown

**Task:** a fixture `store` creates a `JsonStore` in `tmp_path` and after the test checks that no temporary `*.tmp` files remain; two tests: save and load, an empty store.

**Expected result:** `2 passed`.

<details><summary>Hint</summary>

`yield store`, then `assert not list(tmp_path.glob("*.tmp"))`.

</details>

<details><summary>Solution</summary>

`store.py`:

```python
import json
import os
import tempfile
from pathlib import Path


class JsonStore:
    def __init__(self, base: Path) -> None:
        self.base, self.path = base, base / "state.json"

    def load(self) -> dict:
        return json.loads(self.path.read_text(encoding="utf-8")) if self.path.exists() else {}

    def save(self, data: dict) -> None:
        fd, tmp = tempfile.mkstemp(dir=self.base, suffix=".tmp")
        with os.fdopen(fd, "w", encoding="utf-8") as f:
            json.dump(data, f)
        os.replace(tmp, self.path)
```

`test_store.py`:

```python
import pytest

from store import JsonStore


@pytest.fixture
def store(tmp_path):
    s = JsonStore(tmp_path)
    yield s
    assert not list(tmp_path.glob("*.tmp")), "temporary files left behind"


def test_roundtrip(store):
    store.save({"runs": 1})
    assert store.load() == {"runs": 1}


def test_empty(store):
    assert store.load() == {}
```

```python
import subprocess, sys
r = subprocess.run([sys.executable, "-m", "pytest", "-q", "-p", "no:cacheprovider"], capture_output=True, text=True)
print(r.stdout.strip().splitlines()[-1].split(" in ")[0])
```

```text
2 passed
```

</details>

## 3. 🟡 Replacing the environment and time

**Task:** a function `greeting()` returns "Good morning"/"Good evening" by the hour from `clock()` and a name from the `USER_NAME` variable; test both variants with `monkeypatch` without touching the real time.

**Expected result:** `3 passed`.

<details><summary>Hint</summary>

`monkeypatch.setattr(greet, "clock", lambda: datetime(2026, 1, 1, 8))` and `monkeypatch.setenv`.

</details>

<details><summary>Solution</summary>

`greet.py`:

```python
import os
from datetime import datetime


def clock() -> datetime:
    return datetime.now()


def greeting() -> str:
    part = "morning" if clock().hour < 12 else "evening"
    return f"Good {part}, {os.environ.get('USER_NAME', 'guest')}!"
```

`test_greet.py`:

```python
from datetime import datetime

import pytest

import greet


@pytest.mark.parametrize(("hour", "part"), [(8, "morning"), (20, "evening")])
def test_greeting(monkeypatch, hour, part):
    monkeypatch.setattr(greet, "clock", lambda: datetime(2026, 1, 1, hour))
    monkeypatch.setenv("USER_NAME", "Ann")
    assert greet.greeting() == f"Good {part}, Ann!"


def test_guest(monkeypatch):
    monkeypatch.setattr(greet, "clock", lambda: datetime(2026, 1, 1, 9))
    monkeypatch.delenv("USER_NAME", raising=False)
    assert greet.greeting() == "Good morning, guest!"
```

```python
import subprocess, sys
r = subprocess.run([sys.executable, "-m", "pytest", "-q", "-p", "no:cacheprovider"], capture_output=True, text=True)
print(r.stdout.strip().splitlines()[-1].split(" in ")[0])
```

```text
3 passed
```

</details>

## 4. 🔴 A contract for implementations

**Task:** two cache implementations (`DictCache`, `LRUCache(maxsize)`) must pass one test suite: a parametrized fixture `cache` and shared tests; a separate test — eviction only for LRU.

**Expected result:** `5 passed`.

<details><summary>Hint</summary>

`@pytest.fixture(params=[DictCache, lambda: LRUCache(10)], ids=["dict", "lru"])`.

</details>

<details><summary>Solution</summary>

`caches.py`:

```python
from collections import OrderedDict


class DictCache:
    def __init__(self) -> None:
        self._d: dict = {}

    def get(self, key, default=None):
        return self._d.get(key, default)

    def put(self, key, value) -> None:
        self._d[key] = value


class LRUCache:
    def __init__(self, maxsize: int) -> None:
        self.maxsize, self._d = maxsize, OrderedDict()

    def get(self, key, default=None):
        if key not in self._d:
            return default
        self._d.move_to_end(key)
        return self._d[key]

    def put(self, key, value) -> None:
        self._d[key] = value
        self._d.move_to_end(key)
        if len(self._d) > self.maxsize:
            self._d.popitem(last=False)
```

`test_caches.py`:

```python
import pytest

from caches import DictCache, LRUCache


@pytest.fixture(params=[DictCache, lambda: LRUCache(10)], ids=["dict", "lru"])
def cache(request):
    return request.param()


def test_put_get(cache):
    cache.put("a", 1)
    assert cache.get("a") == 1


def test_missing(cache):
    assert cache.get("nope", "default") == "default"


def test_lru_evicts_oldest():
    c = LRUCache(2)
    c.put("a", 1)
    c.put("b", 2)
    c.get("a")                 # "a" becomes the most recent
    c.put("c", 3)
    assert c.get("b") is None and c.get("a") == 1
```

```python
import subprocess, sys
r = subprocess.run([sys.executable, "-m", "pytest", "-q", "-p", "no:cacheprovider"], capture_output=True, text=True)
print(r.stdout.strip().splitlines()[-1].split(" in ")[0])
```

```text
5 passed
```

</details>
