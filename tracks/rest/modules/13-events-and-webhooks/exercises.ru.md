---
title: "Упражнения: 13 · События и вебхуки"
lang: ru
track: rest
kind: module
doc: exercises
slug: 13-events-and-webhooks
part: 3
tags: [rest, webhooks, server-sent-events, hmac, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 13 · События и вебхуки

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Упражнения опираются на код из [базовой теории](basics.ru.md).

## 1. 🟢 Выбор способа

**Задача:** опрос, вебхук, SSE или WebSocket: бухгалтерская система узнаёт об оплатах; страница показывает ход выгрузки; чат поддержки.

<details><summary>Подсказка</summary>

Кто может принять соединение и в какую сторону идут данные?

</details>

<details><summary>Решение</summary>

Вебхук; SSE (или опрос); WebSocket.

</details>

## 2. 🟡 Два секрета

**Задача:** на время смены секрета принимать подписи и старым, и новым.

<details><summary>Подсказка</summary>

`any` по списку секретов.

</details>

<details><summary>Решение</summary>

```python
import hashlib
import hmac

SECRETS = [b"whsec_new", b"whsec_demo"]


def verify(timestamp, body, signature):
    signed = f"{timestamp}.".encode() + body
    return any(hmac.compare_digest(hmac.new(s, signed, hashlib.sha256).hexdigest(), signature) for s in SECRETS)


good = hmac.new(b"whsec_demo", b"1.x", hashlib.sha256).hexdigest()
print(verify("1", b"x", good), verify("1", b"y", good))
```

Напечатает `True False`. Старый секрет удаляют после перехода.

</details>

## 3. 🔴 Дедупликация, переживающая перезапуск

**Задача:** опишите таблицу и порядок действий получателя.

<details><summary>Подсказка</summary>

Отметка и эффект — одна транзакция.

</details>

<details><summary>Решение</summary>

Таблица `processed_events(id primary key, processed_at)`. В одной транзакции: вставить `id`; при конфликте ключа — ответить `200`; иначе выполнить изменения и зафиксировать. Внешние действия (письма) ставить в очередь в той же транзакции. Старые строки удалять по сроку, превышающему срок повторов.

</details>
