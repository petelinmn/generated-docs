---
title: "Exercises: Advanced testing"
lang: en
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

# Exercises: Advanced testing

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 A client mock

**Task:** a function `top_repo(client, user)` gets a user's repositories with `client.repos(user)` and returns the name with the most stars; test it with a `Mock` and check the call arguments and the handling of an empty list.

**Expected result:** `2 passed`.

<details><summary>Hint</summary>

`client.repos.return_value = [...]`, `client.repos.assert_called_once_with("ann")`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 Retries with side_effect

**Task:** a function `fetch_with_retry(fetch, url, attempts=3)` repeats the call on `ConnectionError`; test success on the second attempt and running out of attempts using `side_effect` and `call_count`.

**Expected result:** `2 passed`.

<details><summary>Hint</summary>

`Mock(side_effect=[ConnectionError(), "ok"])`.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 Sorting properties

**Task:** write property-based tests for your own `merge_sort`: the result is ordered, is a permutation of the input (`Counter`) and equals `sorted`.

**Expected result:** `3 passed`.

<details><summary>Hint</summary>

`@given(st.lists(st.integers()))`.

</details>

<details><summary>Solution</summary>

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

## 4. 🔴 An async service with a fake

**Task:** an async `UserService.register(email)` checks through a repository that the email is free, saves the user and sends a letter through `mailer` (an `AsyncMock` with `autospec`); the repository is a fake. Tests: a successful registration and a duplicate email.

**Expected result:** `2 passed`.

<details><summary>Hint</summary>

`create_autospec(Mailer, instance=True)` gives an `AsyncMock` for `async def send`.

</details>

<details><summary>Solution</summary>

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
