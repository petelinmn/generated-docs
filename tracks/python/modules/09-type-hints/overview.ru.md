---
title: "Аннотации типов"
lang: ru
track: python
kind: module
doc: overview
slug: 09-type-hints
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [type-hints,static-typing,mypy,generics,protocols,typing]
versions: "Python 3.12+ (examples: 3.15), mypy 2.4"
status: draft
updated: 2026-12-09
---

# Аннотации типов

🌐 **Русский** · [English](overview.en.md)

> Аннотации типов (type hints) в Python: как описывать типы переменных, функций и классов, проверять их статически через mypy/pyright и использовать обобщения, протоколы и сужение типов.

## Коротко

Аннотации — необязательные пометки `x: int`, `def f(a: str) -> bool`. Интерпретатор их **не проверяет**: это метаданные. Проверку выполняет статический анализатор (mypy, pyright) до запуска, а IDE использует их для подсказок. Аннотации также читают библиотеки: dataclasses, pydantic, FastAPI.

## Ключевые идеи

- `list[int]`, `dict[str, int]`, `tuple[int, ...]` — встроенные обобщённые типы (3.9+).
- `X | None` — значение может отсутствовать; перед использованием тип сужают.
- `Any` отключает проверку, `object` — безопасный «что угодно».
- Обобщения: `def first[T](xs: list[T]) -> T` (синтаксис 3.12+).
- `Protocol` — структурная типизация без наследования.
- `TypedDict`, `Literal`, `Final`, `Callable`, `overload`, `Self`, `TypeIs`.

## Минимальный пример

```python
def find_user(users: dict[int, str], uid: int) -> str | None:
    return users.get(uid)


name = find_user({1: "ann"}, 2)
print(name.upper())          # may be None

if name is not None:
    print(name.upper())      # narrowed to str here
```

```console
$ mypy app.py
app.py:6: error: Item "None" of "str | None" has no attribute "upper"  [union-attr]
Found 1 error in 1 file (checked 1 source file)
```

## Когда применять и когда нет

| Ситуация | Рекомендация |
|---|---|
| Библиотека, публичный API, командный проект | аннотировать всё, `mypy --strict` в CI |
| Скрипт на 50 строк | можно без аннотаций или только сигнатуры |
| Данные из JSON/HTTP | модели (dataclass, TypedDict, pydantic), а не `dict[str, Any]` |
| Сложный динамический код | `Protocol`, `overload` или точечный `Any` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | аннотации переменных и функций, встроенные обобщённые типы, Optional и |, проверка mypy |
| [2. Продвинутая теория](advanced.ru.md) | TypeVar и синтаксис обобщений 3.12, Protocol, TypedDict, Literal, Callable, overload, cast, TypeGuard |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Раньше: [08 · Comprehensions и функциональный стиль](../08-comprehensions-and-functional/overview.ru.md)
- Дальше: [10 · Декораторы и замыкания](../10-decorators-and-closures/overview.ru.md)
- Библиотека: pydantic — проверка типов во время выполнения
- Аналоги: [TypeScript](../../../typescript/overview.ru.md), [C#: обобщения и коллекции](../../../csharp/modules/06-collections-and-generics/overview.ru.md)
- [TypeScript: базовые типы](../../../typescript/modules/02-basic-types/overview.ru.md)
