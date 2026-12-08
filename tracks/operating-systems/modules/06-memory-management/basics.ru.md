---
title: "Управление памятью: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 06-memory-management
part: 2
tags: [computer-science, operating-systems, memory-allocator, fragmentation, segmentation, memory-leak]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Управление памятью: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процессы и потоки](../02-processes-and-threads/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Объекты создаются и удаляются миллионы раз. Неудачное распределение даёт рост памяти даже без утечек.

## Стратегии выбора блока

Первый подходящий, самый тесный или самый большой свободный участок.

```python
def allocate(holes, size, strategy):
    fits = [(length, start) for start, length in holes.items() if length >= size]
    if not fits:
        return None
    if strategy == "first":
        start = min(s for _, s in fits)
    elif strategy == "best":
        start = min(fits)[1]
    else:                                    # worst
        start = max(fits)[1]
    length = holes.pop(start)
    if length > size:
        holes[start + size] = length - size
    return start

for strategy in ("first", "best", "worst"):
    print(strategy, allocate({0: 100, 200: 30, 300: 500}, 20, strategy))
```

```text
first 0
best 200
worst 300
```

## Фрагментация

```python
holes = {0: 30, 100: 30, 200: 30}
print(sum(holes.values()), "free, but largest block is", max(holes.values()))
```

```text
90 free, but largest block is 30
```

## Склейка

```python
def free(holes, start, size):
    holes[start] = size
    merged = {}
    for s in sorted(holes):
        last = max(merged, default=None)
        if last is not None and last + merged[last] == s:
            merged[last] += holes[s]            # glue adjacent free blocks
        else:
            merged[s] = holes[s]
    return merged

print(free({0: 10, 20: 10}, 10, 10))
```

```text
{0: 30}
```

## Ошибки новичка

- ❌ Считать суммарную свободную память достаточной → ✅ нужен непрерывный блок.
- ❌ Не склеивать соседей → ✅ дробление растёт.
- ❌ Ждать, что `free` сразу вернёт память ОС → ✅ аллокатор часто оставляет её себе.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Структуры данных](../../../algorithms/modules/02-arrays-and-linked-lists/overview.ru.md)

## Источники

- [OSTEP: Free-Space Management](https://pages.cs.wisc.edu/~remzi/OSTEP/vm-freespace.pdf)
