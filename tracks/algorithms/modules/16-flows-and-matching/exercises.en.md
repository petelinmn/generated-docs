---
title: "Exercises: flows and matching"
lang: en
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

# Exercises: flows and matching

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Applicants and positions

**Task:** how many applicants can be placed when each fits several positions.

**Expected result:**

```text
2
```

<details><summary>Hint</summary>

Maximum matching.

</details>

<details><summary>Solution</summary>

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

Two compete for the single position `x`, so the answer is below three.

</details>

## 2. 🟡 Disjoint paths

**Task:** how many edge-disjoint paths lead from `s` to `t`.

**Expected result:**

```text
2
```

<details><summary>Hint</summary>

All capacities are 1.

</details>

<details><summary>Solution</summary>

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

By Menger's theorem this is also the number of edges to remove to disconnect them.

</details>

## 3. 🔴 Tournament limits

**Task:** can the wins of remaining games be distributed without exceeding each team's limit.

**Expected result:**

```text
True False
```

<details><summary>Hint</summary>

Matching where a team has several slots.

</details>

<details><summary>Solution</summary>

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

This is the classic tournament elimination problem.

</details>
