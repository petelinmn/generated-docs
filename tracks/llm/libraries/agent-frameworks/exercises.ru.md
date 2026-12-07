---
title: "Упражнения: Агентные фреймворки"
lang: ru
track: llm
kind: library
doc: exercises
slug: agent-frameworks
part: 2
tags: [agents, agent-framework, tool-use, state-machine, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Упражнения: Агентные фреймворки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Лимит расходов

**Задача:** остановите цикл, когда сумма токенов превысит 100.

**Ожидаемый результат:** остановка на третьем шаге.

<details><summary>Подсказка</summary>

накапливайте в цикле.

</details>

<details><summary>Решение</summary>

```python
spent = 0
for step, used in enumerate([40, 40, 40, 40], 1):
    spent += used
    if spent > 100:
        print("stop at step", step, "spent", spent)
        break
```

```text
stop at step 3 spent 120
```

</details>

## 2. Защита от повторного вызова

**Задача:** прервите агента, если он трижды вызвал одно и то же.

**Ожидаемый результат:** `loop detected`.

<details><summary>Подсказка</summary>

`Counter`.

</details>

<details><summary>Решение</summary>

```python
from collections import Counter

seen = Counter()
for call in [("search", "x"), ("read", "a"), ("search", "x"), ("search", "x")]:
    seen[call] += 1
    if seen[call] == 3:
        print("loop detected", call)
```

```text
loop detected ('search', 'x')
```

</details>

## 3. Тест без модели

**Задача:** проверьте, что цикл останавливается по лимиту.

**Ожидаемый результат:** `True`.

<details><summary>Подсказка</summary>

модель, всегда просящая инструмент.

</details>

<details><summary>Решение</summary>

```python
def run(model, max_steps=3):
    for step in range(max_steps):
        if model(step) == "answer":
            return "done"
    return "limit"

print(run(lambda s: "tool") == "limit")
```

```text
True
```

</details>
