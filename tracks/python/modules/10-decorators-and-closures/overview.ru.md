---
title: "Декораторы и замыкания"
lang: ru
track: python
kind: module
doc: overview
slug: 10-decorators-and-closures
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [decorators,closures,scopes,higher-order-functions,functools]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-09
---

# Декораторы и замыкания

🌐 **Русский** · [English](overview.en.md)

> Замыкания — функции, которые помнят своё окружение, — и декораторы, построенные на них: как добавлять поведение (логирование, кэш, повторы, проверку прав) к функциям и классам, не меняя их код.

## Коротко

Функция, созданная внутри другой функции, видит её переменные и сохраняет их после выхода — это **замыкание**. **Декоратор** — функция, которая принимает функцию и возвращает новую, обычно обёртку вокруг исходной. Запись `@decorator` над `def` — сокращение для `f = decorator(f)`. Так устроены `@property`, `@cache`, `@dataclass`, маршруты FastAPI и фикстуры pytest.

## Ключевые идеи

- Поиск имён: Local → Enclosing → Global → Built-in (LEGB).
- Для переприсваивания переменной объемлющей функции нужен `nonlocal`.
- Декоратор выполняется один раз — при определении функции.
- Обёртка принимает `*args, **kwargs` и помечается `@functools.wraps(func)`.
- Декоратор с параметрами — фабрика из трёх уровней.
- Декорировать можно и классы; декоратором может быть и класс.

## Минимальный пример

```python
import functools


def log_calls(func):
    @functools.wraps(func)
    def wrapper(*args, **kwargs):
        parts = [repr(a) for a in args] + [f"{k}={v!r}" for k, v in kwargs.items()]
        print(f"-> {func.__name__}({', '.join(parts)})")
        result = func(*args, **kwargs)
        print(f"<- {func.__name__} = {result!r}")
        return result
    return wrapper


@log_calls
def greet(name: str, punctuation: str = "!") -> str:
    return f"Hello, {name}{punctuation}"


greet("Ann", punctuation="?")
```

```text
-> greet('Ann', punctuation='?')
<- greet = 'Hello, Ann?'
```

## Когда применять и когда нет

| Ситуация | Подход |
|---|---|
| Сквозная функциональность: логи, метрики, кэш, повторы, права | декоратор |
| Регистрация обработчиков (маршруты, события, плагины) | декоратор, который возвращает функцию без обёртки |
| Состояние, общее для нескольких вызовов | замыкание или класс с `__call__` |
| Логика, меняющая смысл функции | явный вызов, не скрытый декоратор |
| Ресурс на время блока кода | контекстный менеджер ([06](../06-exceptions-and-context-managers/overview.ru.md)) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | области видимости LEGB, замыкания, nonlocal, простой декоратор, functools.wraps, встроенные декораторы |
| [2. Продвинутая теория](advanced.ru.md) | декораторы с параметрами, декораторы классов, класс как декоратор, стек декораторов, типизация, async |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Раньше: [09 · Аннотации типов](../09-type-hints/overview.ru.md), [08 · Comprehensions и функциональный стиль](../08-comprehensions-and-functional/overview.ru.md)
- Дальше: [11 · Файлы и ввод-вывод](../11-files-and-io/overview.ru.md)
- Библиотека: tenacity — готовые декораторы повторов
- Аналоги: [JavaScript: замыкания и функциональный стиль](../../../javascript/modules/10-closures-and-functional/overview.ru.md), [C#: делегаты, события, лямбды](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md)
- [Функции, структуры, методы в Go](../../../golang/modules/03-functions-structs-methods/overview.ru.md)
- [Макросы в Rust](../../../rust/modules/17-macros/overview.ru.md)
- `functools.cache` как инструмент динамики: [Динамическое программирование](../../../algorithms/modules/11-dynamic-programming/overview.ru.md)
- [02 · Представления, URL, шаблоны (Django)](../../../django/modules/02-views-urls-templates/overview.ru.md)
