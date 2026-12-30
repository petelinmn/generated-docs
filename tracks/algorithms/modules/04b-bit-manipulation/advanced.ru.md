---
title: "Битовые операции: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 04b-bit-manipulation
part: 1
tags: [algorithms, bit-manipulation, bitmask, xor]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Битовые операции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## XOR

```python
def single(values: list[int]) -> int:
    result = 0
    for v in values:
        result ^= v
    return result


print(single([4, 1, 2, 1, 2]))
```

```text
4
```

XOR коммутативен и `a ^ a = 0`, поэтому пары исчезают в любом порядке. Память O(1) вместо хеш-таблицы.

Два одиночных значения разделяются по любому различающемуся биту:

```python
def two_singles(values: list[int]) -> tuple[int, int]:
    both = 0
    for v in values:
        both ^= v
    bit = both & -both
    a = 0
    for v in values:
        if v & bit:
            a ^= v
    return tuple(sorted((a, both ^ a)))


print(two_singles([1, 2, 1, 3, 2, 5]))
```

```text
(3, 5)
```

## Перебор подмножеств

```python
items = ["tea", "cup", "pot"]
for mask in range(1 << len(items)):
    print(format(mask, "03b"), [x for i, x in enumerate(items) if mask >> i & 1])
```

```text
000 []
001 ['tea']
010 ['cup']
011 ['tea', 'cup']
100 ['pot']
101 ['tea', 'pot']
110 ['cup', 'pot']
111 ['tea', 'cup', 'pot']
```

Всего 2ⁿ подмножеств: при n = 20 это около миллиона, при n = 40 — уже триллион.

## Подмножества маски

```python
def submasks(mask: int):
    sub = mask
    while sub:
        yield sub
        sub = (sub - 1) & mask
    yield 0


print([format(s, "04b") for s in submasks(0b1011)])
```

```text
['1011', '1010', '1001', '1000', '0011', '0010', '0001', '0000']
```

## Лучшие практики

- Называть биты константами или `enum.Flag`.
- Писать скобки вокруг битовых выражений.
- Комментировать неочевидные приёмы.

## Частые ошибки

- ❌ Перебирать 2ⁿ при большом n.
- ❌ XOR-приём, когда элементы повторяются три раза.
- ❌ XOR-swap вместо `a, b = b, a`.

## Сравнение с другими треками

На уровне процессора это [отдельные инструкции](../../../computer-architecture/modules/03-cpu-and-instructions/overview.ru.md); [фильтр Блума](../15-probabilistic-structures/overview.ru.md) построен на массиве битов.

## Связанные материалы

- [Перебор с возвратом](../12-backtracking/advanced.ru.md)

## Источники

- [enum.Flag](https://docs.python.org/3/library/enum.html#enum.Flag)
