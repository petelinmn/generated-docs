---
title: "Перебор с возвратом: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 12-backtracking
part: 2
tags: [computer-science, backtracking, branch-and-bound, combinatorics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Перебор с возвратом: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Перебор с возвратом — это [DFS](../08-graphs/overview.ru.md) по неявному дереву состояний. Память пропорциональна глубине, а не числу вариантов.

**Эвристика наименьшего числа вариантов** (MRV): выбирать переменную, у которой меньше всего допустимых значений, — тупики обнаруживаются раньше.

```python
def solve(grid):
    empty = [(r, c) for r in range(4) for c in range(4) if grid[r][c] == 0]
    if not empty:
        return True
    def options(cell):
        r, c = cell
        used = set(grid[r]) | {grid[i][c] for i in range(4)}
        used |= {grid[i][j] for i in range(r // 2 * 2, r // 2 * 2 + 2) for j in range(c // 2 * 2, c // 2 * 2 + 2)}
        return [d for d in range(1, 5) if d not in used]
    r, c = min(empty, key=lambda cell: len(options(cell)))     # most constrained cell first
    for d in options((r, c)):
        grid[r][c] = d
        if solve(grid):
            return True
    grid[r][c] = 0
    return False

grid = [[1, 0, 0, 0], [0, 0, 3, 0], [0, 4, 0, 0], [0, 0, 0, 2]]
print(solve(grid))
for row in grid:
    print(row)
```

```text
True
[1, 3, 2, 4]
[4, 2, 3, 1]
[2, 4, 1, 3]
[3, 1, 4, 2]
```

## Справочник

| Что перечисляем | Сколько | Инструмент |
|---|---|---|
| подмножества | `2ⁿ` | рекурсия, битовые маски |
| перестановки | `n!` | `itertools.permutations` |
| сочетания по k | `C(n, k)` | `itertools.combinations` |
| с повторениями | `nᵏ` | `itertools.product` |
| правильные скобки | число Каталана | перебор с отсечением |

```python
from math import factorial

for n in (10, 15, 20):
    print(n, 2**n, factorial(n))
```

```text
10 1024 3628800
15 32768 1307674368000
20 1048576 2432902008176640000
```

## Подвохи

### Ссылка вместо копии

```python
result, current = [], []
for x in (1, 2):
    current.append(x)
    result.append(current)          # the same list object, not a snapshot
current.clear()
print(result)
```

```text
[[], []]
```

### Отметку забыли снять

```python
def count_paths(graph, start, end, undo):
    seen = set()
    def go(node):
        if node == end:
            return 1
        seen.add(node)
        total = sum(go(t) for t in graph[node] if t not in seen)
        if undo:
            seen.discard(node)
        return total
    return go(start)

graph = {1: [2, 3], 2: [4], 3: [2], 4: []}
print(count_paths(graph, 1, 4, undo=True), count_paths(graph, 1, 4, undo=False))
```

```text
2 1
```

Без отката это уже обход, а не перебор путей: часть путей теряется.

### `itertools` не знает о равных значениях

```python
from itertools import permutations

print(len(list(permutations("aab"))), len(set(permutations("aab"))))
```

```text
6 3
```

### Кеш поверх изменяемого состояния

Мемоизация корректна, только если результат зависит лишь от аргументов. Общие `seen` или доска, не входящие в ключ, делают кеш неверным.

## Компромиссы и альтернативы

- **Свой перебор или решатель:** для сложных ограничений SAT или CP-решатель часто быстрее любой самодельной эвристики.
- **Точность или время:** при ограничении по времени возвращают лучшее найденное.
- **Перебор или ДП:** если состояние мало и повторяется, ДП выигрывает.

## Вопросы с собеседований

**1. Чем перебор с возвратом отличается от грубой силы?**

<details><summary>Ответ</summary>

Отсекает ветви, не дожидаясь полного решения.

</details>

**2. Какова память перебора?**

<details><summary>Ответ</summary>

Пропорциональна глубине.

</details>

**3. Как избежать повторяющихся решений?**

<details><summary>Ответ</summary>

Сортировать и пропускать равные значения на одном уровне.

</details>

**4. Что такое ветви и границы?**

<details><summary>Ответ</summary>

Отсечение по оценке лучшего возможного результата ветви.

</details>

**5. Какой должна быть оценка?**

<details><summary>Ответ</summary>

Оптимистичной: не хуже настоящего лучшего в ветви.

</details>

**6. Как перебрать подмножества без рекурсии?**

<details><summary>Ответ</summary>

Числами от 0 до `2ⁿ − 1` как масками.

</details>

**7. До каких n реален перебор перестановок?**

<details><summary>Ответ</summary>

Примерно 10–11 в чистом Python.

</details>

**8. Что даёт порядок выбора переменных?**

<details><summary>Ответ</summary>

Раннее обнаружение тупиков и меньшее дерево.

</details>

**9. Можно ли распараллелить?**

<details><summary>Ответ</summary>

Да, разные ветви независимы; но их размеры сильно различаются.

</details>

**10. Когда задача не решается быстрее перебора?**

<details><summary>Ответ</summary>

Для NP-трудных задач полиномиальные алгоритмы неизвестны.

</details>

## Шпаргалка

| Шаг | Действие |
|---|---|
| проверить | нарушены ли ограничения |
| выбрать | изменить состояние |
| исследовать | рекурсивный вызов |
| отменить | вернуть состояние |
| сохранить | копию решения |

## Связанные материалы

- [Графы](../08-graphs/overview.ru.md)
- [Динамическое программирование](../11-dynamic-programming/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Python: itertools](https://docs.python.org/3/library/itertools.html)
- [Python: sys.setrecursionlimit](https://docs.python.org/3/library/sys.html#sys.setrecursionlimit)
