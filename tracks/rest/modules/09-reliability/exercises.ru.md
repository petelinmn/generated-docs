---
title: "Упражнения: 09 · Надёжность"
lang: ru
track: rest
kind: module
doc: exercises
slug: 09-reliability
part: 2
tags: [rest, idempotency, retries, rate-limiting, long-running-operations]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 09 · Надёжность

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Упражнение 3 меняет сервер из [базовой теории](basics.ru.md).

## 1. 🟢 Кому нужен ключ

**Задача:** для каких запросов нужен ключ: `GET /orders`, `POST /orders`, `PUT /carts/9`, `POST /orders/17/refunds`?

<details><summary>Подсказка</summary>

Что случится при повторе?

</details>

<details><summary>Решение</summary>

`POST /orders` и `POST /orders/17/refunds`: повтор создаст второй заказ или возврат. `GET` безопасен, `PUT` заменяет то же тем же.

</details>

## 2. 🟡 Паузы повторов

**Задача:** напишите функцию паузы перед попыткой `n` (с нуля): разброс от 0 до `0.5 * 2^n` секунд, но не больше 30.

<details><summary>Подсказка</summary>

`random.uniform` и `min`.

</details>

<details><summary>Решение</summary>

```python
import random


def delay(attempt, retry_after=None):
    if retry_after is not None:
        return retry_after
    return random.uniform(0, min(30, 0.5 * 2 ** attempt))
```

Присланный сервером `Retry-After` важнее собственного расчёта.

</details>

## 3. 🔴 Не терять ключ

**Задача:** неверное тело должно давать `400` и освобождать ключ.

<details><summary>Подсказка</summary>

Оберните разбор в `try` и удалите запись из `seen`.

</details>

<details><summary>Решение</summary>

```python
        try:
            time.sleep(float(self.headers.get("X-Delay", 0)))  # a slow payment provider
            payment = {"id": len(payments) + 1, **json.loads(raw)}
        except (ValueError, TypeError):
            del seen[key]  # nothing was done: the client may fix the request and retry
            return self.problem(400, "Malformed request")
        payments.append(payment)
        seen[key] = (raw, payment)
        self.reply(201, payment)
```

После `400` тот же ключ с исправленным телом даёт `201`. Освобождать ключ можно, только пока точно известно, что эффекта не было.

</details>
