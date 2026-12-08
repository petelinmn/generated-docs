---
title: "Цифровая логика: базовая теория"
lang: ru
track: computer-architecture
kind: module
doc: basics
slug: 02-digital-logic
part: 1
tags: [computer-science, computer-architecture, logic-gates, adder, flip-flop, finite-state-machine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Цифровая логика: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [двоичные числа](../01-data-representation/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Это нижний уровень абстракции, который ещё удобно понимать программисту: транзисторы образуют вентили, вентили — всё остальное.

## Вентили

Все основные операции выражаются через NAND (не-И).

```python
def NAND(a, b): return 1 - (a & b)
def NOT(a):     return NAND(a, a)
def AND(a, b):  return NOT(NAND(a, b))
def OR(a, b):   return NAND(NOT(a), NOT(b))
def XOR(a, b):  return AND(OR(a, b), NAND(a, b))

print("a b AND OR XOR")
for a in (0, 1):
    for b in (0, 1):
        print(a, b, AND(a, b), " ", OR(a, b), "", XOR(a, b))
```

```text
a b AND OR XOR
0 0 0   0  0
0 1 0   1  1
1 0 0   1  1
1 1 1   1  0
```

## Сумматор

Полный сумматор складывает два бита и перенос. Цепочка из восьми складывает байты; перенос из старшего разряда — это флаг переноса.

```python
def full_adder(a, b, carry):
    s = a ^ b ^ carry
    carry_out = (a & b) | (carry & (a ^ b))
    return s, carry_out

def ripple_add(x, y, width=8):
    carry, result = 0, 0
    for i in range(width):                     # carry ripples from bit to bit
        s, carry = full_adder(x >> i & 1, y >> i & 1, carry)
        result |= s << i
    return result, carry

print(ripple_add(100, 55))
print(ripple_add(200, 100))
```

```text
(155, 0)
(44, 1)
```

## Ошибки новичка

- ❌ Путать XOR и OR → ✅ XOR ложен, когда оба входа истинны.
- ❌ Забывать входной перенос → ✅ без него складывается только младший бит.
- ❌ Считать, что схема срабатывает мгновенно → ✅ у вентиля есть задержка.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Процессор и система команд](../../overview.ru.md)

## Источники

- [Nand2Tetris: Course](https://www.nand2tetris.org/course)
- [Python: Binary bitwise operations](https://docs.python.org/3/reference/expressions.html#binary-bitwise-operations)
