---
title: "Упражнения: агенты"
lang: ru
track: llm
kind: module
doc: exercises
slug: 08-agents
part: 2
tags: [llm,agent,agent-loop,planning,memory,multi-agent,guardrails]
versions: "Python 3.12+ (checked on 3.15); stdlib only, scripted model"
status: draft
updated: 2026-12-03
---

# Упражнения: агенты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Цикл с пределом

**Задача:** напишите `run(model, max_steps)`, возвращающую число шагов или бросающую `RuntimeError`.

**Ожидаемый результат:** `2` для модели, завершающей на втором шаге; ошибка для бесконечной.

<details><summary>Подсказка</summary>

Считайте шаги в `for`.

</details>

<details><summary>Решение</summary>

```python
def run(model, max_steps):
    for step in range(1, max_steps + 1):
        if model(step) == "finish":
            return step
    raise RuntimeError("step limit reached")

print(run(lambda s: "finish" if s == 2 else "act", 5))   # 2
try: run(lambda s: "act", 3)
except RuntimeError as e: print(e)                       # step limit reached
```

</details>

## 2. 🟢 Трассировка

**Задача:** дополните цикл: возвращайте список `(шаг, действие)`.

**Ожидаемый результат:** `[(1, 'a'), (2, 'finish')]`.

<details><summary>Подсказка</summary>

Добавляйте кортеж в список до проверки завершения.

</details>

<details><summary>Решение</summary>

```python
def run(actions):
    trace = []
    for step, a in enumerate(actions, 1):
        trace.append((step, a))
        if a == "finish":
            break
    return trace

print(run(["a", "finish", "never"]))   # [(1, 'a'), (2, 'finish')]
```

</details>

## 3. 🟡 Обнаружение зацикливания

**Задача:** остановите агента, если одно и то же действие с теми же аргументами повторилось 3 раза подряд.

**Ожидаемый результат:** `True` для `[('s', 1), ('s', 1), ('s', 1)]`.

<details><summary>Подсказка</summary>

Сравните последние три элемента.

</details>

<details><summary>Решение</summary>

```python
def looping(calls, n=3):
    return len(calls) >= n and len(set(calls[-n:])) == 1

print(looping([("s", 1), ("s", 1), ("s", 1)]))   # True
print(looping([("s", 1), ("s", 2), ("s", 1)]))   # False
```

</details>

## 4. 🔴 Сводка памяти

**Задача:** реализуйте `compact(messages, keep_last, summarize)` и убедитесь, что при коротком списке он не меняется.

**Ожидаемый результат:** 6 сообщений → 3; 2 сообщения при `keep_last=2` без изменений.

<details><summary>Подсказка</summary>

Верните список как есть, если сообщений не больше `keep_last`.

</details>

<details><summary>Решение</summary>

```python
def compact(messages, keep_last, summarize):
    if len(messages) <= keep_last:
        return messages
    old, recent = messages[:-keep_last], messages[-keep_last:]
    return [{"role": "system", "content": "Summary: " + summarize(old)}] + recent

h = [{"role": "user", "content": str(i)} for i in range(6)]
print(len(compact(h, 2, lambda o: str(len(o)))), len(compact(h[:2], 2, lambda o: "")))   # 3 2
```

</details>
