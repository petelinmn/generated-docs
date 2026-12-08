---
title: "Упражнения: потоки и паросочетания"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 16-flows-and-matching
part: 3
tags: [computer-science, max-flow, min-cut, bipartite-matching, graph]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: потоки и паросочетания

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Кандидаты и места

**Задача:** сколько кандидатов можно устроить, если каждый подходит на несколько мест.

**Ожидаемый результат:**

```text
2
```

<details><summary>Подсказка</summary>

Максимальное паросочетание.

</details>

<details><summary>Решение</summary>

```python
def can_cover(applicants):
    owner = {}
    def assign(a, seen):
        for p in applicants[a]:
            if p not in seen:
                seen.add(p)
                if p not in owner or assign(owner[p], seen):
                    owner[p] = a
                    return True
        return False
    return sum(assign(a, set()) for a in applicants)

print(can_cover({1: ["x"], 2: ["x"], 3: ["y", "z"]}))
```

```text
2
```

Двое претендуют на единственное место `x`, поэтому ответ меньше трёх.

</details>

## 2. 🟡 Непересекающиеся пути

**Задача:** сколько путей без общих рёбер ведёт из `s` в `t`.

**Ожидаемый результат:**

```text
2
```

<details><summary>Подсказка</summary>

Все ёмкости равны 1.

</details>

<details><summary>Решение</summary>

```python
def disjoint_paths(edges, s, t):
    free = {}
    for u, v in edges:
        free.setdefault(u, {})[v] = 1
        free.setdefault(v, {}).setdefault(u, 0)

    def dfs(u, seen):
        if u == t:
            return True
        seen.add(u)
        for v, c in free[u].items():
            if c and v not in seen and dfs(v, seen):
                free[u][v] -= 1
                free[v][u] += 1
                return True
        return False

    count = 0
    while dfs(s, set()):
        count += 1
    return count

edges = [("s", "a"), ("s", "b"), ("a", "t"), ("b", "t"), ("a", "b")]
print(disjoint_paths(edges, "s", "t"))
```

```text
2
```

По теореме Менгера это же число рёбер нужно удалить, чтобы разорвать связь.

</details>

## 3. 🔴 Расписание турнира

**Задача:** можно ли распределить победы в оставшихся играх, не превысив лимит каждой команды.

**Ожидаемый результат:**

```text
True False
```

<details><summary>Подсказка</summary>

Паросочетание, где у команды несколько мест.

</details>

<details><summary>Решение</summary>

```python
def can_finish(remaining_games, wins_possible):
    """Every remaining game gives one win to a team; no team may exceed its limit."""
    owner = {team: [] for team in wins_possible}

    def place(game, seen):
        for team in remaining_games[game]:
            if team in seen:
                continue
            seen.add(team)
            if len(owner[team]) < wins_possible[team]:
                owner[team].append(game)
                return True
            for i, other in enumerate(owner[team]):
                if place(other, seen):
                    owner[team][i] = game
                    return True
        return False

    return all(place(g, set()) for g in range(len(remaining_games)))

games = [("a", "b"), ("a", "b"), ("b", "c")]
print(can_finish(games, {"a": 1, "b": 1, "c": 1}), can_finish(games, {"a": 1, "b": 1, "c": 0}))
```

```text
True False
```

Это классическая задача «выбывания» из турнира.

</details>
