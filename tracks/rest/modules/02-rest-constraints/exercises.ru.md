---
title: "Упражнения: 02 · Ограничения REST"
lang: ru
track: rest
kind: module
doc: exercises
slug: 02-rest-constraints
part: 1
tags: [rest, statelessness, http-caching, hateoas, richardson-maturity-model]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 02 · Ограничения REST

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Все упражнения выполняются на сервере из [базовой теории](basics.ru.md).

## 1. 🟢 Проверить кэш

**Задача:** получите метку товара и повторите запрос так, чтобы пришёл `304`.

<details><summary>Подсказка</summary>

Метка передаётся в `If-None-Match` вместе с кавычками.

</details>

<details><summary>Решение</summary>

```bash
ETAG=$(curl -s -D - -o /dev/null http://127.0.0.1:8765/products/1 | tr -d '\r' | awk '/^ETag/{print $2}')
curl -i http://127.0.0.1:8765/products/1 -H "If-None-Match: $ETAG"
```

Кавычки — часть значения метки.

</details>

## 2. 🟡 Разобрать If-None-Match

**Задача:** `304` должен приходить и для списка меток, и для слабой метки `W/"..."`, и для `*`.

<details><summary>Подсказка</summary>

Разделите значение по запятым и уберите префикс `W/`.

</details>

<details><summary>Решение</summary>

```python
    # add to Handler:
    def matches(self, etag):
        header = self.headers.get("If-None-Match", "")
        tags = [tag.strip().removeprefix("W/") for tag in header.split(",")]
        return "*" in tags or etag in tags

    # in send_cacheable, replace the condition with:
        if self.matches(etag):
```

Разбор по запятым достаточен для меток из шестнадцатеричных цифр; в общем случае запятая может быть внутри кавычек.

</details>

## 3. 🔴 Отмена заказа

**Задача:** реализуйте `POST /orders/7/cancellation`: новый заказ становится `cancelled`, для остальных — `409`. Ссылки должны исчезнуть.

<details><summary>Подсказка</summary>

Обе операции разрешены только для `new`; отличается конечный статус.

</details>

<details><summary>Решение</summary>

```python
    def do_POST(self):
        self.rfile.read(int(self.headers.get("Content-Length", 0)))
        target = {"/orders/7/payment": "paid", "/orders/7/cancellation": "cancelled"}.get(self.path)
        if target is None:
            return self.send_json(404, {"error": "not found"})
        if orders[7]["status"] != "new":
            return self.send_json(409, {"error": "order is already " + orders[7]["status"]})
        orders[7]["status"] = target
        self.send_json(200, order_view(orders[7]))
```

`order_view` менять не нужно: ссылки выдаются только для `new`.

</details>
