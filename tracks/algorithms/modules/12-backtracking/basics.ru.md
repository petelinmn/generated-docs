---
title: "Перебор с возвратом: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 12-backtracking
part: 2
tags: [computer-science, backtracking, branch-and-bound, combinatorics]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Перебор с возвратом: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [рекурсия](../04-recursion-and-binary-search/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Рекурсия](../04-recursion-and-binary-search/basics.ru.md) умеет делить задачу на части; возврат использует её для перебора вариантов. Он нужен, когда нет формулы и жадного правила, а нужны все решения или любое решение с ограничениями. К концу модуля читатель умеет:

- перечислять подмножества и перестановки рекурсивным перебором с отменой выбора;
- отсекать бесперспективные ветки раньше листьев и видеть выигрыш по числу узлов;
- пользоваться готовыми `itertools` там, где отсечение не нужно.

## Модель: лабиринт с мелом

Исследователь идёт по коридору, отмечая путь мелом. Упёрся в тупик — возвращается и стирает метку, пробуя другой поворот. **Возврат (backtracking)** — обход дерева выборов: на каждом шаге делается выбор, рекурсивно решается остаток, затем выбор **отменяется**. **Отсечение (pruning)** — отказ от ветки сразу, как только ясно, что решения в ней нет. Без отсечения возврат равен полному перебору; с хорошим отсечением — часто практичен на задачах, где перебор невозможен.

```mermaid
flowchart TD
  R[Start] --> A[Choose a]
  R --> B[Choose b]
  A --> A1["a, then c"]
  A --> A2["a, then d: invalid, cut"]
  B --> B1[...]
```

## Зачем это нужно

Некоторые задачи не имеют быстрой формулы: нужно пробовать варианты. Вопрос лишь в том, чтобы делать это без повторов и лишней работы.

## Подмножества

Для каждого элемента два решения: взять или нет. После возврата выбор отменяется.

```python
def subsets(items):
    result, current = [], []
    def go(i):
        if i == len(items):
            result.append(current.copy())
            return
        go(i + 1)                      # skip
        current.append(items[i])
        go(i + 1)                      # take
        current.pop()                  # undo
    go(0)
    return result

print(subsets("abc"))
```

```text
[[], ['c'], ['b'], ['b', 'c'], ['a'], ['a', 'c'], ['a', 'b'], ['a', 'b', 'c']]
```

## Перестановки

На каждом шаге выбираем любой ещё не использованный элемент.

```python
def permutations(items):
    result, current, used = [], [], [False] * len(items)
    def go():
        if len(current) == len(items):
            result.append("".join(current))
            return
        for i, x in enumerate(items):
            if not used[i]:
                used[i] = True
                current.append(x)
                go()
                current.pop()
                used[i] = False
    go()
    return result

print(permutations("abc"))
```

```text
['abc', 'acb', 'bac', 'bca', 'cab', 'cba']
```

## Готовые инструменты

Для простого перечисления есть `itertools`; свой перебор нужен, когда есть отсечения.

```python
from itertools import combinations, permutations, product

print(len(list(permutations("abcd"))), len(list(combinations("abcd", 2))), len(list(product("01", repeat=4))))
```

```text
24 6 16
```

## Сценарий: расстановка ферзей

Задача о ферзях — расставить `n` ферзей на доске `n × n`, чтобы они не били друг друга. Одно и то же дерево выбора обходится дважды: без отсечения (проверка в листьях) и с отсечением (проверка при каждом шаге).

```python
def queens(n, prune):
    """Place n queens, one per row. Returns (solutions, visited nodes)."""
    cols, solutions, nodes = [], [], 0

    def safe(row, col):
        return all(c != col and abs(c - col) != row - r for r, c in enumerate(cols))

    def valid(placed):
        return all(placed[i] != placed[j] and abs(placed[i] - placed[j]) != j - i
                   for i in range(len(placed)) for j in range(i + 1, len(placed)))

    def go(row):
        nonlocal nodes
        nodes += 1
        if row == n:
            if prune or valid(cols):
                solutions.append(cols.copy())
            return
        for col in range(n):
            if prune and not safe(row, col):
                continue                  # cut the whole branch
            cols.append(col)
            go(row + 1)
            cols.pop()                    # undo the choice

    go(0)
    return solutions, nodes

for prune in (False, True):
    sols, nodes = queens(6, prune)
    print("prune" if prune else "plain", "solutions:", len(sols), "nodes:", nodes)
print("first solution on 6x6:", queens(6, True)[0][0])
print("8x8 with pruning: solutions", len(queens(8, True)[0]), "nodes", queens(8, True)[1])
```

