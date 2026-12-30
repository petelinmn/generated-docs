---
title: "Упражнения: Битовые операции"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 04b-bit-manipulation
part: 1
tags: [algorithms, bit-manipulation, bitmask, xor]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Упражнения: Битовые операции

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Степень двойки

**Задача:** функция проверки.

**Ожидаемый результат:** `True False False`.

<details><summary>Подсказка</summary>

Один установленный бит.

</details>

<details><summary>Решение</summary>

```python
def is_power_of_two(x: int) -> bool:
    return x > 0 and x & (x - 1) == 0


print(is_power_of_two(64), is_power_of_two(0), is_power_of_two(6))
```

</details>

## 2. 🟡 Права

**Задача:** описать права `enum.Flag` и проверить наличие.

**Ожидаемый результат:** `True False`.

<details><summary>Подсказка</summary>

`Flag` и `auto`.

</details>

<details><summary>Решение</summary>

```python
from enum import Flag, auto


class Permission(Flag):
    READ = auto()
    WRITE = auto()
    DELETE = auto()


role = Permission.READ | Permission.WRITE
print(Permission.WRITE in role, Permission.DELETE in role)
```

</details>

## 3. 🔴 Лучший набор

**Задача:** максимальная сумма цен набора, не превышающая бюджет, перебором масок.

**Ожидаемый результат:** `1100` для цен `[500, 600, 700]` и бюджета `1150`.

<details><summary>Подсказка</summary>

`range(1 << n)`.

</details>

<details><summary>Решение</summary>

```python
def best_basket(prices: list[int], budget: int) -> int:
    best = 0
    for mask in range(1 << len(prices)):
        total = sum(p for i, p in enumerate(prices) if mask >> i & 1)
        if best < total <= budget:
            best = total
    return best


print(best_basket([500, 600, 700], 1150))
```

Годится до n ≈ 20; дальше — динамическое программирование.

</details>
