---
title: "SIMD и GPU: базовая теория"
lang: ru
track: computer-architecture
kind: module
doc: basics
slug: 09-simd-and-gpu
part: 3
tags: [computer-science, computer-architecture, simd, vectorization, gpu, data-parallelism]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# SIMD и GPU: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процессор и система команд](../03-cpu-and-instructions/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Большая часть вычислений над изображениями, сигналами и матрицами — это одна и та же операция над множеством чисел.

## Дорожки

Регистр шириной 128 бит вмещает четыре 32-битных числа; одна инструкция складывает все четыре пары. Ниже — модель, считающая инструкции.

```python
def simd_add(a, b, width=4):
    result, instructions = [], 0
    for i in range(0, len(a), width):
        result += [x + y for x, y in zip(a[i:i + width], b[i:i + width])]   # one instruction, many lanes
        instructions += 1
    return result, instructions

a, b = list(range(8)), [10] * 8
print(simd_add(a, b, 1)[1], simd_add(a, b, 4)[1], simd_add(a, b, 4)[0])
```

```text
8 2 [10, 11, 12, 13, 14, 15, 16, 17]
```

## Хвост цикла

Остаток, не кратный ширине, обрабатывают отдельно.

```python
def plan(n, width):
    return {"vector_iterations": n // width, "scalar_tail": n % width}

print(plan(1003, 8))
```

```text
{'vector_iterations': 125, 'scalar_tail': 3}
```

## SIMD в обычном регистре

Несколько байт в одном целом тоже можно складывать параллельно, если не пускать переносы через границы.

```python
def add_bytes(x, y):
    low = 0x7F7F7F7F
    high = 0x80808080
    return ((x & low) + (y & low)) ^ ((x ^ y) & high)       # carries do not cross byte borders

print(hex(add_bytes(0x01FF1020, 0x01010101)))
```

```text
0x2001121
```

## Ошибки новичка

- ❌ Ждать ускорения ровно в ширину регистра → ✅ мешают память, хвост и остальной код.
- ❌ Забывать про остаток массива → ✅ отдельный скалярный цикл или маска.
- ❌ Думать, что обычный цикл Python векторизуется → ✅ нужны библиотеки вроде NumPy.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Битовые операции](../01-data-representation/overview.ru.md)

## Источники

- [NumPy: CPU/SIMD Optimizations](https://numpy.org/doc/stable/reference/simd/index.html)
- [.NET: Use SIMD-accelerated types](https://learn.microsoft.com/en-us/dotnet/standard/simd)
