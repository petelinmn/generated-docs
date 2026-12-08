---
title: "Конвейер и предсказание переходов: продвинутая теория"
lang: ru
track: computer-architecture
kind: module
doc: advanced
slug: 06-pipelining
part: 2
tags: [computer-science, computer-architecture, pipeline, branch-prediction, out-of-order, speculation]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Конвейер и предсказание переходов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Предсказание переходов

Чтобы не ждать, процессор угадывает направление. Двухбитный счётчик не меняет мнение из-за одного исключения.

```python
def accuracy(outcomes, bits):
    state, top, correct = 0, (1 << bits) - 1, 0
    for taken in outcomes:
        correct += (state > top // 2) == taken
        state = min(top, state + 1) if taken else max(0, state - 1)
    return round(correct / len(outcomes), 3)

loop = ([True] * 9 + [False]) * 100           # a 10-iteration loop run 100 times
print(accuracy(loop, 1), accuracy(loop, 2))
```

```text
0.8 0.898
```

## Предсказуемые и случайные данные

Тот же код на отсортированных данных почти не ошибается.

```python
import random

def accuracy(outcomes):
    state, correct = 0, 0
    for taken in outcomes:
        correct += (state >= 2) == taken
        state = min(3, state + 1) if taken else max(0, state - 1)
    return correct / len(outcomes)

rng = random.Random(1)
data = [rng.randrange(256) for _ in range(20_000)]
print(accuracy([x >= 128 for x in data]) < 0.6)
print(accuracy([x >= 128 for x in sorted(data)]) > 0.99)
```

```text
True
True
```

## Цена ошибки

Штраф — порядка 10–20 тактов на современных процессорах.

```python
def cpi(base, branch_share, miss_rate, penalty):
    return base + branch_share * miss_rate * penalty

for miss in (0.02, 0.10, 0.50):
    print(miss, round(cpi(1.0, 0.2, miss, 15), 2))
```

```text
0.02 1.06
0.1 1.3
0.5 2.5
```

## Без переходов

Условие можно заменить арифметикой или условной пересылкой; выигрыш есть только при плохой предсказуемости.

```python
data = [200, 10, 130, 90]

branchy = 0
for x in data:
    if x >= 128:
        branchy += x

branchless = sum(x * (x >= 128) for x in data)       # data dependency instead of a jump
print(branchy, branchless)
```

```text
330 330
```

## Лучшие практики

- Проверять `branch-misses` прежде, чем переписывать код без переходов.
- Разбивать длинные цепочки зависимостей в горячих циклах.
- Доверять компилятору, но смотреть на результат.

## Частые ошибки

- ❌ Переписывать всё без `if` → ✅ предсказуемый переход почти бесплатен.
- ❌ Мерить на отсортированных тестовых данных, а работать на случайных → ✅ реалистичные входы.

## Сравнение с другими треками

GPU обходится без сложного предсказания и вместо этого выполняет множество потоков одновременно.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Сортировки](../../../algorithms/modules/05-sorting/overview.ru.md)

## Источники

- [perf wiki: Tutorial](https://perfwiki.github.io/main/tutorial/)
