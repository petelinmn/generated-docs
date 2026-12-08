---
title: "Упражнения: цифровая логика"
lang: ru
track: computer-architecture
kind: module
doc: exercises
slug: 02-digital-logic
part: 1
tags: [computer-science, computer-architecture, logic-gates, adder, flip-flop, finite-state-machine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: цифровая логика

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 XOR из четырёх NAND

**Задача:** реализуй XOR, используя только NAND.

**Ожидаемый результат:**

```text
[0, 1, 1, 0]
```

<details><summary>Подсказка</summary>

Первый NAND переиспользуется дважды.

</details>

<details><summary>Решение</summary>

```python
def NAND(a, b): return 1 - (a & b)

def xor_nand(a, b):
    m = NAND(a, b)
    return NAND(NAND(a, m), NAND(b, m))          # four gates

print([xor_nand(a, b) for a in (0, 1) for b in (0, 1)])
```

```text
[0, 1, 1, 0]
```

Общий промежуточный сигнал экономит вентиль.

</details>

## 2. 🟡 Компаратор

**Задача:** сравни два беззнаковых числа побитно.

**Ожидаемый результат:**

```text
less greater equal
```

<details><summary>Подсказка</summary>

Начни со старшего разряда.

</details>

<details><summary>Решение</summary>

```python
def compare(a, b, width=8):
    for i in range(width - 1, -1, -1):            # most significant bit decides
        x, y = a >> i & 1, b >> i & 1
        if x != y:
            return "greater" if x else "less"
    return "equal"

print(compare(5, 9), compare(200, 100), compare(7, 7))
```

```text
less greater equal
```

Первое различие решает исход.

</details>

## 3. 🔴 Умножение сдвигами

**Задача:** умножь числа, используя только сдвиги и сложение.

**Ожидаемый результат:**

```text
143 65025
```

<details><summary>Подсказка</summary>

Каждый установленный бит множителя добавляет сдвинутое множимое.

</details>

<details><summary>Решение</summary>

```python
def multiply(a, b, width=8):
    result = 0
    for i in range(width):
        if b >> i & 1:
            result += a << i                 # shift and add
    return result

print(multiply(13, 11), multiply(255, 255))
```

```text
143 65025
```

Аппаратные умножители складывают частичные произведения параллельно.

</details>
