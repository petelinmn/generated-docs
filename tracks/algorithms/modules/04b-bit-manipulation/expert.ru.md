---
title: "Битовые операции: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 04b-bit-manipulation
part: 1
tags: [algorithms, bit-manipulation, bitmask, xor]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Битовые операции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом: отрицательные числа

Python ведёт себя так, будто отрицательное число в дополнительном коде имеет бесконечно много единиц слева.

```python
print(~5, -5 >> 1, 5 >> 1, -1 & 0xFF, 1 << 70)
```

```text
-6 -3 2 255 1180591620717411303424
```

`~x == -x - 1`; сдвиг вправо округляет вниз; переполнения нет. Чтобы получить поведение 32-битного знакового целого:

```python
def to_signed32(x: int) -> int:
    x &= 0xFFFFFFFF
    return x - (1 << 32) if x >> 31 else x


print(to_signed32(0xFFFFFFFF), to_signed32(1 << 31), to_signed32((2**31 - 1) + 1))
```

```text
-1 -2147483648 -2147483648
```

## Приоритет операций

```python
print(1 & 2 == 0, (1 & 2) == 0, 1 + 1 << 2)
```

```text
True True 8
```

В Python `&` связывает сильнее сравнения, а в C и JavaScript — слабее, и там `x & m == 0` означает другое. Сложение сильнее сдвига: `1 + 1 << 2` это `(1 + 1) << 2`.

## ДП по маскам

```python
def assign(cost: list[list[int]]) -> int:
    n = len(cost)
    best = [float("inf")] * (1 << n)
    best[0] = 0
    for mask in range(1 << n):
        worker = mask.bit_count()
        for job in range(n):
            if not mask >> job & 1 and worker < n:
                nxt = mask | 1 << job
                best[nxt] = min(best[nxt], best[mask] + cost[worker][job])
    return best[-1]


print(assign([[9, 2, 7], [6, 4, 3], [5, 8, 1]]))
```

```text
9
```

Маска — занятые задания, число единиц — номер следующего исполнителя. O(2ⁿ·n) вместо O(n!).

## Справочник

| Выражение | Смысл |
|---|---|
| `x >> i & 1` | бит i |
| `x \| 1 << i` | установить |
| `x & ~(1 << i)` | снять |
| `x ^ 1 << i` | переключить |
| `x & -x` | младший установленный |
| `x & (x - 1)` | без младшего |
| `(1 << n) - 1` | n единиц |
| `x.bit_count()` | число единиц |
| `x.bit_length()` | длина без ведущих нулей |

## Подвохи

- `-1 >> 100` остаётся `-1`.
- `bin(-5)` даёт `-0b101`, а не дополнительный код.
- Подсчёт битов через `bin(x).count("1")` для отрицательных считает модуль.

## Компромиссы и альтернативы

Маски быстры и компактны, но плохо читаются и плохо индексируются в базах данных. `set` и `enum.Flag` выразительнее; `bytearray` и специальные библиотеки подходят для больших битовых массивов.

## Вопросы с собеседований

**1. Степень ли двойки?**

<details><summary>Ответ</summary>

`x > 0 and x & (x - 1) == 0`.

</details>

**2. Найти одиночное число?**

<details><summary>Ответ</summary>

XOR всех.

</details>

**3. Что такое дополнительный код?**

<details><summary>Ответ</summary>

`-x = ~x + 1`.

</details>

**4. Чему равно `~7`?**

<details><summary>Ответ</summary>

`-8`.

</details>

**5. Сколько подмножеств у 10 элементов?**

<details><summary>Ответ</summary>

1024.

</details>

**6. Как посчитать единицы?**

<details><summary>Ответ</summary>

`bit_count` или снятие младшего бита в цикле.

</details>

**7. Сложность перебора всех подмаск всех масок?**

<details><summary>Ответ</summary>

O(3ⁿ).

</details>

**8. Чем опасен приоритет `&`?**

<details><summary>Ответ</summary>

В C и JS он ниже сравнения.

</details>

**9. Что делает `x & -x`?**

<details><summary>Ответ</summary>

Выделяет младший бит.

</details>

**10. Когда маска не подходит?**

<details><summary>Ответ</summary>

Когда элементов много или значения произвольны.

</details>

## Шпаргалка

- `1 << i` — маска.
- `& | ^ ~`.
- Скобки всегда.

## Связанные материалы

- [Динамическое программирование](../11-dynamic-programming/expert.ru.md)

## Источники

- [Python: operator precedence](https://docs.python.org/3/reference/expressions.html#operator-precedence)
