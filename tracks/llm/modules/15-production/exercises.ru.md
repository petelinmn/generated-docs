---
title: "Упражнения: LLM в production"
lang: ru
track: llm
kind: module
doc: exercises
slug: 15-production
part: 3
tags: [llm,production,cost,latency,observability,guardrails,fallback,reliability]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Упражнения: LLM в production

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Бюджет

**Задача:** напишите функцию, отклоняющую списание, которое превысит лимит.

**Ожидаемый результат:** при лимите 1.0 и списаниях 0.6 и 0.6 второе отклонено.

<details><summary>Подсказка</summary>

Проверяйте до сложения.

</details>

<details><summary>Решение</summary>

```python
def charge(spent, cost, limit):
    if spent + cost > limit:
        raise ValueError("budget exceeded")
    return spent + cost

s = charge(0.0, 0.6, 1.0)
try: charge(s, 0.6, 1.0)
except ValueError as e: print(e)   # budget exceeded
```

</details>

## 2. 🟢 Перцентиль

**Задача:** реализуйте перцентиль по ближайшему рангу.

**Ожидаемый результат:** p50 = 3 для `[1, 2, 3, 4, 5]`.

<details><summary>Подсказка</summary>

`k = ceil(p/100 * n)`.

</details>

<details><summary>Решение</summary>

```python
import math

def percentile(values, p):
    s = sorted(values)
    return s[max(1, math.ceil(p / 100 * len(s))) - 1]

print(percentile([1, 2, 3, 4, 5], 50), percentile([1, 2, 3, 4, 5], 95))   # 3 5
```

</details>

## 3. 🟡 Редактирование почты

**Задача:** замените адреса почты меткой `[email]`.

**Ожидаемый результат:** `Hi [email]!` для `Hi a@b.com!`.

<details><summary>Подсказка</summary>

Используйте `re.sub`.

</details>

<details><summary>Решение</summary>

```python
import re

def redact(text):
    return re.sub(r"[\w.+-]+@[\w-]+\.[\w.]+", "[email]", text)

print(redact("Hi a@b.com!"))   # Hi [email]!
```

</details>

## 4. 🔴 Запасная цепочка

**Задача:** вызовите модели по порядку и верните имя первой успешной.

**Ожидаемый результат:** `'b'` если `a` упала, а `b` ответила.

<details><summary>Подсказка</summary>

Ловите исключения в цикле.

</details>

<details><summary>Решение</summary>

```python
def first_ok(models):
    for name, fn in models:
        try:
            fn()
            return name
        except Exception:
            continue
    raise RuntimeError("all failed")

def bad():
    raise TimeoutError()

print(first_ok([("a", bad), ("b", lambda: "ok")]))   # b
```

</details>
