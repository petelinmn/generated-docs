---
title: "Исключения и контекстные менеджеры"
lang: ru
track: python
kind: module
doc: overview
slug: 06-exceptions-and-context-managers
part: 1
levels: [1, 2, 3, 4]
tags: [exceptions,error-handling,exception-chaining,exception-groups,context-managers,contextlib]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-07
---

# Исключения и контекстные менеджеры

🌐 **Русский** · [English](overview.en.md)

> Как в Python сообщать об ошибках и обрабатывать их: `try/except`, свои исключения, цепочки и группы исключений, а также `with` и контекстные менеджеры для надёжного освобождения ресурсов.

## Коротко

Ошибка во время выполнения — это **исключение**: объект, который поднимается (`raise`) и идёт вверх по стеку вызовов, пока его не перехватит `except`. `else` выполняется при успехе, `finally` — всегда. Свои исключения наследуют от `Exception` и образуют иерархию предметной области. **Контекстный менеджер** (`with`) гарантирует освобождение ресурса — файла, блокировки, соединения — даже при ошибке.

## Ключевые идеи

- Ловите конкретные исключения, а не все подряд.
- `else` — код успеха, `finally` — очистка, которая выполняется всегда.
- Своя иерархия исключений: базовый класс библиотеки и конкретные подклассы.
- `raise … from e` сохраняет причину, голый `raise` — пробрасывает дальше.
- `ExceptionGroup` и `except*` (3.11+) — для нескольких ошибок сразу.
- `with` вызывает `__exit__` при любом исходе; `contextlib` упрощает свои менеджеры.

## Минимальный пример

```python
def parse_age(text: str) -> int:
    try:
        age = int(text)
    except ValueError:
        print(f"  not a number: {text!r}")
        return -1
    else:                       # runs only if there was no exception
        print(f"  parsed {age}")
        return age
    finally:                    # always runs: success, exception or return
        print("  done")


for s in ("42", "abc"):
    print(s, "->", parse_age(s))
```

```text
  parsed 42
  done
42 -> 42
  not a number: 'abc'
  done
abc -> -1
```

## Когда применять и когда нет

| Ситуация | Что делать |
|---|---|
| Ожидаемая ошибка ввода, сети, файла | `try/except` с конкретным типом |
| Нарушен контракт функции | `raise ValueError`/`TypeError` или своё исключение |
| Ресурс нужно закрыть | `with` |
| Обычное ветвление логики | `if`, а не исключения |
| Проверка внутренних инвариантов при отладке | `assert` (но не для входных данных) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | try/except/else/finally, иерархия исключений, raise, свои исключения, чтение traceback, with |
| [2. Продвинутая теория](advanced.ru.md) | цепочки исключений, add_note, ExceptionGroup и except*, свои контекстные менеджеры, contextlib |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn python 06-exceptions-and-context-managers level 5` |
| 6. Тесты | пока не создан — `/learn python 06-exceptions-and-context-managers level 6` |

## Связанные материалы

- Раньше: [05 · ООП](../05-oop/overview.ru.md)
- Дальше: [07 · Итераторы и генераторы](../07-iterators-and-generators/overview.ru.md)
- Аналоги: [C#: исключения](../../../csharp/modules/08-exceptions/overview.ru.md), [JavaScript: ошибки и отладка](../../../javascript/modules/14-errors-and-debugging/overview.ru.md)
- [Рецепт: настройка логирования](../../recipes/logging-setup/overview.ru.md) — исключения в логах
- [Ошибки в Go](../../../golang/modules/05-errors/overview.ru.md)
