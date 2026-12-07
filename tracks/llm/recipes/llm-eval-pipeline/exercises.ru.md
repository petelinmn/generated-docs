---
title: "Упражнения: Пайплайн оценки промптов"
lang: ru
track: llm
kind: recipe
doc: exercises
slug: llm-eval-pipeline
part: 2
tags: [evals, regression-testing, llm-as-judge, metrics, ci]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Упражнения: Пайплайн оценки промптов

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Матрица ошибок

**Задача:** посчитайте пары (ожидалось, получено).

**Ожидаемый результат:** `account->other: 1`.

<details><summary>Подсказка</summary>

`Counter`.

</details>

<details><summary>Решение</summary>

```python
from collections import Counter

pairs = [("billing", "billing"), ("account", "other"), ("bug", "bug")]
for (expected, got), n in Counter(pairs).items():
    if expected != got:
        print(f"{expected}->{got}: {n}")
```

```text
account->other: 1
```

</details>

## 2. Стоимость прогона

**Задача:** 500 примеров по 800 входных и 100 выходных токенов, цены 3 и 15 за миллион (условные).

**Ожидаемый результат:** `1.95`.

<details><summary>Подсказка</summary>

умножьте и сложите.

</details>

<details><summary>Решение</summary>

```python
print(500 * (800 * 3 + 100 * 15) / 1_000_000)
```

```text
1.95
```

</details>

## 3. Проверка формата

**Задача:** убедитесь, что ответ — JSON с ключом `label`.

**Ожидаемый результат:** `[True, False]`.

<details><summary>Подсказка</summary>

`try`.

</details>

<details><summary>Решение</summary>

```python
import json

def valid(text):
    try:
        return "label" in json.loads(text)
    except (json.JSONDecodeError, TypeError):
        return False

print([valid('{"label": "bug"}'), valid("bug")])
```

```text
[True, False]
```

</details>
