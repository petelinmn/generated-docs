---
title: "Упражнения: контекст-инжиниринг"
lang: ru
track: llm
kind: module
doc: exercises
slug: 12-context-engineering
part: 2
tags: [llm,context-engineering,context-window,prompt-caching,summarization,token-budget]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Упражнения: контекст-инжиниринг

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Общий префикс

**Задача:** напишите `common_prefix_len(a, b)`.

**Ожидаемый результат:** `2` для `['a','b','c']` и `['a','b','x']`.

<details><summary>Подсказка</summary>

Идите по парам, пока элементы равны.

</details>

<details><summary>Решение</summary>

```python
def common_prefix_len(a, b):
    n = 0
    for x, y in zip(a, b):
        if x != y:
            break
        n += 1
    return n

print(common_prefix_len(["a", "b", "c"], ["a", "b", "x"]))   # 2
```

</details>

## 2. 🟢 Резерв под ответ

**Задача:** напишите `fits(parts_tokens, window, reserve)`.

**Ожидаемый результат:** `True` для `[300, 400]`, окна 1000 и резерва 200; `False` при резерве 400.

<details><summary>Подсказка</summary>

Сравните сумму с `window - reserve`.

</details>

<details><summary>Решение</summary>

```python
def fits(parts_tokens, window, reserve):
    return sum(parts_tokens) <= window - reserve

print(fits([300, 400], 1000, 200), fits([300, 400], 1000, 400))   # True False
```

</details>

## 3. 🟡 Обрезка истории

**Задача:** оставьте как можно больше последних сообщений в бюджете токенов.

**Ожидаемый результат:** для стоимостей `[5, 5, 5, 5]` и бюджета 12 — два последних.

<details><summary>Подсказка</summary>

Идите с конца и останавливайтесь на переполнении.

</details>

<details><summary>Решение</summary>

```python
def trim(costs, budget):
    kept, used = [], 0
    for i in range(len(costs) - 1, -1, -1):
        if used + costs[i] > budget:
            break
        kept.insert(0, i)
        used += costs[i]
    return kept

print(trim([5, 5, 5, 5], 12))   # [2, 3]
```

</details>

## 4. 🔴 Дедупликация с ролью

**Задача:** удалите повторы, считая ключом пару (роль, нормализованный текст).

**Ожидаемый результат:** `2` для `[('user','Hi'),('user',' hi '),('assistant','hi')]`.

<details><summary>Подсказка</summary>

Используйте множество ключей.

</details>

<details><summary>Решение</summary>

```python
def dedupe(msgs):
    seen, out = set(), []
    for role, text in msgs:
        key = (role, text.strip().lower())
        if key not in seen:
            seen.add(key)
            out.append((role, text))
    return out

print(len(dedupe([("user", "Hi"), ("user", " hi "), ("assistant", "hi")])))   # 2
```

</details>