```text
plain solutions: 4 nodes: 55987
prune solutions: 4 nodes: 153
first solution on 6x6: [1, 3, 5, 0, 2, 4]
8x8 with pruning: solutions 92 nodes 2057
```

### Разбор

- Оба варианта находят одинаковое число решений (4 на доске 6×6), но без отсечения посещается `1 + 6 + 6² + … + 6⁶` узлов, а с отсечением — 153. Ветка, где два ферзя уже бьют друг друга, не может дать решение, и её целиком пропускают.
- `cols[r]` — столбец ферзя в строке `r`. Проверка `safe` сравнивает столбец и диагональ (`abs(c - col) == row - r`) с уже поставленными ферзями.
- `cols.pop()` после рекурсивного вызова отменяет выбор: список общий для всех веток, и без отмены следующая ветка видела бы чужие ходы.
- Для 8×8 с отсечением посещается около 2 тысяч узлов вместо почти 19 млн (`1 + 8 + … + 8⁸`) без него: чем раньше проверка, тем меньше дерево.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| все подмножества, перестановки, комбинации | возврат или `itertools` | ДП |
| головоломки с ограничениями (судоку, ферзи, раскраска) | возврат с отсечением | полный перебор |
| число или оптимум по выбору с повторяющимися подзадачами | ДП ([модуль 11](../11-dynamic-programming/basics.ru.md)) | возврат (экспоненциален) |
| локально верный выбор | жадность ([модуль 10](../10-greedy/basics.ru.md)) | возврат |
| поиск пути в графе | DFS ([модуль 08](../08-graphs/basics.ru.md)) | — |

Сравнение с аналогами: Возврат — DFS по неявному дереву решений ([графы](../08-graphs/basics.ru.md)). Он экспоненциален в худшем случае, но выдаёт сами решения; ДП быстрее, когда нужно лишь число или оптимум и подзадачи повторяются; SAT- и CSP-решатели используют те же идеи с умными эвристиками. См. [продвинутую теорию](advanced.ru.md).

## Попробуйте сами

1. Что вернёт `subsets`, если вместо `current.copy()` добавлять `current`?
2. Сколько узлов дерева у перестановок 4 элементов (считая корень и листья)?
3. Что изменится в числе решений ферзей, если не вызывать `cols.pop()`?

<details>
<summary>Ответы</summary>

1. Результат будет списком одинаковых (в итоге пустых) списков: везде лежит один и тот же объект, который к концу очищен.
2. `1 + 4 + 4·3 + 4·3·2 + 4·3·2·1 = 65` узлов.
3. Следующие ветки увидят чужих ферзей и найдут меньше решений (в этом сценарии — неверный результат).

</details>

## Ошибки новичка

- ❌ Добавить в результат сам список `current` → ✅ его копию.
- ❌ Забыть отменить выбор → ✅ симметричные действия до и после рекурсии.
- ❌ Проверять ограничения только в листьях → ✅ на каждом шаге.

## Итоги

- Возврат — рекурсивный обход выборов: выбрать, решить остаток, отменить выбор.
- Список выбора общий для ветвей, поэтому отмена обязательна, а в результат кладётся копия.
- Отсечение проверкой на каждом шаге сокращает дерево на порядки (ферзи 8×8: ~2 тыс. узлов вместо ~19 млн).
- Для простого перебора есть `itertools`; свой возврат нужен при отсечении.
- В худшем случае возврат экспоненциален.

**Дальше:** как искать подстроки быстрее, чем перебором, — в [модуле 13](../13-string-algorithms/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Графы и DFS](../08-graphs/overview.ru.md)

## Источники

- [Python: itertools](https://docs.python.org/3/library/itertools.html)
