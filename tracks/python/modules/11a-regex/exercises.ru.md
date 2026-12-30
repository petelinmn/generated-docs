---
title: "Упражнения: Регулярные выражения"
lang: ru
track: python
kind: module
doc: exercises
slug: 11a-regex
part: 1
tags: [python, regex, text-processing]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Упражнения: Регулярные выражения

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Найти даты

**Задача:** извлечь все даты `ГГГГ-ММ-ДД` из текста.

**Ожидаемый результат:** `['2026-12-29', '2027-01-05']`.

<details><summary>Подсказка</summary>

`\d{4}` и `\b`.

</details>

<details><summary>Решение</summary>

```python
import re

print(re.findall(r"\b\d{4}-\d{2}-\d{2}\b", "from 2026-12-29 to 2027-01-05"))
```

Шаблон проверяет форму, а не существование даты.

</details>

## 2. 🟡 Разбор строки заказа

**Задача:** вернуть словарь `{id: total}`.

**Ожидаемый результат:** `{'A-1042': 7.5, 'B-7': 12.0}`.

<details><summary>Подсказка</summary>

Именованные группы и `finditer`.

</details>

<details><summary>Решение</summary>

```python
import re

PATTERN = re.compile(r"ORDER (?P<id>[A-Z]-\d+) total=(?P<total>\d+(?:\.\d+)?)")


def totals(line: str) -> dict[str, float]:
    return {m["id"]: float(m["total"]) for m in PATTERN.finditer(line)}


print(totals("ORDER A-1042 total=7.50 EUR; ORDER B-7 total=12 EUR"))
```

</details>

## 3. 🔴 Маскирование карт

**Задача:** заменить в тексте 16-значные номера на `**** 1234`.

**Ожидаемый результат:** `card **** 4444`.

<details><summary>Подсказка</summary>

Группы по четыре цифры с необязательным пробелом.

</details>

<details><summary>Решение</summary>

```python
import re

CARD = re.compile(r"\b(?:[0-9]{4}[ -]?){3}([0-9]{4})\b")
print(CARD.sub(r"**** \1", "card 1111 2222 3333 4444"))
```

Для настоящих данных этого мало: форматы карт различаются.

</details>
