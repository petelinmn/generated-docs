---
title: "Квиз: 10 · Безопасность"
lang: ru
track: rest
kind: module
doc: quiz
slug: 10-security
part: 2
tags: [rest, api-security, authentication, authorization, cors]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Квиз: 10 · Безопасность

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [Упражнения](exercises.ru.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Запрос без токена получает:

- A) `400`
- B) `401`
- C) `403`
- D) `404`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Алиса запрашивает заказ Боба на учебном сервере:

- A) `200`
- B) `401`
- C) `404`
- D) `500`

<details><summary>Ответ</summary>

**C.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 А счёт Боба?

<details><summary>Ответ</summary>

`200` с данными: проверка владельца забыта. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что такое bearer-токен?

<details><summary>Ответ</summary>

Доступ получает любой, кто его предъявит. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Выберите верное о CORS

- [ ] A) ограничивает браузер
- [ ] B) ограничивает `curl`
- [ ] C) preflight — это `OPTIONS`
- [ ] D) `*` можно вместе с credentials

<details><summary>Ответ</summary>

**A, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какой поток OAuth для сервера без пользователя?

<details><summary>Ответ</summary>

Client Credentials. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что проверять в JWT кроме подписи?

<details><summary>Ответ</summary>

`iss`, `aud`, `exp` и допустимый алгоритм. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку

```python
order.update(json.loads(body))  # the caller owns the order
```

<details><summary>Ответ</summary>

Mass assignment: можно изменить `status` или `owner`. Нужен список разрешённых полей. → [Базовая теория](basics.ru.md)

</details>

## 9. 🔴 Браузер сообщает ошибку CORS, а `curl` работает. Вероятная причина?

- A) неверный `Content-Length`
- B) `OPTIONS` требует токен и получает `401`
- C) нет `ETag`
- D) HTTP/1.1

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Зачем `Vary: Origin`?

<details><summary>Ответ</summary>

Чтобы кэш не отдал разрешение, выданное одному источнику, другому. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: как не забывать проверку владельца?

<details><summary>Ключевые пункты ответа</summary>

- Доступ к данным только через функцию с пользователем в параметрах.
- Запрет по умолчанию.
- Тесты «чужой пользователь» на все адреса.

</details>
