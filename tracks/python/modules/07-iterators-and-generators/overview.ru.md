---
title: "Итераторы и генераторы"
lang: ru
track: python
kind: module
doc: overview
slug: 07-iterators-and-generators
part: 1
levels: [1, 2, 3, 4]
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-07
---

# Итераторы и генераторы

🌐 **Русский** · [English](overview.en.md)

> Как в Python устроен обход последовательностей: протокол итератора, генераторы с `yield`, ленивые вычисления и конвейеры обработки данных, модуль `itertools`.

## Коротко

`for` работает с любым **итерируемым** объектом: вызывает `iter()` и получает **итератор**, у которого берёт значения через `next()` до `StopIteration`. **Генератор** — функция с `yield`, которая выдаёт значения по одному и приостанавливается между ними. Это даёт **ленивость**: данные обрабатываются потоком, не загружаясь в память целиком.

## Ключевые идеи

- Итерируемый объект обходится много раз, итератор — один.
- Генераторная функция возвращает генератор; тело выполняется по мере `next()`.
- Генераторное выражение `(x for x in …)` — ленивый аналог списочного включения.
- Генераторы складываются в конвейеры: чтение → разбор → фильтр → агрегация.
- `yield from` делегирует вложенному итератору; `itertools` даёт готовые строительные блоки.
- `finally` в генераторе выполняется при исчерпании, `close()` или сборке мусора.

## Минимальный пример

```python
def countdown(n: int):
    print("  start")
    while n > 0:
        yield n                 # pause here and hand out a value
        n -= 1
    print("  end")


gen = countdown(3)
print(type(gen).__name__)       # nothing has run yet
print(next(gen))
print(list(gen))
```

```text
generator
  start
3
  end
[2, 1]
```

## Когда применять и когда нет

| Ситуация | Подход |
|---|---|
| Большой файл, поток, бесконечная последовательность | генератор |
| Нужно пройти данные один раз и посчитать | генераторное выражение в `sum`/`any`/`max` |
| Нужен `len`, индексы, повторный обход | список |
| Обход своей структуры данных | `__iter__` с `yield` |
| Комбинации, окна, группировка | `itertools` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | итерируемые объекты и итераторы, iter/next, генераторные функции, yield, генераторные выражения, ленивость |
| [2. Продвинутая теория](advanced.ru.md) | протокол итератора в своих классах, yield from, конвейеры, itertools, send/close, генераторы как контекст |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn python 07-iterators-and-generators level 5` |
| 6. Тесты | пока не создан — `/learn python 07-iterators-and-generators level 6` |

## Связанные материалы

- Раньше: [06 · Исключения и контекстные менеджеры](../06-exceptions-and-context-managers/overview.ru.md)
- Дальше: [08 · Comprehensions и функциональный стиль](../08-comprehensions-and-functional/overview.ru.md)
- Аналоги: [C#: LINQ](../../../csharp/modules/07-linq/overview.ru.md), [JavaScript: итераторы и генераторы](../../../javascript/modules/11-iterators-and-generators/overview.ru.md)
- [Дженерики и итераторы Go](../../../golang/modules/08-generics-and-iterators/overview.ru.md)
- [Замыкания и итераторы в Rust](../../../rust/modules/10-closures-and-iterators/overview.ru.md)
