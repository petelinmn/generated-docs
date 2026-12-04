---
title: "Упражнения: Продвинутое тестирование"
lang: ru
track: python
kind: module
doc: exercises
slug: 13-testing-advanced
part: 2
tags: [testing,mocking,test-doubles,property-based-testing,hypothesis,integration-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2, Hypothesis 6.170"
status: draft
updated: 2026-12-04
---

# Упражнения: Продвинутое тестирование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Мок клиента

**Задача:** функция `top_repo(client, user)` берёт репозитории пользователя через `client.repos(user)` и возвращает имя с наибольшим числом звёзд; протестируйте её с `Mock` и проверьте аргументы вызова и обработку пустого списка.

**Ожидаемый результат:** `2 passed`.

<details><summary>Подсказка</summary>

`client.repos.return_value = [...]`, `client.repos.assert_called_once_with("ann")`.

</details>

<details><summary>Решение</summary>

`pyproject.toml`:

```toml
[tool.pytest.ini_options]
asyncio_mode = "strict"
asyncio_default_fixture_loop_scope = "function"
markers = ["integration: needs external services"]
```

`repos.py`:

```python
def top_repo(client, user: str) -> str | None:
    repos = client.repos(user)
    if not repos:
        return None
    return max(repos, key=lambda r: r["stars"])["name"]
```

`test_repos.py`:

```python
from unittest.mock import Mock

from repos import top_repo


def test_top_repo():
    client = Mock()
    client.repos.return_value = [{"name": "a", "stars": 3}, {"name": "b", "stars": 10}]
    assert top_repo(client, "ann") == "b"
    client.repos.assert_called_once_with("ann")


def test_no_repos():
    client = Mock()
    client.repos.return_value = []
    assert top_repo(client, "bob") is None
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

## 2. 🟡 Повторы с side_effect

**Задача:** функция `fetch_with_retry(fetch, url, attempts=3)` повторяет вызов при `ConnectionError`; протестируйте успех со второй попытки и исчерпание попыток, используя `side_effect` и `call_count`.

**Ожидаемый результат:** `2 passed`.

<details><summary>Подсказка</summary>

`Mock(side_effect=[ConnectionError(), "ok"])`.

</details>

<details><summary>Решение</summary>

`pyproject.toml`:

```toml
[tool.pytest.ini_options]
asyncio_mode = "strict"
asyncio_default_fixture_loop_scope = "function"
markers = ["integration: needs external services"]
```

`retry.py`:

```python
def fetch_with_retry(fetch, url: str, attempts: int = 3):
    for attempt in range(1, attempts + 1):
        try:
            return fetch(url)
        except ConnectionError:
            if attempt == attempts:
                raise
```

`test_retry.py`:

```python
from unittest.mock import Mock

import pytest

from retry import fetch_with_retry


def test_succeeds_on_second_attempt():
    fetch = Mock(side_effect=[ConnectionError("down"), "ok"])
    assert fetch_with_retry(fetch, "http://x") == "ok"
    assert fetch.call_count == 2


def test_gives_up():
    fetch = Mock(side_effect=ConnectionError("down"))
    with pytest.raises(ConnectionError):
        fetch_with_retry(fetch, "http://x", attempts=3)
    assert fetch.call_count == 3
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

## 3. 🟡 Свойства сортировки

**Задача:** напишите property-based тесты для своей `merge_sort`: результат упорядочен, является перестановкой входа (`Counter`) и совпадает с `sorted`.

**Ожидаемый результат:** `3 passed`.

<details><summary>Подсказка</summary>

`@given(st.lists(st.integers()))`.

</details>

<details><summary>Решение</summary>

`pyproject.toml`:

```toml
[tool.pytest.ini_options]
asyncio_mode = "strict"
asyncio_default_fixture_loop_scope = "function"
markers = ["integration: needs external services"]
```

`msort.py`:

```python
def merge_sort(xs: list[int]) -> list[int]:
    if len(xs) <= 1:
        return list(xs)
    mid = len(xs) // 2
    left, right = merge_sort(xs[:mid]), merge_sort(xs[mid:])
    out, i, j = [], 0, 0
    while i < len(left) and j < len(right):
        if left[i] <= right[j]:
            out.append(left[i]); i += 1
        else:
            out.append(right[j]); j += 1
    return out + left[i:] + right[j:]
```

`test_msort.py`:

```python
from collections import Counter

from hypothesis import given
from hypothesis import strategies as st

from msort import merge_sort

ints = st.lists(st.integers())


@given(ints)
def test_ordered(xs):
    out = merge_sort(xs)
    assert all(a <= b for a, b in zip(out, out[1:]))


@given(ints)
def test_permutation(xs):
    assert Counter(merge_sort(xs)) == Counter(xs)


@given(ints)
def test_matches_sorted(xs):
    assert merge_sort(xs) == sorted(xs)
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

## 4. 🔴 Асинхронный сервис с фейком

**Задача:** асинхронный `UserService.register(email)` проверяет через репозиторий, что email свободен, сохраняет пользователя и отправляет письмо через `mailer` (`AsyncMock` с `autospec`); репозиторий — фейк. Тесты: успешная регистрация и повторный email.

**Ожидаемый результат:** `2 passed`.

<details><summary>Подсказка</summary>

`create_autospec(Mailer, instance=True)` даёт `AsyncMock` для `async def send`.

</details>

<details><summary>Решение</summary>

`pyproject.toml`:

```toml
[tool.pytest.ini_options]
asyncio_mode = "strict"
asyncio_default_fixture_loop_scope = "function"
markers = ["integration: needs external services"]
```

`users.py`:

```python
class Mailer:
    async def send(self, to: str, text: str) -> None:
        raise NotImplementedError


class InMemoryRepo:
    def __init__(self) -> None:
        self.users: set[str] = set()

    async def exists(self, email: str) -> bool:
        return email in self.users

    async def add(self, email: str) -> None:
        self.users.add(email)


class UserService:
    def __init__(self, repo, mailer: Mailer) -> None:
        self.repo, self.mailer = repo, mailer

    async def register(self, email: str) -> None:
        if await self.repo.exists(email):
            raise ValueError(f"{email} is already registered")
        await self.repo.add(email)
        await self.mailer.send(email, "Welcome!")
```

`test_users.py`:

```python
from unittest.mock import create_autospec

import pytest

from users import InMemoryRepo, Mailer, UserService


@pytest.fixture
def service():
    return UserService(InMemoryRepo(), create_autospec(Mailer, instance=True))


@pytest.mark.asyncio
async def test_register(service):
    await service.register("ann@example.com")
    assert "ann@example.com" in service.repo.users
    service.mailer.send.assert_awaited_once_with("ann@example.com", "Welcome!")


@pytest.mark.asyncio
async def test_duplicate(service):
    await service.register("ann@example.com")
    with pytest.raises(ValueError, match="already registered"):
        await service.register("ann@example.com")
    assert service.mailer.send.await_count == 1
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
