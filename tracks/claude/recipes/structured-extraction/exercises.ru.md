---
title: "Упражнения: Извлечение структурированных данных"
lang: ru
track: claude
kind: recipe
doc: exercises
slug: structured-extraction
part: 2
tags: [claude-api, structured-output, json-schema, extraction, citations]
versions: "anthropic Python SDK, pydantic, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Упражнения: Извлечение структурированных данных

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Проверка цитаты

**Задача:** напишите проверку, что цитата дословно есть в документе.

**Ожидаемый результат:** `True False`.

<details><summary>Подсказка</summary>

оператор `in`.

</details>

<details><summary>Решение</summary>

```python
def grounded(quote, document):
    return bool(quote) and quote in document

doc = "Total 80.00 EUR."
print(grounded("80.00 EUR", doc), grounded("90.00 EUR", doc))
```

```text
True False
```

</details>

## 2. Деньги без float

**Задача:** переведите суммы строк в `Decimal` и сравните с итогом.

**Ожидаемый результат:** `False True`.

<details><summary>Подсказка</summary>

`Decimal(str(x))`.

</details>

<details><summary>Решение</summary>

```python
from decimal import Decimal

lines, total = [0.1, 0.2], 0.3
print(sum(lines) == total, sum(Decimal(str(x)) for x in lines) == Decimal(str(total)))
```

```text
False True
```

</details>

## 3. Новое правило

**Задача:** добавьте правило «номер счёта начинается с INV-».

**Ожидаемый результат:** одна проблема для `7`.

<details><summary>Подсказка</summary>

`str.startswith`.

</details>

<details><summary>Решение</summary>

```python
def check_number(number):
    return [] if number.startswith("INV-") else [f"unexpected number {number!r}"]

print(check_number("INV-7"), check_number("7"))
```

```text
[] ["unexpected number '7'"]
```

</details>
