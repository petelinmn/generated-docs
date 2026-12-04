---
title: "Упражнения: Тестирование с pytest"
lang: ru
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

# Упражнения: Тестирование с pytest

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Тесты для функции

**Задача:** напишите тесты для `is_palindrome(text)`: обычные случаи через `parametrize`, пустая строка, `TypeError` для не-строки.

**Ожидаемый результат:** `6 passed`.

<details><summary>Подсказка</summary>

`@pytest.mark.parametrize(("text", "expected"), [...])` и `pytest.raises(TypeError)`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Фикстура с очисткой

**Задача:** фикстура `store` создаёт `JsonStore` в `tmp_path` и после теста проверяет, что временных файлов `*.tmp` не осталось; два теста: сохранение и загрузка, пустое хранилище.

**Ожидаемый результат:** `2 passed`.

<details><summary>Подсказка</summary>

`yield store`, затем `assert not list(tmp_path.glob("*.tmp"))`.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Подмена окружения и времени

**Задача:** функция `greeting()` возвращает «Good morning»/«Good evening» по часу из `clock()` и имя из переменной `USER_NAME`; протестируйте оба варианта через `monkeypatch`, не трогая реальное время.

**Ожидаемый результат:** `3 passed`.

<details><summary>Подсказка</summary>

`monkeypatch.setattr(greet, "clock", lambda: datetime(2026, 1, 1, 8))` и `monkeypatch.setenv`.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Контракт для реализаций

**Задача:** две реализации кэша (`DictCache`, `LRUCache(maxsize)`) должны проходить один набор тестов: параметризованная фикстура `cache` и общие тесты; отдельный тест — вытеснение только для LRU.

**Ожидаемый результат:** `5 passed`.

<details><summary>Подсказка</summary>

`@pytest.fixture(params=[DictCache, lambda: LRUCache(10)], ids=["dict", "lru"])`.

</details>

<details><summary>Решение</summary>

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
