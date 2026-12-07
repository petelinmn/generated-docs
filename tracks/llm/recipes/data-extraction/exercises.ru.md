---
title: "Упражнения: Извлечение данных из текста"
lang: ru
track: llm
kind: recipe
doc: exercises
slug: data-extraction
part: 2
tags: [structured-output, data-extraction, pydantic, validation, chunking]
versions: "pydantic 2.14.4, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Упражнения: Извлечение данных из текста

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Деньги точно

**Задача:** сложите `"0.10"` и `"0.20"` через `Decimal`.

**Ожидаемый результат:** `0.30 True`.

<details><summary>Подсказка</summary>

стройте из строк.

</details>

<details><summary>Решение</summary>

```python
from decimal import Decimal

total = Decimal("0.10") + Decimal("0.20")
print(total, total == Decimal("0.30"))
```

```text
0.30 True
```

</details>

## 2. Первый JSON-объект

**Задача:** извлеките первый объект, когда их два.

**Ожидаемый результат:** `{'a': 1}`.

<details><summary>Подсказка</summary>

`raw_decode`.

</details>

<details><summary>Решение</summary>

```python
import json

raw = 'x {"a": 1} and {"b": 2}'
print(json.JSONDecoder().raw_decode(raw[raw.index("{"):])[0])
```

```text
{'a': 1}
```

</details>

## 3. Однозначная дата

**Задача:** отклоните дату не в формате ISO.

**Ожидаемый результат:** `2026-04-03 rejected`.

<details><summary>Подсказка</summary>

`date.fromisoformat`.

</details>

<details><summary>Решение</summary>

```python
from datetime import date

def check(text):
    try:
        return str(date.fromisoformat(text))
    except ValueError:
        return "rejected"

print(check("2026-04-03"), check("03/04/2026"))
```

```text
2026-04-03 rejected
```

</details>
