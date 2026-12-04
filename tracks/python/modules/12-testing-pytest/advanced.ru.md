---
title: "Тестирование с pytest: продвинутая теория"
lang: ru
track: python
kind: module
doc: advanced
slug: 12-testing-pytest
part: 2
tags: [testing,pytest,fixtures,parametrize,mocking,unit-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2"
status: draft
updated: 2026-12-04
---

# Тестирование с pytest: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Python 3.15.2, pytest 9.2.0.

## Области видимости и yield-фикстуры

`conftest.py`:

```python
import pytest


@pytest.fixture(scope="session")
def database():
    print("\n[connect database]")
    db = {"users": []}
    yield db                       # the code after yield is the teardown
    print("\n[close database]")


@pytest.fixture
def user(database):                # fixtures can depend on fixtures
    database["users"].append("ann")
    yield "ann"
    database["users"].remove("ann")
```

`test_db.py`:

```python
def test_one(database, user):
    assert database["users"] == ["ann"]


def test_two(database, user):
    assert user in database["users"]


def test_three(database):
    assert database["users"] == []
```

```console
$ uv run pytest -q -s

[connect database]
...
[close database]

3 passed in …s
```

- Код до `yield` — подготовка, после — очистка; очистка выполняется и при падении теста.
- `scope="session"` — фикстура создаётся один раз на весь запуск (дорогие ресурсы: соединение, контейнер); `function` — для каждого теста.
- Фикстура может зависеть от других фикстур.
- `conftest.py` делает фикстуры доступными всем тестам каталога без импорта.
- `-s` отключает перехват вывода — видны `print`.

| `scope` | Создаётся |
|---|---|
| `function` (по умолчанию) | для каждого теста |
| `class` | для каждого класса `Test*` |
| `module` | для каждого файла |
| `package` | для каждого пакета тестов |
| `session` | один раз за запуск |

## Параметризованные фикстуры

`test_backends.py`:

```python
import pytest


@pytest.fixture(params=["memory", "sqlite"])
def storage(request):               # every test that uses it runs twice
    return {"kind": request.param, "data": {}}


def test_put_get(storage):
    storage["data"]["k"] = 1
    assert storage["data"]["k"] == 1
```

```console
$ uv run pytest -v
============================= test session starts =============================
platform win32 -- Python 3.15.2, pytest-9.2.0
collecting ... collected 2 items

test_backends.py::test_put_get[memory] PASSED                            [ 50%]
test_backends.py::test_put_get[sqlite] PASSED                            [100%]

============================== 2 passed in …s ==============================
```

`params=` запускает каждый использующий фикстуру тест для каждого значения — удобно, чтобы прогнать тесты на нескольких реализациях.

## parametrize: сетка и идентификаторы

`test_ids.py`:

```python
import pytest


@pytest.mark.parametrize("a", [1, 2])
@pytest.mark.parametrize("b", [10, 20])
def test_grid(a, b):                 # 2 x 2 = 4 tests
    assert a < b


@pytest.mark.parametrize(
    "value",
    [
        pytest.param("42", id="digits"),
        pytest.param(" 7 ", id="spaces"),
        pytest.param("x", id="letter", marks=pytest.mark.xfail(raises=ValueError)),
    ],
)
def test_int(value):
    assert int(value) > 0
```

```console
$ uv run pytest -v
============================= test session starts =============================
platform win32 -- Python 3.15.2, pytest-9.2.0
collecting ... collected 7 items

test_ids.py::test_grid[10-1] PASSED                                      [ 14%]
test_ids.py::test_grid[10-2] PASSED                                      [ 28%]
test_ids.py::test_grid[20-1] PASSED                                      [ 42%]
test_ids.py::test_grid[20-2] PASSED                                      [ 57%]
test_ids.py::test_int[digits] PASSED                                     [ 71%]
test_ids.py::test_int[spaces] PASSED                                     [ 85%]
test_ids.py::test_int[letter] XFAIL                                      [100%]

======================== 6 passed, 1 xfailed in …s =========================
```

Два декоратора `parametrize` дают декартово произведение. `pytest.param(..., id=..., marks=...)` задаёт имя случая и маркеры для отдельного набора.

## Маркеры

`pyproject.toml`:

```toml
[tool.pytest.ini_options]
markers = ["slow: long-running tests"]
```

`test_marks.py`:

```python
import sys

import pytest


@pytest.mark.slow
def test_big_report():
    assert sum(range(10_000)) == 49_995_000


@pytest.mark.skip(reason="feature is not implemented")
def test_export():
    ...


@pytest.mark.skipif(sys.platform != "linux", reason="Linux only")
def test_proc():
    assert open("/proc/self/status").read()


@pytest.mark.xfail(reason="known float issue", strict=True)
def test_known_bug():
    assert 0.1 + 0.2 == 0.3


def test_fast():
    assert True
```

```console
$ uv run pytest -q -rsx -m not slow
ssx.                                                                     [100%]
=========================== short test summary info ===========================
SKIPPED [1] test_marks.py:11: feature is not implemented
SKIPPED [1] test_marks.py:16: Linux only
XFAIL test_marks.py::test_known_bug - known float issue
1 passed, 2 skipped, 1 deselected, 1 xfailed in …s
```

| Маркер | Значит |
|---|---|
| `skip(reason=)` | не запускать |
| `skipif(условие, reason=)` | не запускать при условии |
| `xfail(reason=, strict=, raises=)` | ожидается падение |
| `parametrize` | набор входных данных |
| `usefixtures("name")` | применить фикстуру без параметра |
| свои (`slow`, `integration`) | для выборки через `-m` |

Свои маркеры объявляют в конфигурации — с `--strict-markers` опечатка в имени маркера станет ошибкой. `-rsx` выводит причины пропусков и xfail.

## monkeypatch

`weather.py`:

```python
import os
import random


def api_key() -> str:
    key = os.environ.get("WEATHER_KEY")
    if not key:
        raise RuntimeError("WEATHER_KEY is not set")
    return key


def roll_forecast() -> str:
    return random.choice(["sun", "rain", "snow"])
```

`test_weather.py`:

```python
import pytest

import weather


def test_api_key(monkeypatch):
    monkeypatch.setenv("WEATHER_KEY", "test-key")      # undone after the test
    assert weather.api_key() == "test-key"


def test_missing_key(monkeypatch):
    monkeypatch.delenv("WEATHER_KEY", raising=False)
    with pytest.raises(RuntimeError, match="not set"):
        weather.api_key()


def test_forecast(monkeypatch):
    monkeypatch.setattr(weather.random, "choice", lambda options: options[-1])
    assert weather.roll_forecast() == "snow"
```

```console
$ uv run pytest -q
...                                                                      [100%]
3 passed in …s
```

| Метод | Подменяет |
|---|---|
| `setenv`, `delenv` | переменные окружения |
| `setattr(obj, "name", value)` | атрибут модуля, класса или объекта |
| `setitem`, `delitem` | элемент словаря |
| `chdir`, `syspath_prepend` | текущий каталог, `sys.path` |

Подменяйте там, где имя **используется** (`weather.random`), а не где определено. Для сложных моков — `unittest.mock` ([13 · Продвинутое тестирование](../13-testing-advanced/overview.ru.md)).

## capsys и caplog

`cli.py`:

```python
import logging
import sys

log = logging.getLogger("cli")


def main(args: list[str]) -> int:
    if not args:
        print("usage: cli NAME", file=sys.stderr)
        return 2
    log.warning("greeting %s", args[0])
    print(f"Hello, {args[0]}!")
    return 0
```

`test_cli.py`:

```python
import logging

from cli import main


def test_greets(capsys):
    assert main(["Ann"]) == 0
    out, err = capsys.readouterr()
    assert out == "Hello, Ann!\n"
    assert err == ""


def test_usage(capsys):
    assert main([]) == 2
    assert "usage" in capsys.readouterr().err


def test_logs(caplog):
    with caplog.at_level(logging.WARNING):
        main(["Bob"])
    assert caplog.messages == ["greeting Bob"]
```

```console
$ uv run pytest -q
...                                                                      [100%]
3 passed in …s
```

`capsys.readouterr()` возвращает перехваченные `stdout` и `stderr`; `caplog` — записи логов.

## Конфигурация

`pyproject.toml`:

```toml
[dependency-groups]
dev = ["pytest>=9", "pytest-cov>=7"]

[tool.pytest.ini_options]
testpaths = ["tests"]
addopts = ["-ra", "--strict-markers", "--strict-config"]
markers = [
    "slow: long-running tests",
    "integration: needs external services",
]
xfail_strict = true
```

- `testpaths` — где искать тесты; `addopts` — опции по умолчанию.
- `-ra` — краткая сводка по всем не пройденным; `--strict-markers` и `--strict-config` — ошибки при опечатках.
- `xfail_strict = true` — неожиданный успех `xfail` становится ошибкой.

## Покрытие

`shop.py`:

```python
def price(qty: int, unit: float, vip: bool = False) -> float:
    total = qty * unit
    if vip:
        total *= 0.9
    if qty >= 100:
        return round(total * 0.95, 2)
    return round(total, 2)
```

`test_shop.py`:

```python
from shop import price


def test_regular():
    assert price(2, 10) == 20


def test_vip():
    assert price(1, 10, vip=True) == 9
```

```console
$ uv run pytest -q --cov=shop --cov-branch --cov-report=term-missing
..                                                                       [100%]
=============================== tests coverage ================================
_______________ coverage: platform win32, python 3.15.2-final-0 _______________

Name      Stmts   Miss Branch BrPart  Cover   Missing
-----------------------------------------------------
shop.py       7      1      4      1    82%   6
-----------------------------------------------------
TOTAL         7      1      4      1    82%
2 passed in …s
```

Покрытие (`pytest-cov` на основе `coverage.py`, установка `uv add --dev pytest-cov`) показывает невыполненные строки (`Missing`), а с `--cov-branch` — и непройденные ветки. Здесь не протестирована скидка за объём (`qty >= 100`). Высокий процент не гарантирует качества тестов, но непокрытые ветки — повод добавить тест.

## Best practices

- Один тест — одно поведение; имя описывает сценарий (`test_add_existing_item_increases_qty`).
- Структура Arrange — Act — Assert.
- Фикстуры для подготовки, `parametrize` для вариантов.
- Без сети, текущего времени и случайности — подменяйте или передавайте зависимости.
- Быстрые тесты по умолчанию, медленные — с маркером.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [13 · Продвинутое тестирование](../13-testing-advanced/overview.ru.md)
- [C#: интеграционное тестирование](../../../csharp/modules/17-testing-integration/overview.ru.md)

## Источники

- [pytest: How to use fixtures](https://docs.pytest.org/en/stable/how-to/fixtures.html)
- [pytest: How to mark test functions](https://docs.pytest.org/en/stable/how-to/mark.html)
- [pytest: How to monkeypatch](https://docs.pytest.org/en/stable/how-to/monkeypatch.html)
- [pytest: How to capture stdout/stderr](https://docs.pytest.org/en/stable/how-to/capture-stdout-stderr.html)
- [pytest: Configuration](https://docs.pytest.org/en/stable/reference/customize.html)
- [pytest-cov](https://pytest-cov.readthedocs.io/en/latest/)
