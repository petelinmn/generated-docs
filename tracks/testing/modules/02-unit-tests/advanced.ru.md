---
title: "Юнит-тесты: продвинутая теория"
lang: ru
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

# Юнит-тесты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Время жизни фикстуры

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

`yield` делит фикстуру на подготовку и уборку. Уборка выполняется и после упавшего теста.

| `scope` | Создаётся раз на |
|---|---|
| `function` (по умолчанию) | тест |
| `class` | класс |
| `module` | файл |
| `session` | весь запуск |

## Встроенные фикстуры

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

`tmp_path` — пустая временная папка, `monkeypatch` — временные изменения окружения и атрибутов, `capsys` — перехват вывода.

## Общие фикстуры

Фикстуры из `conftest.py` доступны всем тестам в этой папке и ниже без импорта.

## Общий контекст в xUnit

| Нужно | Средство |
|---|---|
| новое состояние на тест | конструктор и `Dispose` / `DisposeAsync` |
| асинхронная подготовка | `IAsyncLifetime` (в v3 методы возвращают `ValueTask`) |
| один объект на класс | `IClassFixture<T>` |
| один объект на несколько классов | `[CollectionDefinition]` + `[Collection]` |
| один объект на сборку | `[assembly: AssemblyFixture(typeof(T))]` (v3) |

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [pytest: How to use fixtures](https://docs.pytest.org/en/stable/how-to/fixtures.html)
- [pytest: Parametrizing tests](https://docs.pytest.org/en/stable/how-to/parametrize.html)
- [xUnit.net: Shared context between tests](https://xunit.net/docs/shared-context)
- [xUnit.net: What is new in v3](https://xunit.net/docs/getting-started/v3/whats-new)
