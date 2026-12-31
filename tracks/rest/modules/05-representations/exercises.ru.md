---
title: "Упражнения: 05 · Представления"
lang: ru
track: rest
kind: module
doc: exercises
slug: 05-representations
part: 1
tags: [rest, content-negotiation, json, media-types]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 05 · Представления

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Упражнения 2 и 3 выполняются на сервере из [базовой теории](basics.ru.md).

## 1. 🟢 Исправить представление

**Задача:** исправьте ошибки записи.

```text
{"id": 12345678901234567890, "price": 0.1, "created": "31/12/2026", "tags": null}
```

<details><summary>Подсказка</summary>

Четыре поля — четыре проблемы.

</details>

<details><summary>Решение</summary>

```text
{"id": "12345678901234567890", "price": {"amount": "0.10", "currency": "RUB"},
 "createdAt": "2026-12-31T00:00:00Z", "tags": []}
```

Если важен только день, поле называют `createdDate` и пишут `"2026-12-31"`.

</details>

## 2. 🟡 Добавить формат

**Задача:** добавьте `text/plain` со строкой `order 9007199254740993: 1290.00 RUB`.

<details><summary>Подсказка</summary>

Достаточно функции и записи в `OFFERS`.

</details>

<details><summary>Решение</summary>

```python
def as_text():
    return f"order {order['id']}: {order['total']['amount']} {order['total']['currency']}\n"


OFFERS = {"application/json": lambda: json.dumps(order), "text/csv": as_csv, "text/plain": as_text}
```

Порядок в `OFFERS` решает ничьи: на `text/*` по-прежнему придёт CSV.

</details>

## 3. 🔴 Не падать на плохом q

**Задача:** `Accept: text/csv;q=abc` обрывает соединение. Считайте неверный вес нулевым.

<details><summary>Подсказка</summary>

`float` бросает `ValueError`.

</details>

<details><summary>Решение</summary>

```python
        for param in params:
            if param.startswith("q="):
                try:
                    q = float(param[2:])
                except ValueError:
                    q = 0.0
```

Заголовки приходят от клиента, поэтому разбирать их надо как любой внешний ввод.

</details>
