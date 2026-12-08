---
title: "Упражнения: перебор с возвратом"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 12-backtracking
part: 2
tags: [computer-science, backtracking, branch-and-bound, combinatorics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: перебор с возвратом

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Правильные скобки

**Задача:** перечисли все правильные последовательности из `n` пар.

**Ожидаемый результат:**

```text
['((()))', '(()())', '(())()', '()(())', '()()()']
```

<details><summary>Подсказка</summary>

Закрывать можно, только если открытых больше.

</details>

<details><summary>Решение</summary>

```python
def parentheses(n):
    result = []
    def go(s, opened, closed):
        if len(s) == 2 * n:
            result.append(s)
            return
        if opened < n:
            go(s + "(", opened + 1, closed)
        if closed < opened:
            go(s + ")", opened, closed + 1)
    go("", 0, 0)
    return result

print(parentheses(3))
```

```text
['((()))', '(()())', '(())()', '()(())', '()()()']
```

Неверные последовательности даже не строятся.

</details>

## 2. 🟡 Слово на поле

**Задача:** можно ли составить слово из соседних клеток без повторов.

**Ожидаемый результат:**

```text
True False
```

<details><summary>Подсказка</summary>

Отметка клетки снимается после возврата.

</details>

<details><summary>Решение</summary>

```python
def exists(board, word):
    rows, cols = len(board), len(board[0])
    seen = set()
    def go(r, c, i):
        if i == len(word):
            return True
        if not (0 <= r < rows and 0 <= c < cols) or (r, c) in seen or board[r][c] != word[i]:
            return False
        seen.add((r, c))
        found = any(go(r + dr, c + dc, i + 1) for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)))
        seen.remove((r, c))
        return found
    return any(go(r, c, 0) for r in range(rows) for c in range(cols))

board = ["ABCE", "SFCS", "ADEE"]
print(exists(board, "ABCCED"), exists(board, "ABCB"))
```

```text
True False
```

Несовпавшая буква отсекает ветвь сразу.

</details>

## 3. 🔴 Раскраска графа

**Задача:** раскрась вершины `k` цветами так, чтобы соседи различались.

**Ожидаемый результат:**

```text
False True
```

<details><summary>Подсказка</summary>

Сначала вершины с большей степенью.

</details>

<details><summary>Решение</summary>

```python
def color(graph, k):
    order = sorted(graph, key=lambda v: -len(graph[v]))      # hardest vertices first
    colors = {}
    def go(i):
        if i == len(order):
            return True
        v = order[i]
        for c in range(k):
            if all(colors.get(u) != c for u in graph[v]):
                colors[v] = c
                if go(i + 1):
                    return True
                del colors[v]
        return False
    return go(0)

wheel = {0: [1, 2, 3, 4, 5], 1: [0, 2, 5], 2: [0, 1, 3], 3: [0, 2, 4], 4: [0, 3, 5], 5: [0, 4, 1]}
print(color(wheel, 3), color(wheel, 4))
```

```text
False True
```

Колесо с нечётным числом спиц по ободу требует четырёх цветов.

</details>
