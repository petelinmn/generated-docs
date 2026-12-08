---
title: "Упражнения: конвейер и предсказание переходов"
lang: ru
track: computer-architecture
kind: module
doc: exercises
slug: 06-pipelining
part: 2
tags: [computer-science, computer-architecture, pipeline, branch-prediction, out-of-order, speculation]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: конвейер и предсказание переходов

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Ускорение конвейера

**Задача:** посчитай ускорение относительно выполнения без конвейера.

**Ожидаемый результат:**

```text
3.57 4.98
```

<details><summary>Подсказка</summary>

Первая инструкция заполняет конвейер.

</details>

<details><summary>Решение</summary>

```python
def total_cycles(n, stages, stalls=0):
    return stages + n - 1 + stalls

def speedup(n, stages):
    return round(n * stages / total_cycles(n, stages), 2)

print(speedup(10, 5), speedup(1000, 5))
```

```text
3.57 4.98
```

Ускорение стремится к числу стадий, но не достигает его.

</details>

## 2. 🟡 Предсказатель с историей

**Задача:** предскажи чередующийся переход, используя последние исходы.

**Ожидаемый результат:**

```text
1.0
```

<details><summary>Подсказка</summary>

Отдельный счётчик на каждую историю.

</details>

<details><summary>Решение</summary>

```python
def local_history(outcomes, depth=2):
    table, history, correct = {}, (), 0
    for taken in outcomes:
        counter = table.get(history, 1)
        correct += (counter >= 2) == taken
        table[history] = min(3, counter + 1) if taken else max(0, counter - 1)
        history = (history + (taken,))[-depth:]
    return round(correct / len(outcomes), 2)

print(local_history([True, False] * 500))
```

```text
1.0
```

Простой двухбитный счётчик на чередовании ошибается постоянно, а история решает задачу.

</details>

## 3. 🔴 Поиск зависимостей

**Задача:** перечисли RAW, WAR и WAW в программе.

**Ожидаемый результат:**

```text
[('RAW', 0, 1), ('WAR', 0, 1), ('WAW', 0, 2), ('WAR', 1, 2)]
```

<details><summary>Подсказка</summary>

Сравни каждую пару инструкций.

</details>

<details><summary>Решение</summary>

```python
def dependencies(program):
    found = []
    for j, (dest_j, src_j) in enumerate(program):
        for i, (dest_i, src_i) in enumerate(program[:j]):
            if dest_i in src_j:
                found.append(("RAW", i, j))
            if dest_j in src_i:
                found.append(("WAR", i, j))
            if dest_j == dest_i:
                found.append(("WAW", i, j))
    return found

print(dependencies([("r1", ["r2"]), ("r2", ["r1"]), ("r1", [])]))
```

```text
[('RAW', 0, 1), ('WAR', 0, 1), ('WAW', 0, 2), ('WAR', 1, 2)]
```

Только RAW — настоящая зависимость по данным.

</details>
