---
title: "Unit tests: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 02-unit-tests
part: 1
tags: [unit-testing, pytest, xunit, parametrized-tests, fixtures]
versions: "pytest 9, xUnit v3, .NET 11, Python 3.15"
status: draft
updated: 2026-12-16
---

# Unit tests: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Fixture lifetime

```python
import pytest

LOG = []


@pytest.fixture(scope="module")
def server():
    LOG.append("start server")
    yield "server"
    LOG.append("stop server")


@pytest.fixture
def session(server):
    LOG.append("open session")
    yield f"session on {server}"
    LOG.append("close session")


def test_one(session):
    assert session == "session on server"


def test_two(session):
    assert LOG == ["start server", "open session", "close session", "open session"]
```

```text
..                                                                       [100%]
2 passed in 0.62s
```

`yield` splits a fixture into setup and teardown. The teardown runs after a failed test too.

| `scope` | Created once per |
|---|---|
| `function` (default) | test |
| `class` | class |
| `module` | file |
| `session` | whole run |

## Built-in fixtures

```python
import os
from pathlib import Path


def save_report(path: Path, text: str) -> None:
    path.write_text(f"{os.environ.get('APP_NAME', 'app')}: {text}", encoding="utf-8")
    print("saved", path.name)


def test_save_report(tmp_path, monkeypatch, capsys):
    monkeypatch.setenv("APP_NAME", "shop")  # restored after the test
    target = tmp_path / "report.txt"
    save_report(target, "ok")
    assert target.read_text(encoding="utf-8") == "shop: ok"
    assert capsys.readouterr().out == "saved report.txt\n"
```

```text
.                                                                        [100%]
1 passed in 0.59s
```

`tmp_path` is an empty temporary folder, `monkeypatch` makes temporary changes to the environment and attributes, `capsys` captures output.

## Shared fixtures

Fixtures from `conftest.py` are available to all tests in that folder and below without an import.

## Shared context in xUnit

| Need | Means |
|---|---|
| new state per test | constructor and `Dispose` / `DisposeAsync` |
| asynchronous setup | `IAsyncLifetime` (in v3 the methods return `ValueTask`) |
| one object per class | `IClassFixture<T>` |
| one object for several classes | `[CollectionDefinition]` + `[Collection]` |
| one object per assembly | `[assembly: AssemblyFixture(typeof(T))]` (v3) |

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [pytest: How to use fixtures](https://docs.pytest.org/en/stable/how-to/fixtures.html)
- [pytest: Parametrizing tests](https://docs.pytest.org/en/stable/how-to/parametrize.html)
- [xUnit.net: Shared context between tests](https://xunit.net/docs/shared-context)
- [xUnit.net: What is new in v3](https://xunit.net/docs/getting-started/v3/whats-new)
