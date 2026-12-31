---
title: "Упражнения: 14 · Ревью дизайна и альтернативы"
lang: ru
track: rest
kind: module
doc: exercises
slug: 14-design-review
part: 3
tags: [rest, api-design, code-review, grpc, graphql]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 14 · Ревью дизайна и альтернативы

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Упражнения используют серверы из [базовой теории](basics.ru.md).

## 1. 🟢 Переписать адреса

**Задача:** `POST /createOrder`, `GET /getOrderById?id=5`, `POST /updateOrderComment`.

<details><summary>Подсказка</summary>

Глагол — это метод.

</details>

<details><summary>Решение</summary>

`POST /orders`, `GET /orders/5`, `PATCH /orders/5`.

</details>

## 2. 🟡 Ревью описания

**Задача:** найдите три проблемы: `GET /users/{id}/password` возвращает пароль; `GET /logs` отдаёт все записи; ошибки — `200 {"ok": false}`.

<details><summary>Подсказка</summary>

Данные, рост, семантика.

</details>

<details><summary>Решение</summary>

Пароль нельзя ни отдавать, ни хранить в восстановимом виде — адрес удалить (блокирует). Нужны страницы и права на журнал. Ошибки должны иметь коды `4xx`/`5xx` и Problem Details.

</details>

## 3. 🔴 Ошибки в исправленном сервере

**Задача:** сделайте так, чтобы `POST /orders` отвечал в формате Problem Details.

<details><summary>Подсказка</summary>

Переопределите `send_error`.

</details>

<details><summary>Решение</summary>

```python
    def send_error(self, code, message=None, explain=None):
        self.close_connection = True
        self.problem(code, self.responses[code][0])
```

Ответ станет `501` в `application/problem+json`, после него соединение закроется. Полное решение — метод `do_POST`, отвечающий `405` с `Allow: GET`.

</details>
