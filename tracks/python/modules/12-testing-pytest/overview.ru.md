---
title: "Тестирование с pytest"
lang: ru
track: python
kind: module
doc: overview
slug: 12-testing-pytest
part: 2
levels: [1, 2, 3, 4]
tags: [testing,pytest,fixtures,parametrize,mocking,unit-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2"
status: draft
updated: 2026-12-04
---

# Тестирование с pytest

🌐 **Русский** · [English](overview.en.md)

> pytest — стандартный инструмент тестирования в Python: тесты-функции с обычным `assert`, фикстуры для подготовки данных, параметризация, маркеры и подмена зависимостей.

## Коротко

Тест — функция `test_*` в файле `test_*.py`, проверяющая результат обычным `assert`. pytest находит тесты сам и при падении показывает значения обеих сторон сравнения. Подготовка данных и ресурсов выносится в **фикстуры** — функции, которые pytest вызывает и передаёт в тест по имени параметра. `parametrize` запускает один тест на наборе входных данных.

## Ключевые идеи

- Обычный `assert` + подробный отчёт благодаря переписыванию assert.
- Фикстуры: внедрение зависимостей по имени, `yield` для очистки, области видимости.
- `conftest.py` — общие фикстуры для каталога.
- `parametrize` — таблица случаев вместо копирования тестов.
- `pytest.raises`, `pytest.approx`, `tmp_path`, `monkeypatch`, `capsys` — готовые инструменты.
- Маркеры (`skip`, `xfail`, свои) и выборка тестов: `-k`, `-m`, `--lf`.

## Минимальный пример

`calc.py`:

```python
def add(a: float, b: float) -> float:
    return a + b


def divide(a: float, b: float) -> float:
    if b == 0:
        raise ZeroDivisionError("cannot divide by zero")
    return a / b
```

`test_calc.py`:

```python
from calc import add, divide


def test_add():
    assert add(2, 3) == 5


def test_divide():
    assert divide(10, 4) == 2.5
```

```console
$ uv run pytest -q
..                                                                       [100%]
2 passed in …s
```

## Когда применять и когда нет

| Ситуация | Подход |
|---|---|
| Чистая логика, функции, классы | юнит-тесты с pytest |
| Код с файлами | `tmp_path` |
| Код с окружением, временем, случайностью | `monkeypatch` или передача зависимости параметром |
| Внешние сервисы (HTTP, БД) | моки и интеграционные тесты ([13 · Продвинутое тестирование](../13-testing-advanced/overview.ru.md)) |
| Проверка свойств на множестве данных | property-based тесты (Hypothesis, модуль 13) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | тесты-функции, assert, запуск и вывод, pytest.raises, approx, фикстуры, tmp_path, parametrize |
| [2. Продвинутая теория](advanced.ru.md) | области видимости фикстур, conftest.py, yield-фикстуры, маркеры, monkeypatch, capsys, конфигурация, покрытие |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn python 12-testing-pytest level 5` |
| 6. Тесты | пока не создан — `/learn python 12-testing-pytest level 6` |

## Связанные материалы

- Раньше: [11 · Файлы и ввод-вывод](../11-files-and-io/overview.ru.md)
- Дальше: [13 · Продвинутое тестирование](../13-testing-advanced/overview.ru.md)
- Аналоги: [C#: модульное тестирование](../../../csharp/modules/16-testing-unit/overview.ru.md), [JavaScript: тестирование](../../../javascript/modules/15-testing/overview.ru.md)
- [Тестирование в Go](../../../golang/modules/07-testing/overview.ru.md)
