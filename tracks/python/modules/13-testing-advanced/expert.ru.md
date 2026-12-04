---
title: "Продвинутое тестирование: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 13-testing-advanced
part: 2
tags: [testing,mocking,test-doubles,property-based-testing,hypothesis,integration-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2, Hypothesis 6.170"
status: draft
updated: 2026-12-04
---

# Продвинутое тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Python 3.15.2, pytest 9.2.0, Hypothesis 6.170.

## Справочник

| `Mock` / `MagicMock` | Назначение |
|---|---|
| `return_value`, `side_effect` | результат, исключение, последовательность, функция |
| `spec`, `spec_set`, `create_autospec`, `seal` | ограничение атрибутов и сигнатур |
| `wraps=obj` | шпион: вызывает настоящий объект и записывает вызовы |
| `called`, `call_count`, `call_args`, `call_args_list`, `mock_calls` | история вызовов |
| `assert_called()`, `assert_called_once()`, `assert_called_with()`, `assert_called_once_with()`, `assert_any_call()`, `assert_has_calls()`, `assert_not_called()` | проверки |
| `reset_mock()`, `configure_mock(**kw)` | сброс и настройка |
| `AsyncMock`: `await_count`, `assert_awaited*()` | асинхронные проверки |
| `call`, `ANY`, `DEFAULT`, `sentinel`, `mock_open` | вспомогательные объекты |

| Инструмент | Назначение |
|---|---|
| pytest-asyncio / anyio | асинхронные тесты |
| Hypothesis | property-based и stateful тесты (`RuleBasedStateMachine`) |
| respx, responses | моки HTTP |
| time-machine, freezegun | подмена времени |
| Testcontainers | настоящие сервисы в контейнерах |
| pytest-xdist | параллельный запуск (`-n auto`) |
| mutmut | мутационное тестирование: качество тестов |
| tox, nox | матрица окружений и версий Python |

## Внутреннее устройство

- **`Mock.__getattr__`** создаёт дочерний мок при первом обращении к атрибуту и кэширует его; дочерние моки записывают вызовы и в `mock_calls` родителя.
- **`patch`** при входе запоминает оригинал (`getattr(target, name)`) и делает `setattr(target, name, mock)`, при выходе возвращает оригинал. Поэтому важен объект-владелец имени.
- **Защита от опечаток**: атрибуты, начинающиеся с `assert`, `assret`, `asert`, `aseert`, `assrt`, а также имена методов проверки без префикса `assert_` (`called_once_with`, `has_calls`; Python 3.12+) поднимают `AttributeError`, если это не настоящий метод (отключается `unsafe=True`).
- **Hypothesis** генерирует данные из «байтового потока» решений; при падении упрощает этот поток (shrinking) и сохраняет найденный пример в базе `.hypothesis/` — следующий запуск проверит его первым.

## Подвохи

### Проверки, которые ничего не проверяют

```python
from unittest.mock import Mock

m = Mock()
m.save("x")
try:
    m.assert_called_once_wiht("y")          # misspelled assertion
except AttributeError as e:
    print("AttributeError:", e)

try:
    m.called_once_with("y")                 # an assertion name without "assert_" (3.12+)
except AttributeError as e:
    print("AttributeError:", str(e).split(". Use")[0])

m.was_called_with("y")                      # any other name: silently a new Mock!
print("was_called_with returned a Mock, nothing was checked")
```

```text
AttributeError: 'assert_called_once_wiht' is not a valid assertion. Use a spec for the mock if 'assert_called_once_wiht' is meant to be an attribute
AttributeError: 'called_once_with' is not a valid assertion
was_called_with returned a Mock, nothing was checked
```

### Мок возвращает мок

```python
from unittest.mock import Mock

repo = Mock()
user = repo.find(42)                # not configured: returns a new Mock
print(bool(user), type(user.name).__name__)        # truthy, any attribute exists
if user:
    print("the test 'found' a user that never existed")
```

```text
True Mock
the test 'found' a user that never existed
```

`seal` запрещает создание новых атрибутов после настройки:

```python
from unittest.mock import Mock, seal

repo = Mock()
repo.find.return_value = {"id": 42}
seal(repo)                          # no new attributes after this point
print(repo.find(42))
try:
    repo.delete(42)
except AttributeError as e:
    print("AttributeError:", e)
```

```text
{'id': 42}
AttributeError: mock.delete
```

### Что и где патчить

`report.py`:

```python
from datetime import datetime


def stamp() -> str:
    return datetime.now().strftime("%Y-%m-%d")
```

`test_report.py`:

```python
from unittest.mock import patch

import pytest

from report import stamp


def test_wrong_target():
    with pytest.raises(TypeError):
        # datetime.datetime is a built-in type: its attributes cannot be patched
        with patch("datetime.datetime.now"):
            pass


def test_right_target():
    with patch("report.datetime") as dt:     # patch the name inside report
        dt.now.return_value.strftime.return_value = "2026-12-04"
        assert stamp() == "2026-12-04"
```

```console
$ uv run pytest -q
..                                                                       [100%]
2 passed in …s
```

Встроенные типы на C (`datetime.datetime`, `str`) нельзя изменить. Патчите имя `datetime` в тестируемом модуле — или передавайте часы параметром.

### Уменьшение контрпримера

`test_shrink.py`:

```python
from hypothesis import given
from hypothesis import strategies as st


def dedupe(xs: list[int]) -> list[int]:
    """Buggy: removes only ADJACENT duplicates."""
    return [x for i, x in enumerate(xs) if i == 0 or xs[i - 1] != x]


@given(st.lists(st.integers()))
def test_dedupe_has_no_duplicates(xs):
    out = dedupe(xs)
    assert len(out) == len(set(out))
```

```console
$ uv run pytest -q --tb=line
F                                                                        [100%]
================================== FAILURES ===================================
E   assert 3 == 2
     +  where 3 = len([1, 0, 1])
     +  and   2 = len({0, 1})
     +    where {0, 1} = set([1, 0, 1])
    Failing test case: test_dedupe_has_no_duplicates(
        xs=[1, 0, 1],
    )
test_shrink.py:13: assert 3 == 2
=========================== short test summary info ===========================
FAILED test_shrink.py::test_dedupe_has_no_duplicates - assert 3 == 2
1 failed in …s
```

Сначала Hypothesis находит ошибку на случайном длинном списке, а показывает минимальный контрпример — `[0, 1, 0]`: повтор не по соседству.

### Моки и рефакторинг

Тест, проверяющий `repo.save.assert_called_once_with(...)`, сломается, если код начнёт сохранять пакетом, хотя поведение не изменилось. Тест с фейком проверит результат (`repo.items == [...]`) и переживёт рефакторинг.

## Компромиссы и альтернативы

- **Моки или фейки**: моки быстро написать, но они повторяют реализацию; фейки требуют кода, но тесты проверяют поведение и устойчивы.
- **Юнит или интеграционные тесты**: юнит-тесты быстры и точны; интеграционные ловят ошибки на стыках (SQL, сериализация, конфигурация). Нужны оба — пирамида тестирования.
- **Примеры или свойства**: примеры понятнее и документируют поведение; свойства находят граничные случаи. Сочетайте.
- **`patch` или внедрение зависимостей**: если для теста нужен глубокий `patch`, это сигнал, что зависимость стоит передавать явно.

## Вопросы с собеседований

<details><summary>1. Чем мок отличается от стаба и фейка?</summary>

Стаб возвращает заготовленные ответы; мок ещё и проверяет, как его вызвали; фейк — упрощённая рабочая реализация (словарь вместо БД). Фейки делают тесты устойчивее к рефакторингу.

→ [basics](basics.ru.md#тестовые-двойники)

</details>

<details><summary>2. Где нужно применять `patch`?</summary>

Там, где имя ищется во время выполнения: `patch("notify.smtplib.SMTP")`, если `notify` делает `import smtplib`; при `from x import f` — `patch("module_under_test.f")`.

→ [basics](basics.ru.md#patch)

</details>

<details><summary>3. Зачем `autospec`?</summary>

Мок получает сигнатуры настоящего объекта: опечатка в методе — `AttributeError`, неверные аргументы — `TypeError`. Без него мок принимает всё.

→ [advanced](advanced.ru.md#autospec)

</details>

<details><summary>4. Чем `side_effect` отличается от `return_value`?</summary>

`return_value` — одно значение; `side_effect` — исключение, последовательность результатов или функция.

→ [basics](basics.ru.md#mock)

</details>

<details><summary>5. Как мокать асинхронный код?</summary>

`AsyncMock` (или автоматически для `async def` при `autospec`); проверки — `assert_awaited*`.

→ [advanced](advanced.ru.md#asyncmock)

</details>

<details><summary>6. Что такое property-based тестирование?</summary>

Тест описывает свойство, верное для всех входных данных; Hypothesis генерирует сотни примеров и при падении уменьшает (shrink) контрпример до минимального.

→ [basics](basics.ru.md#property-based-тесты)

</details>

<details><summary>7. Почему тест с `m.was_called_with(...)` всегда проходит?</summary>

Это не метод проверки, а новый атрибут мока — вызов ничего не проверяет. Python ловит опечатки с префиксами `assert`/`assret`/… и имена методов проверки без `assert_` (`called_once_with`, 3.12+), но не произвольные имена. Защищает `spec`/`autospec`.

→ [expert](expert.ru.md#проверки-которые-ничего-не-проверяют)

</details>

<details><summary>8. Почему ненастроенный мок опасен?</summary>

Он возвращает новые моки на любые вызовы — они истинны и имеют любые атрибуты, поэтому ошибочный код «работает». Помогают `spec`/`autospec` и `seal`.

→ [expert](expert.ru.md#мок-возвращает-мок)

</details>

<details><summary>9. Как тестировать код, зависящий от времени?</summary>

Передавать часы зависимостью (фейковые часы), либо подменять через библиотеки `time-machine`/`freezegun`.

→ [advanced](advanced.ru.md#время)

</details>

<details><summary>10. Как организовать интеграционные тесты?</summary>

Отдельный маркер, фикстура проверяет доступность сервиса и делает `pytest.skip`; в CI сервис поднимается контейнером (Testcontainers, service containers).

→ [advanced](advanced.ru.md#интеграционные-тесты)

</details>

<details><summary>11. Когда моки вредны?</summary>

Когда тест проверяет детали реализации (какие методы вызваны), а не результат — тест ломается при любом рефакторинге. Мокайте границы системы (сеть, время, внешние API).

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>

<details><summary>12. Почему нельзя пропатчить `datetime.datetime.now`?</summary>

`datetime.datetime` — встроенный тип на C, его атрибуты не изменяются. Патчат имя `datetime` в тестируемом модуле или передают часы зависимостью.

→ [expert](expert.ru.md#что-и-где-патчить)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [12 · Тестирование с pytest](../12-testing-pytest/expert.ru.md)
- [Software design](../../../software-design/overview.ru.md) — внедрение зависимостей

## Источники

- [unittest.mock: Mock class](https://docs.python.org/3/library/unittest.mock.html#the-mock-class)
- [unittest.mock.seal](https://docs.python.org/3/library/unittest.mock.html#sealing-mocks)
- [unittest.mock: Where to patch](https://docs.python.org/3/library/unittest.mock.html#where-to-patch)
- [Hypothesis: How shrinking works](https://hypothesis.readthedocs.io/en/latest/explanation/)
- [Hypothesis: Stateful testing](https://hypothesis.readthedocs.io/en/latest/stateful.html)
- [mutmut](https://mutmut.readthedocs.io/en/latest/)
