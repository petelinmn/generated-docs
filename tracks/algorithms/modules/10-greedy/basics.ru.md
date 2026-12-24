---
title: "Жадные алгоритмы: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 10-greedy
part: 2
tags: [computer-science, greedy, huffman, scheduling]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Жадные алгоритмы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [сортировки](../05-sorting/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Сортировка из [модуля 05](../05-sorting/basics.ru.md) часто превращает перебор в один проход. Жадные алгоритмы так и работают: на каждом шаге берут локально лучший вариант и не возвращаются. К концу модуля читатель умеет:

- решать выбор непересекающихся интервалов одним проходом по отсортированному списку;
- понимать, что от критерия сортировки зависит правильность;
- распознавать задачи, где жадность не работает (размен монет), и проверять жадную идею против перебора.

## Модель: заполнение расписания

Нужно уместить в день как можно больше встреч. Берём ту, что заканчивается раньше всех: она оставляет больше всего свободного времени. **Жадный алгоритм** выбирает на каждом шаге вариант, лучший по простому критерию, и никогда его не пересматривает. Это быстро (обычно `O(n log n)` из-за сортировки), но работает лишь тогда, когда задача обладает особой структурой: локально лучший выбор входит в оптимальное решение. Если нет, жадность даёт ответ, который выглядит разумно, но не оптимален.

```mermaid
flowchart LR
  A[Sort by the chosen criterion] --> B[Take the next candidate]
  B --> C{Fits?}
  C -- yes --> D[Add to the answer]
  C -- no --> E[Skip]
  D --> B
  E --> B
```

## Зачем это нужно

Перебор всех вариантов растёт экспоненциально. Иногда структура задачи позволяет решить её одним проходом.

## Выбор отрезков

Нужно выбрать как можно больше непересекающихся встреч. Берём ту, что раньше заканчивается: она оставляет больше всего места остальным.

```python
def max_meetings(intervals):
    chosen, last_end = [], float("-inf")
    for start, end in sorted(intervals, key=lambda x: x[1]):   # earliest finish first
        if start >= last_end:
            chosen.append((start, end))
            last_end = end
    return chosen

print(max_meetings([(1, 4), (3, 5), (0, 6), (5, 7), (8, 9), (5, 9)]))
```

```text
[(1, 4), (5, 7), (8, 9)]
```

## Критерий важен

```python
intervals = [(0, 10), (1, 2), (3, 4), (5, 6)]

def pick(key):
    chosen = []
    for s, e in sorted(intervals, key=key):
        if all(e <= a or s >= b for a, b in chosen):
            chosen.append((s, e))
    return len(chosen)

print("by start:", pick(lambda x: x[0]))
print("by end:  ", pick(lambda x: x[1]))
```

```text
by start: 1
by end:   3
```

## Размен монет

Брать самую крупную монету работает для привычных номиналов, но не для любых.

```python
def greedy_change(amount, coins):
    used = []
    for coin in sorted(coins, reverse=True):
        while amount >= coin:
            amount -= coin
            used.append(coin)
    return used

print(greedy_change(63, [1, 5, 10, 25]))
print(greedy_change(6, [1, 3, 4]), "but [3, 3] is better")
```

```text
[25, 25, 10, 1, 1, 1]
[4, 1, 1] but [3, 3] is better
```

## Сценарий: проверка жадной стратегии перебором

Жадную идею нельзя принимать на веру: её проверяют на случайных малых входах против перебора. Ниже две задачи — выбор встреч (жадность доказуемо верна) и размен монет (для произвольных номиналов нет).

```python
import random
from itertools import combinations

def greedy_meetings(intervals):
    chosen, last_end = [], float("-inf")
    for s, e in sorted(intervals, key=lambda x: x[1]):
        if s >= last_end:
            chosen.append((s, e))
            last_end = e
    return len(chosen)

def brute_meetings(intervals):
    """Try every subset and keep the largest one without overlaps."""
    best = 0
    for size in range(len(intervals), 0, -1):
        for subset in combinations(sorted(intervals), size):
            if all(a[1] <= b[0] for a, b in zip(subset, subset[1:])):
                return size
    return best

def greedy_change(amount, coins):
    count = 0
    for coin in sorted(coins, reverse=True):
        count += amount // coin
        amount %= coin
    return count

def best_change(amount, coins):
    """Dynamic programming: the minimum number of coins for every amount."""
    best = [0] + [10**9] * amount
    for a in range(1, amount + 1):
        best[a] = min(best[a - c] + 1 for c in coins if c <= a)
    return best[amount]

random.seed(7)
bad = 0
for _ in range(300):
    items = [(s, s + random.randint(1, 5)) for s in (random.randint(0, 12) for _ in range(8))]
    if greedy_meetings(items) != brute_meetings(items):
        bad += 1
print("meetings: greedy differs from brute force in", bad, "of 300 cases")

bad, example = 0, None
for _ in range(300):
    coins = sorted({1, *random.sample(range(2, 15), 3)})
    amount = random.randint(10, 40)
    if greedy_change(amount, coins) != best_change(amount, coins):
        bad += 1
        example = example or (amount, coins, greedy_change(amount, coins), best_change(amount, coins))
print("coins: greedy differs from the optimum in", bad, "of 300 cases")
print("first counterexample (amount, coins, greedy, optimal):", example)
```

```text
meetings: greedy differs from brute force in 0 of 300 cases
coins: greedy differs from the optimum in 76 of 300 cases
first counterexample (amount, coins, greedy, optimal): (14, [1, 4, 10, 12], 3, 2)
```

### Разбор

- Выбор встреч по раннему окончанию совпал с перебором всех подмножеств во всех 300 случаях: вывод «различий 0». Это не доказательство, но сильный сигнал; доказательство даёт довод «встреча с самым ранним концом оставляет больше всего места остальным».
- Для монет жадность отличается от оптимума в заметной части случайных систем номиналов. Тест находит контрпример автоматически: в нём жадность берёт больше монет, чем динамическое программирование ([модуль 11](../11-dynamic-programming/basics.ru.md)).
- Способ проверки универсален: быстрое решение сравнивается с медленным, но очевидно верным на малых случайных входах. Фиксированный `seed` делает прогон повторяемым.
- Перебор подмножеств растёт как `2^n`, поэтому он годится только для проверки на малых `n` (здесь 8).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| выбор непересекающихся интервалов | жадность по раннему окончанию | перебор |
| размен монет канонической системой (1, 5, 10, 25) | жадность | — |
| размен произвольными номиналами | динамическое программирование ([модуль 11](../11-dynamic-programming/basics.ru.md)) | жадность |
| кратчайшие пути, остов | жадность в Дейкстре и Краскале ([модуль 09](../09-shortest-paths-and-mst/basics.ru.md)) | — |
| рюкзак с неделимыми предметами | динамическое программирование | жадность по удельной ценности |

Сравнение с аналогами: Жадность быстрее и проще динамического программирования, но требует доказательства (довод обмена) или проверки на малых входах; ДП всегда находит оптимум в своём классе задач, но использует больше памяти. Перебор с возвратом ([модуль 12](../12-backtracking/basics.ru.md)) универсален, но экспоненциален. См. [продвинутую теорию](advanced.ru.md).

## Попробуйте сами

1. Что вернёт `max_meetings`, если отсортировать встречи по началу вместо конца? Проверьте на `[(0, 10), (1, 2), (3, 4)]`.
2. Для какого минимального набора номиналов из `[1, 3, 4]` жадность ошибается на сумме 6?
3. Как изменится результат выбора встреч, если встречи, которые только касаются, считать пересекающимися?

<details>
<summary>Ответы</summary>

1. По началу первой окажется `(0, 10)` и займёт весь день: ответ из одной встречи вместо двух. Критерий определяет правильность.
2. Жадность берёт 4 + 1 + 1 (три монеты), а оптимум — 3 + 3 (две монеты).
3. Условие `start >= last_end` надо заменить на `start > last_end`: ответ может стать короче, поэтому граница фиксируется явно.

</details>

## Ошибки новичка

- ❌ Считать, что «очевидно лучший» критерий верен → ✅ искать контрпример.
- ❌ Проверить на одном примере → ✅ сравнить с перебором на случайных малых входах.
- ❌ Не определить, пересекаются ли соприкасающиеся отрезки → ✅ зафиксировать это явно.

## Итоги

- Жадный алгоритм на каждом шаге берёт локально лучший вариант и не возвращается; обычно это сортировка плюс один проход.
- Правильность зависит от критерия: для интервалов нужен ранний конец, а не начало или длина.
- Для произвольных номиналов монет жадность неверна, нужно динамическое программирование.
- Жадную идею проверяют доводом обмена или сравнением с перебором на малых случайных входах.
- Дейкстра и Краскал — жадные алгоритмы с доказательствами.

**Дальше:** как решать задачи, где жадность ошибается, разбиением на подзадачи с запоминанием, — в [модуле 11](../11-dynamic-programming/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Анализ сложности](../01-complexity-analysis/overview.ru.md)

## Источники

- [Python: sorted and key functions](https://docs.python.org/3/howto/sorting.html)
- [cp-algorithms: Scheduling jobs on one machine](https://cp-algorithms.com/schedules/schedule_one_machine.html)
