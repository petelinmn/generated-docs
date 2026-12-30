---
title: "Квиз: Безопасность в браузере"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 17-browser-security
part: 3
tags: [web-platform, security, same-origin-policy, cors, csp, xss, cookies]
versions: "Fetch, CSP Level 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Безопасность в браузере

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Один ли источник у `http://a.test` и `https://a.test`?

- A) да
- B) нет, разные схемы

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Кто проверяет CORS?

<details><summary>Ответ</summary>

Браузер по заголовкам сервера.

</details>

## 3. 🟢 Как вывести чужой текст?

<details><summary>Ответ</summary>

`textContent`.

</details>

## 4. 🟢 Что скрывает `HttpOnly`?

<details><summary>Ответ</summary>

Cookie от `document.cookie`.

</details>

## 5. 🟡 Дошёл ли `GET /closed` до сервера?

<details><summary>Ответ</summary>

Да.

</details>

## 6. 🟡 Что произойдёт перед `PUT` на чужой источник?

<details><summary>Ответ</summary>

Запрос `OPTIONS`.

</details>

## 7. 🟡 Выполнится ли `onerror` при `script-src 'nonce-abc'`?

<details><summary>Ответ</summary>

Нет: нарушение `script-src-attr`.

</details>

## 8. 🟡 Найдите ошибку: `addEventListener('message', e => eval(e.data))`

<details><summary>Ответ</summary>

Не проверен `origin`, данные выполняются как код.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему CORS не защищает от CSRF?

<details><summary>Ответ</summary>

Простые запросы отправляются и без разрешения.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Где хранить токен сеанса?

<details><summary>Ключевые пункты ответа</summary>

- `HttpOnly`-cookie с защитой от CSRF или на сервере (BFF);
- XSS всё равно позволяет действовать от имени пользователя.

</details>
