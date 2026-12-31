---
title: "Квиз: 14 · Ревью дизайна и альтернативы"
lang: ru
track: rest
kind: module
doc: quiz
slug: 14-design-review
part: 3
tags: [rest, api-design, code-review, grpc, graphql]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Квиз: 14 · Ревью дизайна и альтернативы

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [Упражнения](exercises.ru.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что проверять первым?

- A) имена полей
- B) доступ и потерю данных
- C) регистр в адресах
- D) порядок полей JSON

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем опасен `GET /deleteOrder?id=2`?

<details><summary>Ответ</summary>

Любой переход по ссылке или предзагрузка удалит заказ. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что вернёт присланный сервер на неизвестный адрес?

- A) `404`
- B) `200` с `success: false`
- C) `400`
- D) `500`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Откуда исправленный сервер берёт владельца?

<details><summary>Ответ</summary>

Из токена. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что можно проверять автоматически?

- [ ] A) стиль имён
- [ ] B) ломающие изменения
- [ ] C) подходит ли модель задаче клиента
- [ ] D) наличие описаний ошибок

<details><summary>Ответ</summary>

**A, B, D.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какой стиль естествен для вызовов между своими сервисами с потоками?

<details><summary>Ответ</summary>

gRPC. → [Базовая теория](basics.ru.md)

</details>

## 7. 🟡 Какая типичная проблема производительности GraphQL?

<details><summary>Ответ</summary>

`N+1` и слишком сложные запросы. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку

```text
GET /orders?userId=42   (server returns orders of user 42 to any signed-in user)
```

<details><summary>Ответ</summary>

BOLA: владельца задаёт клиент. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что из этого не является дефектом?

- A) `404` на чужой заказ
- B) удаление через `GET`
- C) `200` на любую ошибку
- D) список без предела

<details><summary>Ответ</summary>

**A.** → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Идемпотентен ли `DELETE`, отвечающий `204`, а затем `404`?

<details><summary>Ответ</summary>

Да: речь об эффекте на сервере, а не о коде. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: как выбрать между REST, gRPC и GraphQL для нового продукта?

<details><summary>Ключевые пункты ответа</summary>

- Кто клиенты и кто ими управляет.
- Нужны ли HTTP-кэш, потоки, выбор полей.
- Опыт команды и инфраструктура.
- Возможно сочетание.

</details>
