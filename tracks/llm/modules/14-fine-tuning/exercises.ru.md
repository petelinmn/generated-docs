---
title: "Упражнения: дообучение"
lang: ru
track: llm
kind: module
doc: exercises
slug: 14-fine-tuning
part: 3
tags: [llm,fine-tuning,lora,qlora,training-data,peft,data-leakage]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no training run"
status: draft
updated: 2026-12-03
---

# Упражнения: дообучение

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Параметры LoRA

**Задача:** напишите `lora_params(d_out, d_in, r)` и долю от полного обновления.

**Ожидаемый результат:** `65536` и `0.39%` для `4096, 4096, 8`.

<details><summary>Подсказка</summary>

`r * (d_out + d_in)`.

</details>

<details><summary>Решение</summary>

```python
def lora_params(d_out, d_in, r):
    return r * (d_out + d_in)

p = lora_params(4096, 4096, 8)
print(p, f"{p / (4096 * 4096):.2%}")   # 65536 0.39%
```

</details>

## 2. 🟢 Пример диалога

**Задача:** напишите `to_example(user, assistant)` с двумя сообщениями.

**Ожидаемый результат:** длина `messages` равна 2, последняя роль `assistant`.

<details><summary>Подсказка</summary>

Верните словарь с ключом `messages`.

</details>

<details><summary>Решение</summary>

```python
def to_example(user, assistant):
    return {"messages": [{"role": "user", "content": user},
                         {"role": "assistant", "content": assistant}]}

ex = to_example("Hi", "Hello")
print(len(ex["messages"]), ex["messages"][-1]["role"])   # 2 assistant
```

</details>

## 3. 🟡 Дубли

**Задача:** найдите дубли входов после нормализации.

**Ожидаемый результат:** `['a b']` для `['a b', ' A  B ', 'c']`.

<details><summary>Подсказка</summary>

Нормализуйте через `split` и `lower`.

</details>

<details><summary>Решение</summary>

```python
def dupes(inputs):
    seen, out = set(), []
    for s in inputs:
        k = " ".join(s.lower().split())
        if k in seen and k not in out:
            out.append(k)
        seen.add(k)
    return out

print(dupes(["a b", " A  B ", "c"]))   # ['a b']
```

</details>

## 4. 🔴 Детерминированное разбиение

**Задача:** сделайте разбиение, одинаковое при повторном запуске.

**Ожидаемый результат:** результаты двух вызовов равны.

<details><summary>Подсказка</summary>

Используйте `hashlib`, а не `hash()` (он зависит от запуска).

</details>

<details><summary>Решение</summary>

```python
import hashlib

def is_val(text, pct=20):
    h = int(hashlib.sha256(text.strip().lower().encode()).hexdigest(), 16)
    return h % 100 < pct

items = [f"q{i}" for i in range(10)]
print([is_val(x) for x in items] == [is_val(x) for x in items])   # True
```

</details>
