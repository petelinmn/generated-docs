---
title: "Упражнения: 06 · Ошибки"
lang: ru
track: rest
kind: module
doc: exercises
slug: 06-errors
part: 2
tags: [rest, problem-details, validation, error-handling]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 06 · Ошибки

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Упражнения 2 и 3 выполняются на сервере из [базовой теории](basics.ru.md).

## 1. 🟢 Составить тело ошибки

**Задача:** покупатель отменяет уже отправленный заказ 17. Напишите ответ: статус и тело.

<details><summary>Подсказка</summary>

Мешает состояние ресурса.

</details>

<details><summary>Решение</summary>

```text
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{"type": "https://api.tea.example/problems/order-already-shipped",
 "title": "Order already shipped", "status": 409,
 "instance": "/orders/17", "shippedAt": "2026-12-30T08:00:00Z"}
```

Клиенту по типу понятно, что предлагать возврат, а не повторять отмену.

</details>

## 2. 🟡 Убрать 500

**Задача:** список вместо названия товара должен давать `422`.

<details><summary>Подсказка</summary>

Проверьте тип до поиска в словаре.

</details>

<details><summary>Решение</summary>

```python
        product = order.get("product")
        if not isinstance(product, str) or product not in stock:
            errors.append({"pointer": "#/product", "detail": "unknown product"})
```

Порядок важен: при нестроковом значении вторая часть условия не вычисляется.

</details>

## 3. 🔴 Ошибки библиотеки в том же формате

**Задача:** `GET /orders` должен вернуть `501` в формате Problem Details.

<details><summary>Подсказка</summary>

`BaseHTTPRequestHandler` строит свои ошибки в методе `send_error`.

</details>

<details><summary>Решение</summary>

```python
    def send_error(self, code, message=None, explain=None):
        self.close_connection = True
        self.send_body(code, "application/problem+json",
                       {"type": "about:blank", "title": self.responses[code][0], "status": code})
```

`message` намеренно не попадает в ответ: в нём могут оказаться фрагменты запроса. Соединение закрывается, потому что тело запроса могло остаться непрочитанным.

</details>
