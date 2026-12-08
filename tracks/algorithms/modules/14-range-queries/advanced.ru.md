---
title: "Запросы на отрезках и префиксные деревья: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 14-range-queries
part: 3
tags: [computer-science, prefix-sums, segment-tree, fenwick-tree, sparse-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Запросы на отрезках и префиксные деревья: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Дерево Фенвика

Каждый элемент массива дерева хранит сумму блока, длина которого равна младшему установленному биту индекса.

```python
class Fenwick:
    def __init__(self, size):
        self.tree = [0] * (size + 1)          # 1-based inside

    def add(self, i, delta):
        i += 1
        while i < len(self.tree):
            self.tree[i] += delta
            i += i & -i                        # next block that covers i

    def prefix(self, end):                     # sum of a[:end]
        total = 0
        while end > 0:
            total += self.tree[end]
            end &= end - 1                     # drop the lowest set bit
        return total

f = Fenwick(6)
for i, x in enumerate([5, 2, 8, 1, 9, 3]):
    f.add(i, x)
print(f.prefix(5) - f.prefix(1))
f.add(2, 10)
print(f.prefix(5) - f.prefix(1))
```

```text
20
30
```

## Дерево отрезков

Узел хранит результат операции над своими двумя детьми. Итеративная версия занимает массив из `2n` элементов.

```python
class SegmentTree:
    def __init__(self, data, combine=min, identity=float("inf")):
        self.n, self.combine, self.identity = len(data), combine, identity
        self.t = [identity] * self.n + list(data)
        for i in range(self.n - 1, 0, -1):
            self.t[i] = combine(self.t[2 * i], self.t[2 * i + 1])

    def update(self, i, value):
        i += self.n
        self.t[i] = value
        while i > 1:
            i //= 2
            self.t[i] = self.combine(self.t[2 * i], self.t[2 * i + 1])

    def query(self, left, right):                # [left, right)
        a = b = self.identity
        left += self.n
        right += self.n
        while left < right:
            if left & 1:
                a = self.combine(a, self.t[left])
                left += 1
            if right & 1:
                right -= 1
                b = self.combine(self.t[right], b)
            left //= 2
            right //= 2
        return self.combine(a, b)

s = SegmentTree([5, 2, 8, 1, 9, 3])
print(s.query(0, 3), s.query(2, 6))
s.update(3, 100)
print(s.query(2, 6))
```

```text
2 1
3
```

## Лучшие практики

- Начинать с самой простой структуры, которой хватает.
- Тестировать против наивной реализации на случайных операциях.
- Явно задавать нейтральный элемент операции.

## Частые ошибки

- ❌ Нейтральный элемент 0 для минимума → ✅ бесконечность.
- ❌ Фенвик для минимума с произвольными изменениями → ✅ дерево отрезков.

## Сравнение с другими треками

Базы данных решают похожие задачи B-деревьями и агрегатами; см. [PostgreSQL](../../../postgresql/overview.ru.md).

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Деревья](../06-trees/overview.ru.md)

## Источники

- [cp-algorithms: Fenwick Tree](https://cp-algorithms.com/data_structures/fenwick.html)
- [cp-algorithms: Segment Tree](https://cp-algorithms.com/data_structures/segment_tree.html)
